using System;
using UnityEngine;

using IdleDefenseSurvival.Inventory;
using IdleDefenseSurvival.Items;
using IdleDefenseSurvival.Manager;
using IdleDefenseSurvival.Core;
using System.Collections.Generic;
using IdleDefenseSurvival.Stats;
using IdleDefenseSurvival.Economy;
using IdleDefenseSurvival.Crafting;

namespace IdleDefenseSurvival.Upgrade
{
    /// <summary>
    /// Handles equipment upgrading by consuming another equipment
    /// of the same type.
    ///
    /// Upgrade rule:
    /// Main equipment level + 1
    /// Material equipment is consumed.
    ///
    /// Example:
    /// Main Lv.1 + Material Lv.3 = Main Lv.2
    /// Main Lv.2 + Material Lv.10 = Main Lv.3
    /// </summary>
    public sealed class UpgradeManager : MonoBehaviour
    {
        #region Singleton
        private static UpgradeManager _instance;
        public static UpgradeManager Instance => _instance;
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
        }
        #endregion

        #region Events
        /// <summary>
        /// Fired after a successful equipment upgrade.
        /// </summary>
        public event Action<InventoryItem, InventoryItem, int, int> OnEquipmentUpgraded;
        /// <summary>
        /// Fired when an upgrade attempt fails.
        /// </summary>
        public event Action<InventoryItem, InventoryItem, string> OnUpgradeFailed;
        #endregion

        #region Public API
        /// <summary>
        /// Attempts to upgrade main equipment by consuming material equipment.
        /// </summary>
        /// <param name="main">Equipment that receives the level increase.</param>
        /// <param name="material">Equipment that will be consumed.</param>
        /// <returns>True if upgrade succeeds.</returns>
        public bool UpgradeEquipment(InventoryItem main, InventoryItem material)
        {
            if (!CanUpgradeEquipment(main, material, out string reason))
            {
                Debug.LogWarning($"[UpgradeManager] Upgrade failed: {reason}");
                OnUpgradeFailed?.Invoke(main, material, reason);
                return false;
            }

            var inventory = InventoryService.Instance;
            if (inventory == null)
            {
                Debug.LogWarning("[UpgradeManager] Upgrade failed: InventoryService is not available.");
                return false;
            }

            int oldLevel = main.Level;
            int newLevel = oldLevel + 1;

            /*
             * -------------------------------------------------------------
             * 0. Deduct upgrade cost (Meat preferred, Gold fallback)
             * -------------------------------------------------------------
             */
            if (!TrySpendUpgradeCost(main, 1, out long goldCost, out long meatCost))
            {
                Debug.LogWarning(
                    $"[UpgradeManager] Insufficient currency: need {goldCost} Gold and {meatCost} Meat.");
                OnUpgradeFailed?.Invoke(main, material, "Insufficient Gold or Meat");
                return false;
            }

            /*
             * -------------------------------------------------------------
             * 1. Upgrade main equipment
             * -------------------------------------------------------------
             */
            main.Level = newLevel;

            /*
             * -------------------------------------------------------------
             * 2. Consume material
             * -------------------------------------------------------------
             */
            int removed = inventory.RemoveItem(material.InstanceId, 1);
            bool materialRemoved = removed > 0;
            if (!materialRemoved)
            {
                // Safety rollback.
                main.Level = oldLevel;
                Debug.LogWarning(
                    $"[UpgradeManager] Failed to consume material {material.InstanceId}. " +
                    "Upgrade has been rolled back.");
                return false;
            }

            /*
             * -------------------------------------------------------------
             * 3. Mark main item dirty
             * -------------------------------------------------------------
             */
            inventory.MarkItemDirty(main.InstanceId, DirtyType.Item | DirtyType.Tooltip);

             /*
              * -------------------------------------------------------------
              * 4. Refresh stats - pass oldLevel untuk delta scaling
              * -------------------------------------------------------------
             */
            RefreshEquipmentStats(main, oldLevel);
 
            /*
             * -------------------------------------------------------------
             * 5. Notify listeners
             * -------------------------------------------------------------
             */
            OnEquipmentUpgraded?.Invoke(main, material, oldLevel, newLevel);
            Debug.Log(
                $"[UpgradeManager] Equipment upgraded successfully: " +
                $"{main.ItemId} " +
                $"Lv.{oldLevel} -> Lv.{newLevel}. " +
                $"Material {material.InstanceId} consumed.");
            return true;
        }

