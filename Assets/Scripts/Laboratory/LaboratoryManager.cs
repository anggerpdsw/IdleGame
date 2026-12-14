using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using IdleDefenseSurvival.Card;
using IdleDefenseSurvival.Card.Behavior;
using IdleDefenseSurvival.Core;
using IdleDefenseSurvival.Data;
using IdleDefenseSurvival.Economy;
using IdleDefenseSurvival.Inventory;
using IdleDefenseSurvival.Manager;
using IdleDefenseSurvival.Stats;

namespace IdleDefenseSurvival.Laboratory
{
    public class LaboratoryManager : MonoBehaviour
    {
        private static LaboratoryManager _instance;
        public static LaboratoryManager Instance => _instance;

        public const int MaxSlots = 5;
        private static readonly long[] SlotGemCosts = new long[] { 0, 50, 150, 300, 500 };

        private LaboratorySaveData _saveData = new();
        private LaboratoryRecipeContainer _recipes;

        public int UnlockedSlots => Mathf.Clamp(_saveData?.unlockedSlots ?? 1, 1, MaxSlots);
        public event Action StateChanged;
        public event Action OnLaboratoryUpdated;

        private void NotifyLaboratoryUpdated()
        {
            StateChanged?.Invoke();
            OnLaboratoryUpdated?.Invoke();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic()
        {
            _instance = null;
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);
            LoadRecipes();
            SaveManager.OnSaveLoaded += ApplyLoadedModifiers;
        }

        private void OnDestroy()
        {
            SaveManager.OnSaveLoaded -= ApplyLoadedModifiers;
        }

        private void Update()
        {
        }

        private void LoadRecipes()
        {
            _recipes = DatabaseJSONCache.DatabaseLaboratory
                ?? new LaboratoryRecipeContainer();
        }

        public LaboratorySaveData GetSaveData()
        {
            var copy = new LaboratorySaveData
            {
                unlockedSlots = UnlockedSlots,
                skillLevels = new Dictionary<string, int>(_saveData.skillLevels ?? new Dictionary<string, int>(), StringComparer.OrdinalIgnoreCase),
                cardLevels = new Dictionary<string, int>(_saveData.cardLevels ?? new Dictionary<string, int>(), StringComparer.OrdinalIgnoreCase),
                research = (_saveData.research ?? new List<LaboratoryResearchSaveData>())
                    .Where(r => r != null)
                    .Select(r => new LaboratoryResearchSaveData
                    {
                        slotIndex = r.slotIndex,
                        targetType = r.targetType,
                        targetId = r.targetId,
                        targetLevel = r.targetLevel,
                        startTimeTicks = r.startTimeTicks,
                        endTimeTicks = r.endTimeTicks
                    })
                    .ToList()
            };
            return copy;
        }

        public void LoadSaveData(LaboratorySaveData data)
        {
            _saveData = data ?? new LaboratorySaveData();
            _saveData.unlockedSlots = Mathf.Clamp(_saveData.unlockedSlots, 1, MaxSlots);
            _saveData.skillLevels ??= new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            _saveData.cardLevels ??= new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            _saveData.research ??= new List<LaboratoryResearchSaveData>();
            ApplyLoadedModifiers();
            CardModifierService.Refresh();
            NotifyLaboratoryUpdated();
        }

        public void MarkSaveDirty()
        {
            SaveManager.Instance?.MarkLaboratoryDirty();
            SaveManager.Instance?.SaveAll();
        }

        public long GetSlotUnlockCost(int slotIndex)
        {
            if (slotIndex < 1 || slotIndex >= MaxSlots) return 0;
            return SlotGemCosts[slotIndex];
        }

        public bool IsSlotUnlocked(int slotIndex) =>
            slotIndex >= 0 && slotIndex < UnlockedSlots;

        public bool TryUnlockSlot(int slotIndex)
        {
            if (slotIndex <= 0 || slotIndex >= MaxSlots || IsSlotUnlocked(slotIndex)) return false;
            if (slotIndex != UnlockedSlots) return false;

            long cost = GetSlotUnlockCost(slotIndex);
            EconomyManager economy = EconomyManager.Instance;
            if (economy == null || !economy.TrySpendCurrency(CurrencyType.Gem, cost, "Laboratory Slot Unlock"))
                return false;

            _saveData.unlockedSlots = slotIndex + 1;
            SaveManager.Instance?.SaveAll();
            NotifyLaboratoryUpdated();
            return true;
        }

        public LaboratoryResearchSaveData GetResearch(int slotIndex)
        {
            return (_saveData.research ?? new List<LaboratoryResearchSaveData>())
                .FirstOrDefault(r => r != null && r.slotIndex == slotIndex);
        }

