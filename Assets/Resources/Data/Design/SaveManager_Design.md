# SaveManager System Design — IdleDefenseSurvival

**Purpose:** Central save/load orchestration, version management, migration, corruption handling.

**Last Updated:** 2026-10-01

---

## Related Design Documents

- [ScenePersistence_Design.md](./ScenePersistence_Design.md) — persistent services
- [Economy_Design.md](./Economy_Design.md) — currency persistence
- [Card_Design.md](./Card_Design.md) — card inventory
- [Equipment_Design.md](./Equipment_Design.md) — equipment persistence
- [Crafting_Design.md](./Crafting_Design.md) — craft queue
- [Mission_Design.md](./Mission_Design.md) — mission state
- All system docs — persistence integration

---

## 1. SaveManager Identity

**Owner:** `Scripts/Manager/SaveManager.cs` (singleton)

**Purpose:** Central authority for all save/load operations.

**Save location:** `Application.persistentDataPath/SaveData.json`

**Serialization:** Newtonsoft.Json

---

## 2. Save Version

**Current version (verified `GameConstants.cs`):**

```csharp
public const int CURRENT_SAVE_VERSION = 9;
```

**Version history:**
- v1: Initial save structure
- v2: Added per-domain save sections
- v3: Added flat `Items[]` save layout
- v4: Added pets array
- v5: Moved `petUnlockedSlots` to top-level account/state data
- v6: Added card behavior-driven architecture save state
- v7: Added event system save state
- v8: Added triggered incident deduplication state
- v9: Added Laboratory slots, research timers, Skill levels, and Card levels

---

## 3. SaveData Schema

**Root schema:**

```csharp
public class SaveData
{
    public int SaveVersion = GameConstants.CURRENT_SAVE_VERSION;
    
    // Account progression
    public AccountData Account = new();
    
    // VIP flags
    public VipData Vip = new();
    
    // Game state
    public GameStateData GameState = new();
    public int CurrentTier = 1;
    public int CurrentWave = 1;
    public int HighestTierReached = 1;
    public Dictionary<int, int> HighestWavePerTier = new();
    
    // Economy
    public long Gold = 0;
    public long Gem = 0;
    public long Meat = 0;
    public long Exp = 0;
    
    // Inventory
    public List<InventoryItem> Inventory = new();
    
    // Equipment
    public Dictionary<int, string> EquippedItems = new();  // slotIndex → instanceId
    public List<EquipmentInstance> OwnedEquipment = new();
    
    // Cards
    public CardInventoryData CardInventory = new();
    
    // Crafting
    public List<CraftJob> CraftingJobs = new();
    
    // Missions
    public List<MissionInstance> Missions = new();
    
    // Daily reward
    public DailyRewardSaveData DailyReward = new();
    
    // Idle reward
    public IdleRewardData IdleReward = new();
    
    // Pets
    public List<PetInstance> Pets = new();
    
    // Statistics
    public StatisticsData Statistics = new();
}
```

---

## 4. Save Operations

### 4.1 SaveAll

**Full save:**

```csharp
public void SaveAll()
{
    try
    {
        // 1. Build SaveData from all systems
        SaveData data = BuildSaveData();
        
        // 2. Serialize to JSON
        string json = JsonConvert.SerializeObject(data, Formatting.Indented);

        File.WriteAllText(path, json);
        // 4. Fire event
        OnSaveCompleted?.Invoke();
        
        Debug.Log("Save completed");
    }
    catch (Exception ex)
    {
        Debug.LogError($"Save failed: {ex.Message}");
        OnSaveFailed?.Invoke(ex);
    }
}
```

For synchronous multi-domain operations such as mission claims,
`TryExecuteAtomicSaveTransaction` suppresses nested `SaveAll` calls, applies the
mutation, and persists one complete snapshot. The transaction reports separately
whether the mutation was applied and whether the durable write succeeded. If an
atomic file replacement fails, the temporary file is cleaned up and the previous save
is preserved; the manager does not delete the previous save as a fallback. Mission
claim state and rewards are already in the same `SaveData`, so this does not change
the schema or require a version bump.

---

### 4.2 LoadAll

`SaveManager.LoadAll` uses `LoadFromDisk` to parse the JSON and check the integer
`version` field **before** typed deserialization. Missing/invalid versions and versions
outside `1..CURRENT_SAVE_VERSION` block loading; they are not treated as corruption or
as a fresh save. Only after deserialization, legacy inventory checks, migration, and
domain validation does the manager persist any changes and apply state.

An absent file initializes a new save. A zero-byte or malformed-JSON file follows the
existing corruption path: it is renamed to `.corrupt` (or deleted if empty) and a fresh
save is created. This fallback does not apply to a missing/invalid/future version or
blocked legacy/domain data. A blocked load preserves the original file, keeps saving
disabled, does not apply save state, and does not fire the successful-load notification.