        /// <summary>
        /// Checks whether two equipment items can be merged/upgraded.
        /// </summary>
        public bool CanUpgradeEquipment(InventoryItem main, InventoryItem material, out string reason)
        {
            reason = string.Empty;

            /*
             * -------------------------------------------------------------
             * Main validation
             * -------------------------------------------------------------
             */
            if (main == null)
            {
                reason = "Main equipment is null.";
                return false;
            }

            if (material == null)
            {
                reason = "Material equipment is null.";
                return false;
            }

            if (main == material)
            {
                reason = "Main and material cannot be the same instance.";
                return false;
            }

            if (!main.IsEquippable())
            {
                reason = "Main equipment is not equippable.";
                return false;
            }

            if (!material.IsEquippable())
            {
                reason = "Material equipment is not equippable.";
                return false;
            }

            /*
             * -------------------------------------------------------------
             * Equipment type validation
             * -------------------------------------------------------------
             */
            EquipmentType mainType = main.GetEquipmentType();
            EquipmentType materialType = material.GetEquipmentType();

            if (mainType == EquipmentType.None)
            {
                reason = "Main equipment has an invalid equipment type.";
                return false;
            }

            if (mainType != materialType)
            {
                reason = $"Equipment types differ: {mainType} vs {materialType}.";
                return false;
            }

            /*
             * -------------------------------------------------------------
             * Rarity validation
             * -------------------------------------------------------------
             */
            Rarity mainRarity = main.GetRarity();
            Rarity materialRarity = material.GetRarity();

            if (mainRarity != materialRarity)
            {
                reason = $"Rarity differs: {mainRarity} vs {materialRarity}.";
                return false;
            }

            /*
             * -------------------------------------------------------------
             * Inventory validation
             * -------------------------------------------------------------
             */
            var inventory = InventoryService.Instance;
            if (inventory == null)
            {
                reason = "InventoryService is not available.";
                return false;
            }

            if (inventory.GetItem(main.InstanceId) == null)
            {
                reason = "Main equipment is not in inventory.";
                return false;
            }

            if (inventory.GetItem(material.InstanceId) == null)
            {
                reason = "Material equipment is not in inventory.";
                return false;
            }

            /*
             * -------------------------------------------------------------
             * Main level validation
             * -------------------------------------------------------------
             */
            if (main.IsMaxLevel)
            {
                reason = $"Main equipment is already at max level ({main.Level}).";
                return false;
            }

            /*
             * -------------------------------------------------------------
             * Material validation
             * -------------------------------------------------------------
             *
             * Material may NOT be:
             * - equipped
             * - locked
             * - favorite
             */
            if (material.IsEquipped)
            {
                reason = "Material equipment is currently equipped.";
                return false;
            }

            if (material.IsLocked)
            {
                reason = "Material equipment is locked.";
                return false;
            }

            if (material.IsFavorite)
            {
                reason = "Material equipment is favorited.";
                return false;
            }

            return true;
        }
        