        public bool IsTargetInProgress(LaboratoryTargetType type, string targetId)
        {
            if (string.IsNullOrWhiteSpace(targetId)) return false;
            return (_saveData.research ?? new List<LaboratoryResearchSaveData>())
                .Any(r => r != null
                    && r.targetType == type
                    && string.Equals(r.targetId, targetId, StringComparison.OrdinalIgnoreCase));
        }

        public bool ClaimResearch(int slotIndex)
        {
            LaboratoryResearchSaveData research = GetResearch(slotIndex);
            if (research == null || research.endTimeTicks > DateTime.UtcNow.Ticks)
                return false;

            if (research.targetType == LaboratoryTargetType.Skill)
            {
                int current = GetSkillLevel(research.targetId);
                int next = Math.Min(current + 1, GetRecipe(LaboratoryTargetType.Skill, research.targetId).maxLabLevel);
                _saveData.skillLevels[research.targetId] = next;
            }
            else
            {
                int current = GetCardLevel(research.targetId);
                int next = Math.Min(current + 1, GetRecipe(LaboratoryTargetType.Card, research.targetId).maxLabLevel);
                _saveData.cardLevels[research.targetId] = next;
                ApplyCardLevel(research.targetId, current, next);
            }

            _saveData.research.Remove(research);
            ApplyLoadedModifiers();
            SaveManager.Instance?.MarkLaboratoryDirty();
            SaveManager.Instance?.SaveAll();
            NotifyLaboratoryUpdated();
            return true;
        }

        public LaboratoryRecipe GetRecipe(LaboratoryTargetType type, string targetId)
        {
            if (_recipes == null) _recipes = new LaboratoryRecipeContainer();
            LaboratoryRecipe overrideRecipe = type == LaboratoryTargetType.Skill
                ? _recipes.skillOverrides?.FirstOrDefault(r => r != null && string.Equals(r.targetId, targetId, StringComparison.OrdinalIgnoreCase))
                : _recipes.cardOverrides?.FirstOrDefault(r => r != null && string.Equals(r.targetId, targetId, StringComparison.OrdinalIgnoreCase));
            if (overrideRecipe != null) return overrideRecipe;

            LaboratoryRecipe fallback = type == LaboratoryTargetType.Skill
                ? _recipes.defaultSkillRecipe
                : _recipes.defaultCardRecipe;
            if (fallback == null)
            {
                fallback = new LaboratoryRecipe
                {
                    id = type == LaboratoryTargetType.Skill ? "default_skill" : "default_card",
                    name = type == LaboratoryTargetType.Skill ? "Skill Research" : "Card Research",
                    type = type,
                    targetId = targetId,
                    maxLabLevel = type == LaboratoryTargetType.Skill ? 20 : 10,
                    coinBase = type == LaboratoryTargetType.Skill ? 1000 : 1500,
                    meatBase = type == LaboratoryTargetType.Skill ? 100 : 150,
                    durationBaseSeconds = 600,
                    requiredItems = new List<LaboratoryItemRequirement>
                    {
                        new() { itemId = "ginger", baseQuantity = 2, growth = 1.25f }
                    }
                };
            }
            return fallback;
        }

        public int GetSkillLevel(string skillId)
        {
            if (string.IsNullOrEmpty(skillId)) return 0;
            return _saveData.skillLevels.TryGetValue(skillId, out int level) ? level : 0;
        }

        public int GetCardLevel(string cardId)
        {
            if (string.IsNullOrEmpty(cardId)) return 0;
            return _saveData.cardLevels.TryGetValue(cardId, out int level) ? level : 0;
        }