Before application, `ValidateDomainSaveData` normalizes supported legacy equipment
references, validates inventory data, then validates equipment references against the
inventory payload. Old equipment entries serialized as `EquippedItems[].Item` contain a
full `InventoryItem`; its non-empty `InstanceId` is copied into the current top-level
reference. The normalized ID must resolve to that exact inventory equipment instance.
Missing or conflicting IDs and unresolved references block load rather than guessing by
`ItemId` or discarding an equipped item. Successful version migration or equipment
normalization is durably persisted before state is applied.

---

## 5. Save Version Migration

**Current implementation (`SaveManager.LoadFromDisk` and `UpgradeSave`):**

- The deserializer handles the v4→v5 `petUnlockedSlots` transition: it derives
  `account.maxPet` from the first legacy pet entry, or uses `PET_START_SLOT` when no
  usable entry exists.
- `UpgradeSave` fills missing account, currency, spending, VIP, game-state, wave,
  reward, card, legacy inventory dictionary, mission, and pet fields with defaults.
- For versions below v7, it initializes missing event save data and advances the
  in-memory version to v7.
- For versions below v8, it initializes missing event data and
  `triggeredIncidents`, then advances to v8.
- Finally, supported saves are stamped `CURRENT_SAVE_VERSION` (currently v8). A
  non-empty legacy `SaveData.inventory` dictionary is blocked before this migration
  because no lossless conversion to the instance-based `inventoryData` format is
  established.
- Equipment's legacy `"Item"` compatibility field is handled by
  `EquipmentSerializer.NormalizeLegacyReferences`, not by a global `SaveData` schema
  migration. It copies only the nested item's stable `InstanceId`; it never matches on
  `ItemId`.

The migration code does not define separate transformation steps for every historical
version. Do not infer a v1→v8 sequential migration pipeline from the version range. A
version bump for a future non-additive schema change must add an explicit, lossless
migration (and a focused compatibility test) before the new schema is shipped.

---

## 6. New Save Initialization

**Fresh save:**

```csharp
void InitializeNewSave()
{
    _currentSave = new SaveData
    {
        SaveVersion = CURRENT_SAVE_VERSION,
        
        Account = new AccountData
        {
            Level = 1,
            Exp = 0,
            UnspentAttributePoints = 0,
            Attributes = new AttributeData
            {
                Constitution = 5,
                Strength = 5,
                Intelligence = 5,
                Dexterity = 5
            }
        },
        
        CurrentTier = 1,
        CurrentWave = 1,
        
        Gold = 1000,    // Starting gold
        Gem = 0,
        Meat = 100,     // Starting meat
        
        Inventory = new List<InventoryItem>(),
        OwnedEquipment = new List<EquipmentInstance>(),
        
        CardInventory = new CardInventoryData
        {
            ownedCards = new Dictionary<string, OwnedCardData>(),
            equippedCards = new List<string>(),
            rollsSinceEpic = 0,
            rollsSinceLegendary = 0,
            rollsSinceMythic = 0
        },
        
        Pets = new List<PetInstance>(),
        
        DailyReward = new DailyRewardSaveData
        {
            CurrentRewardIndex = 0,
            NextUnlockUtcTicks = DateTime.UtcNow.Ticks,
            LastResetDate = DateTime.UtcNow.ToString("yyyy-MM-dd")
        },
        
        IdleReward = new IdleRewardData
        {
            LastClaimUtcTicks = DateTime.UtcNow.Ticks
        }
    };
    
    SaveAll();
}
```

Card save data contains owned card levels/duplicates, equipped card IDs, and the three pity counters in `CardInventoryData`. Owned-card records also contain optional World Breaker stack/kill-progress fields; older saves default these additive fields to zero. Slot counts, roll costs, pity thresholds, and duplicate requirements are runtime configuration from `Card/dataCard.json`. No save-version migration is required for these additive defaults.

---

## 7. Build SaveData

**Aggregate from all systems:**

```csharp
SaveData BuildSaveData()
{
    SaveData data = new()
    {
        SaveVersion = CURRENT_SAVE_VERSION
    };
    
    // Account
    data.Account = GetAccountData();
    
    // VIP
    data.Vip = GetVipData();
    
    // Currency
    data.Gold = EconomyManager.Instance.GetCurrency(CurrencyType.Gold);
    data.Gem = EconomyManager.Instance.GetCurrency(CurrencyType.Gem);
    data.Meat = EconomyManager.Instance.GetCurrency(CurrencyType.Meat);
    data.Exp = EconomyManager.Instance.GetCurrency(CurrencyType.Exp);
    
    // Wave
    data.CurrentTier = WaveManager.Instance.CurrentTier;
    data.CurrentWave = WaveManager.Instance.CurrentWave;
    data.HighestTierReached = WaveManager.Instance.HighestTierReached;
    data.HighestWavePerTier = WaveManager.Instance.HighestWavePerTier;
    
    // Inventory
    data.Inventory = InventoryService.Instance.GetAllItems();
    
    // Equipment
    data.EquippedItems = EquipmentService.Instance.GetEquippedSlots();
    data.OwnedEquipment = EquipmentService.Instance.GetAllEquipment();
    
    // Cards
    data.CardInventory = CardInventory.Instance.GetSaveData();
    
    // Crafting
    data.CraftingJobs = CraftQueueService.Instance.GetActiveJobs();
    
    // Missions
    data.Missions = MissionService.Instance.GetAllMissions();
    
    // Daily
    data.DailyReward = GetDailyRewardData();
    
    // Idle
    data.IdleReward = GetIdleRewardData();
    
    // Pets
    data.Pets = PetService.Instance.GetAllPets();
    
    return data;
}
```