        public bool UpgradeMultiple(InventoryItem main, List<InventoryItem> materials)
        {
            if (!CanUpgradeMultiple(main, materials, out string reason))
            {
                Debug.LogWarning($"[UpgradeManager] UpgradeMultiple failed: {reason}");
                OnUpgradeFailed?.Invoke(main, null, reason);
                return false;
            }

            var inventory = InventoryService.Instance;
            int oldLevel = main.Level;
            int upgrades = 0;

            /*
             * -------------------------------------------------------------
             * 0. Deduct total upgrade cost (Meat preferred, Gold fallback)
             * -------------------------------------------------------------
             */
            int upgradeCount = Mathf.Min(materials.Count, main.MaxLevel - main.Level);
            if (!TrySpendUpgradeCost(main, upgradeCount, out long goldTotal, out long meatTotal))
            {
                Debug.LogWarning(
                    $"[UpgradeManager] Insufficient currency: need {goldTotal} Gold and {meatTotal} Meat.");
                OnUpgradeFailed?.Invoke(main, null, "Insufficient Gold or Meat");
                return false;
            }

            // Copy list to avoid modification during enumeration (OnInventoryChanged may alter original list)
            var materialCopy = new List<InventoryItem>(materials);

            foreach (var mat in materialCopy)
            {
                if (inventory.RemoveItem(mat.InstanceId, 1) <= 0) continue;
                upgrades++;
                main.Level = Mathf.Min(main.Level + 1, main.MaxLevel);
                if (main.IsMaxLevel) break;
            }

            inventory.MarkItemDirty(main.InstanceId, DirtyType.Item | DirtyType.Tooltip);
            RefreshEquipmentStats(main, oldLevel);

            int newLevel = main.Level;
            OnEquipmentUpgraded?.Invoke(main, null, oldLevel, newLevel);
            Debug.Log($"[UpgradeManager] {upgrades} upgrades applied: Lv.{oldLevel}->{newLevel}");
            return true;
        }

        public bool CanUpgradeMultiple(InventoryItem main, List<InventoryItem> materials, out string reason)
        {
            reason = string.Empty;
            if (main == null) { reason = "Main equipment null."; return false; }
            if (materials == null || materials.Count == 0) { reason = "No material selected."; return false; }

            // Validasi tiap material
            foreach (var mat in materials)
            {
                if (!CanUpgradeEquipment(main, mat, out reason)) return false;
            }

            // Cek max level
            int possibleLevel = Mathf.Min(main.Level + materials.Count, main.MaxLevel);
            if (possibleLevel == main.Level) { reason = "Equipment already at max level."; return false; }

            return true;
        }
        #endregion

        #region Preview
        /// <summary>
        /// Gets the level that the main equipment will have after upgrade.
        /// </summary>
        public int GetResultLevel(InventoryItem main)
        {
            if (main == null) return 0;
            if (main.IsMaxLevel) return main.Level;
            return main.Level + 1;
        }

        /// <summary>
        /// Checks whether main and material are compatible.
        /// Requires same EquipmentType AND same Rarity.
        /// </summary>
        public bool IsCompatible(InventoryItem main, InventoryItem material)
        {
            if (main == null || material == null) return false;
            if (!main.IsEquippable() || !material.IsEquippable()) return false;
            if (main.GetEquipmentType() != material.GetEquipmentType()) return false;
            // Rarity must match — prevent cross-rarity upgrades
            if (main.GetRarity() != material.GetRarity()) return false;
            return true;
        }
        #endregion

        #region Cost Calculation
        /// <summary>
        /// Compute gold cost for upgrading one level.
        /// </summary>
        public long ComputeGoldCost(InventoryItem item, int upgradeCount = 1)
        {
            return ComputeUpgradeCurrencyCost(item, upgradeCount, GameConstants.BASE_CRAFT_EQUIPMENT_GOLD_COST);
        }

        /// <summary>
        /// Compute meat cost for upgrading one level.
        /// Uses the corresponding rarity-adjusted crafting Meat cost.
        /// </summary>
        public long ComputeMeatCost(InventoryItem item, int upgradeCount = 1)
        {
            return ComputeUpgradeCurrencyCost(item, upgradeCount, GameConstants.BASE_CRAFT_EQUIPMENT_MEAT_COST);
        }