        public bool TryStartResearch(int slotIndex, LaboratoryTargetType type, string targetId)
        {
            if (!IsSlotUnlocked(slotIndex) || GetResearch(slotIndex) != null)
                return false;
            if (string.IsNullOrWhiteSpace(targetId))
                return false;
            if (type == LaboratoryTargetType.Card
                && (CardInventory.Instance == null || !CardInventory.Instance.HasCard(targetId)))
                return false;

            LaboratoryRecipe recipe = GetRecipe(type, targetId);
            int currentLevel = type == LaboratoryTargetType.Skill ? GetSkillLevel(targetId) : GetCardLevel(targetId);
            if (currentLevel >= recipe.maxLabLevel)
                return false;
            int targetLevel = currentLevel + 1;

            List<(string itemId, int quantity)> items = recipe.requiredItems
                ?.Where(r => r != null && !string.IsNullOrWhiteSpace(r.itemId))
                .Select(r => (r.itemId, recipe.GetItemQuantity(r, targetLevel)))
                .ToList() ?? new List<(string itemId, int quantity)>();

            if (!HasAllCosts(recipe, items, targetLevel))
                return false;

            bool success = SaveManager.Instance?.TryExecuteAtomicSaveTransaction(() =>
            {
                EconomyManager economy = EconomyManager.Instance;
                InventoryService inventory = InventoryService.Instance;
                if (economy == null || inventory == null) return false;

                long coinCost = recipe.GetCoinCost(targetLevel);
                long meatCost = recipe.GetMeatCost(targetLevel);
                if (!economy.TrySpendCurrency(CurrencyType.Gold, coinCost, "Laboratory Upgrade"))
                    return false;
                if (!economy.TrySpendCurrency(CurrencyType.Meat, meatCost, "Laboratory Upgrade"))
                {
                    economy.AddCurrency(CurrencyType.Gold, coinCost, "Laboratory Upgrade refund");
                    return false;
                }

                for (int i = 0; i < items.Count; i++)
                {
                    int removedCount = inventory.RemoveItemById(items[i].itemId, items[i].quantity);
                    if (removedCount != items[i].quantity)
                    {
                        if (removedCount > 0)
                            inventory.AddItem(items[i].itemId, removedCount);
                        for (int j = i - 1; j >= 0; j--)
                            inventory.AddItem(items[j].itemId, items[j].quantity);
                        economy.AddCurrency(CurrencyType.Meat, meatCost, "Laboratory Upgrade refund");
                        economy.AddCurrency(CurrencyType.Gold, coinCost, "Laboratory Upgrade refund");
                        return false;
                    }
                }

                long startTicks = DateTime.UtcNow.Ticks;
                long endTicks = startTicks + TimeSpan.FromSeconds(recipe.GetDurationSeconds(targetLevel)).Ticks;
                _saveData.research.Add(new LaboratoryResearchSaveData
                {
                    slotIndex = slotIndex,
                    targetType = type,
                    targetId = targetId,
                    targetLevel = targetLevel,
                    startTimeTicks = startTicks,
                    endTimeTicks = endTicks
                });
                return true;
            }, out bool _) ?? false;

            if (success)
                NotifyLaboratoryUpdated();
            return success;
        }

        private bool HasAllCosts(LaboratoryRecipe recipe, List<(string itemId, int quantity)> items, int targetLevel)
        {
            EconomyManager economy = EconomyManager.Instance;
            InventoryService inventory = InventoryService.Instance;
            if (economy == null || inventory == null) return false;
            if (!economy.HasEnoughCurrency(CurrencyType.Gold, recipe.GetCoinCost(targetLevel))) return false;
            if (!economy.HasEnoughCurrency(CurrencyType.Meat, recipe.GetMeatCost(targetLevel))) return false;
            foreach ((string itemId, int quantity) in items)
                if (!inventory.HasItem(itemId, quantity)) return false;
            return true;
        }

        public string FormatRemainingTime(LaboratoryResearchSaveData research)
        {
            if (research == null) return "Kosong";
            long remainingTicks = research.endTimeTicks - DateTime.UtcNow.Ticks;
            if (remainingTicks <= 0) return "Selesai";
            TimeSpan remaining = TimeSpan.FromTicks(remainingTicks);
            if (remaining.TotalHours >= 1)
                return $"{(int)remaining.TotalHours:D2}j {remaining.Minutes:D2}m {remaining.Seconds:D2}d";
            if (remaining.TotalMinutes >= 1)
                return $"{remaining.Minutes:D2}m {remaining.Seconds:D2}d";
            return $"{remaining.Seconds:D2}d";
        }

        private void ApplyCardLevel(string cardId, int oldLabLevel, int newLabLevel)
        {
            CardRuntimeManager runtime = CardRuntimeManager.Instance;
            if (runtime == null) return;
            OwnedCardData owned = CardInventory.Instance?.GetOwnedCard(cardId);
            int baseLevel = owned?.Level ?? 1;
            runtime.UpgradeCard(cardId, baseLevel + oldLabLevel, baseLevel + newLabLevel);
            CardModifierService.Refresh();
        }

        private void ApplyLoadedModifiers()
        {
            ModifierManager modifierManager = ModifierManager.Instance;
            if (modifierManager == null) return;
            modifierManager.RemoveSource(ModifierSource.Laboratory);
            foreach ((string skillId, int level) in _saveData.skillLevels)
            {
                if (!Enum.TryParse(skillId, true, out SkillType skill) || skill == SkillType.None) continue;
                LaboratoryRecipe recipe = GetRecipe(LaboratoryTargetType.Skill, skillId);
                if (level <= 0) continue;
                modifierManager.AddModifier(new StatModifier
                {
                    Id = $"Laboratory_{skill}",
                    Source = ModifierSource.Laboratory,
                    Stat = skill,
                    Mode = recipe.percentBonusPerLevel != 0
                        ? ModifierMode.Percent
                        : ModifierMode.Flat,
                    Value = recipe.percentBonusPerLevel != 0
                        ? recipe.percentBonusPerLevel * level
                        : recipe.flatBonusPerLevel * level,
                    Permanent = true
                });
            }
            PlayerStatsManager.Instance?.RefreshStats();
        }

        public void OpenLaboratory() => SceneLoader.Instance.LoadLaboratory();
    }
}
