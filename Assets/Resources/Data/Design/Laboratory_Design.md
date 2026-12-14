# Laboratory System

## Owner

- Runtime owner: `Assets/Scripts/Laboratory/LaboratoryManager.cs`
- Runtime UI: `Assets/Scripts/Laboratory/LaboratoryUI.cs`
- Save DTO: `Assets/Scripts/Laboratory/LaboratoryData.cs`
- Recipe data: `Assets/Resources/Data/Laboratory/dataLaboratoryRecipes.json`
- Save field: `SaveData.laboratoryData`

## Slot Rules

- The first Laboratory slot is unlocked by default.
- Maximum slots: 5.
- Gem unlock costs: slot 2 = 50, slot 3 = 150, slot 4 = 300, slot 5 = 500.
- Slots unlock in order; no later slot can be unlocked before the previous one.
- Each slot holds at most one research task.

## Upgrade Targets

Laboratory supports:

- `Skill`: permanent player `SkillType` modifier via `ModifierSource.Laboratory`.
- `Card`: effective Card level added to the normal duplicate-based Card level.

Skill cards and player skills are selected from the Laboratory detail UI. Only owned cards can be selected for Card Laboratory research.

## Costs and Scaling

Costs come from `dataLaboratoryRecipes.json`.

For target level `n`, scaling is:

- Coin: `round(coinBase * coinGrowth^(n-1))`
- Meat: `round(meatBase * meatGrowth^(n-1))`
- Duration: `round(durationBaseSeconds * durationGrowth^(n-1))`
- Item: `round(itemBaseQuantity * itemGrowth^(n-1))`

No value is permitted below 1 for item or currency scaling. The default recipe supports every Skill/Card without an override. Explicit `skillOverrides` and `cardOverrides` may replace the default for a target ID.

## Persistence and Offline Completion

The save stores:

- `unlockedSlots`
- `skillLevels`
- `cardLevels`
- active research with `slotIndex`, target type/ID, target level, and UTC ticks `endTimeTicks`

Research completion compares UTC ticks after game restart or scene reload. Closing the game does not pause research.

## Transactions

Slot unlock spends Gem through `EconomyManager`.
Research start spends Gold and Meat through `EconomyManager` and removes Herb/Mineral stacks through `InventoryService` by stable `ItemId`.

The operation is represented through `SaveManager.TryExecuteAtomicSaveTransaction`. Failed validation or inventory removal leaves the pending costs and research unchanged.

## Actual Gameplay Effect

- Skill levels add a permanent flat or percent `StatModifier` and refresh `PlayerStatsManager`.
- Recipe mineral/herb IDs must reference registered data definitions. The Attack Damage
  research recipe uses `pig_iron`; `iron` is not a valid item ID.
- Every explicit skill override must define at least two `requiredItems`. Recipes use themed
  herb/mineral combinations (combat, survival, elemental, economy, and utility), with varied
  base quantities and growth curves. Default recipes remain fallbacks for future skill IDs.
- Skill bonus scaling comes from each recipe's `flatBonusPerLevel` or `percentBonusPerLevel`.
- The default Skill recipe uses `percentBonusPerLevel = 1`, so an ordinary skill gains 1% relative
  scaling per Laboratory level. It does not add a generic `+1` flat value to every skill.
- Explicit overrides are required for skills where a flat unit, count, or chance is the safe scale:
  Attack Range `+0.05` per level; Defense Break/Life Steal/Death Defy/Evasion/Penetration
  `+0.25`; element and Boss/Elite damage `+0.5`; Pierce/Multi-Shot count `+0.05`; Hit Rate
  `+0.5%` relative per level. Existing high-impact Attack Damage and Health Point overrides use
  1% relative scaling instead of the former flat 2.5/25 bonuses.
- Card Laboratory levels add to the normal duplicate-based Card level only at runtime.
  They increase `CardRuntimeState.CurrentValue` through `CardData.CalculateValue(effectiveLevel)`;
  the normal Card duplicate level remains unchanged.
- Card runtime is refreshed after research completion and save load.

## UI

The Laboratory scene receives a runtime-generated UGUI canvas and TMP presentation when entered. It shows:

- five slot states: locked, empty, or in research;
- Gem unlock button;
- remaining time;
- Skill/Card selection;
- level header;
- duration;
- maximum level;
- Coin, Meat, Herb, and Mineral requirements with owned/required quantities;
- red requirement styling when the player lacks the cost.
- Blue sci-fi panel styling matched to the Laboratory visual theme;
- Research slots use a dedicated 154-pixel-tall card area with a visible progress slider,
  rounded percentage text, countdown, and claim/unlock action.
- The level and bonus comparisons use ASCII-safe arrows so TMP does not require unsupported glyphs.
- The `Semua` filter includes Skill and Card entries. Currency and inventory updates refresh
  costs and slot states without rebuilding the catalog unnecessarily.
- Card catalog/detail text uses effective Card effect level and effect value; it must not present
  the Laboratory bonus as a duplicate Card level or as a change to the player's normal Card roll.
- Catalog rebuilding is cached by a target-level/progress signature. Currency, inventory, and countdown
  refreshes update slots/detail without destroying and recreating the full catalog.
- A scene may contain legacy/duplicate controller components. The controller disables itself unless
  both the slot-section and catalog-content hierarchy are present, preventing duplicate event
  subscriptions and UI refresh work.