        public static long CalculateUpgradeCostFromCraftCost(
            long craftingCost,
            int currentLevel,
            int upgradeCount)
        {
            if (craftingCost <= 0 || currentLevel < 1 || upgradeCount < 1)
                return 0;

            long totalCost = 0;
            for (int i = 0; i < upgradeCount; i++)
            {
                double levelRatio =
                    GameConstants.EQUIPMENT_UPGRADE_CRAFT_COST_RATIO * (currentLevel + i);
                totalCost += (long)Math.Round(
                    craftingCost * levelRatio,
                    MidpointRounding.AwayFromZero);
            }

            return totalCost;
        }

        private static long ComputeUpgradeCurrencyCost(
            InventoryItem item,
            int upgradeCount,
            long baseCraftingCost)
        {
            if (item == null || upgradeCount < 1 || baseCraftingCost <= 0)
                return 0;

            int availableLevels = Mathf.Max(0, item.MaxLevel - item.Level);
            int appliedLevels = Mathf.Min(upgradeCount, availableLevels);
            if (appliedLevels == 0) return 0;

            float rarityMultiplier =
                CraftingConfig.Load().GetRarityMultiplier((int)item.GetRarity());
            long craftingCost = (long)(baseCraftingCost * rarityMultiplier);
            return CalculateUpgradeCostFromCraftCost(craftingCost, item.Level, appliedLevels);
        }

        /// <summary>
        /// Spend the Gold and Meat cost for the requested number of level upgrades.
        /// </summary>
        private bool TrySpendUpgradeCost(
            InventoryItem item,
            int upgradeCount,
            out long goldCost,
            out long meatCost)
        {
            goldCost = ComputeGoldCost(item, upgradeCount);
            meatCost = ComputeMeatCost(item, upgradeCount);
            if (EconomyManager.Instance == null) return false;

            var costs = new Dictionary<CurrencyType, long>
            {
                [CurrencyType.Gold] = goldCost,
                [CurrencyType.Meat] = meatCost
            };
            return EconomyManager.Instance.TrySpendCurrencyBatch(
                costs,
                $"Upgrade {item.ItemId} from Lv.{item.Level} by {upgradeCount}");
        }
        #endregion

        #region Stat Refresh
        internal static void RefreshEquipmentStats(InventoryItem item, int oldLevel)
        {
            if (item == null) return;
 
            // -----------------------------------------------------------------
            // 1. Recalculate secondary attribute values based on level delta.
            //    Preserves generated BaseValue, adds (newLevel - oldLevel) * ValuePerLevel.
            // -----------------------------------------------------------------
            var loader = BaseStatLoader.Instance;
            if (loader != null && item.AttributeData?.SecondAttribute != null)
            {
                foreach (var attr in item.AttributeData.SecondAttribute)
                {
                    var secStat = (SecondaryStat)attr.Attribute;
                    float perLevel = loader.GetSecondaryValuePerLevel(secStat);
                    if (perLevel > 0f)
                    {
                        // Preserve generated base, scale by equipment level delta
                        attr.BaseValue += (item.Level - oldLevel) * perLevel;
                    }
                }
            }

            // -----------------------------------------------------------------
            // 2. Refresh modifier pipeline so equipment effects reflect new level.
            // -----------------------------------------------------------------
            var equipmentService = Equipment.EquipmentService.Instance;
            if (equipmentService != null && item.IsEquipped)
            {
                EquipmentType slot = item.EquippedSlot;
                equipmentService.ApplyItemStatModifiers(item, slot, false);
                equipmentService.ApplyItemStatModifiers(item, slot, true);
            }

            // -----------------------------------------------------------------
            // 3. Cleanup expired modifiers & refresh player stats.
            // -----------------------------------------------------------------
            ModifierManager.Instance?.CleanupExpired();
            PlayerStatsManager.Instance?.RefreshStats();
        }
        #endregion

        #region Legacy Compatibility
        /// <summary>
        /// Compatibility wrapper for the old MergeEquipment API.
        /// </summary>
        public bool MergeEquipment(InventoryItem main, InventoryItem material)
            => UpgradeEquipment(main, material);
        #endregion

        #region UI Navigation
        public void OpenUpgrade() => SceneLoader.Instance.LoadUpgrade();
        #endregion
    }
}