---

## 8. Apply SaveData

**Distribute to all systems:**

```csharp
void ApplySaveData(SaveData data)
{
    // Account
    SetAccountData(data.Account);
    
    // VIP
    SetVipData(data.Vip);
    
    // Currency
    EconomyManager.Instance.SetCurrency(CurrencyType.Gold, data.Gold);
    EconomyManager.Instance.SetCurrency(CurrencyType.Gem, data.Gem);
    EconomyManager.Instance.SetCurrency(CurrencyType.Meat, data.Meat);
    EconomyManager.Instance.SetCurrency(CurrencyType.Exp, data.Exp);
    
    // Wave
    WaveManager.Instance.LoadState(data.CurrentTier, data.CurrentWave, data.HighestWavePerTier);
    
    // Inventory
    InventoryService.Instance.LoadItems(data.Inventory);
    
    // Equipment
    EquipmentService.Instance.LoadEquipment(data.EquippedItems, data.OwnedEquipment);
    
    // Cards
    CardInventory.Instance.LoadData(data.CardInventory);
    
    // Crafting
    CraftQueueService.Instance.LoadJobs(data.CraftingJobs);
    
    // Missions
    MissionService.Instance.LoadMissions(data.Missions);
    
    // Daily
    SetDailyRewardData(data.DailyReward);
    
    // Idle
    SetIdleRewardData(data.IdleReward);
    
    // Pets
    PetService.Instance.LoadPets(data.Pets);
    
    // Invalidate caches
    PlayerStatsManager.InvalidateCache();
}
```

---

## 9. Save Triggers

**Auto-save triggers:**
- Currency change
- Inventory change
- Equipment equip/unequip
- Card equip/unequip
- Attribute allocation
- Wave completion
- Mission claim
- Craft start/complete
- Scene transition

**Manual save:** Player can trigger via menu.

---

## 10. Backup System

**Backup on save:**

```csharp
void BackupSave()
{
    string savePath = GetSavePath();
    string backupPath = GetBackupPath();
    
    if (File.Exists(savePath))
    {
        File.Copy(savePath, backupPath, overwrite: true);
    }
}
```

**Restore from backup:**

```csharp
void RestoreBackup()
{
    string backupPath = GetBackupPath();
    string savePath = GetSavePath();
    
    if (File.Exists(backupPath))
    {
        File.Copy(backupPath, savePath, overwrite: true);
        Debug.Log("Restored from backup");
    }
}
```

---

## 11. Error Handling

**Load failure behavior:**

- Missing/invalid and future save versions are explicitly blocked before typed
  deserialization. They are neither renamed as corrupt nor replaced with a fresh save.
- `SaveLoadBlockedException` (including unsupported legacy inventory/equipment and
  serializer validation failures) preserves the source file, leaves `IsSaveLoaded`
  false, disables saving, and skips state application and the load-completed event.
- Empty or malformed JSON follows the existing corruption fallback (empty file is
  deleted; malformed JSON is renamed with `.corrupt`) and initializes a fresh save.
- Inventory and equipment serializers validate the domain payload at the
  `SaveManager` load boundary before either service applies it. Equipment references
  must resolve by exact `InstanceId`; unresolved or ambiguous references are blocked,
  not repaired by generating IDs, matching names, or silently dropping entries.

There is no automatic backup-restore flow in this load path. Recovery for blocked saves
requires an explicit user/product decision; do not overwrite or reset them implicitly.

---

## 12. Testing Checklist

```
[ ] SaveAll writes file correctly
[ ] LoadAll reads file correctly
[ ] Supported v1-v8 defaults and explicit migrations are verified
[ ] Future/missing save versions are blocked without replacing the file
[ ] Legacy nested equipment Item.InstanceId normalizes and resolves exactly
[ ] Missing/conflicting/unresolved legacy equipment references block without data loss
[ ] Non-empty legacy SaveData.inventory is blocked without replacing the file
[ ] New save initializes correctly
[ ] All systems save state
[ ] All systems load state
[ ] Save/load round-trip preserves data
[ ] Malformed/empty JSON follows the documented corruption fallback
```

---

## Change Log

| Date | Change | Reason |
|------|--------|--------|
| 2026-09-16 | Initial design doc | Documentation refactor |
