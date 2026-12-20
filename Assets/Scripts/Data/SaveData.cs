using System;
using System.Collections.Generic;
using IdleDefenseSurvival.Inventory;
using IdleDefenseSurvival.Equipment;
using IdleDefenseSurvival.Economy;
using IdleDefenseSurvival.Crafting;
using IdleDefenseSurvival.Laboratory;

namespace IdleDefenseSurvival.Data
{
    [Serializable]
    public class SaveData
    {
        public int version = GameConstants.CURRENT_SAVE_VERSION;
        public long saveTimestamp = DateTime.Now.Ticks;
        public AccountData account = new();
        public CurrencyData currency = new();
        public SpendingData spending = new();
        public VipData vip = new();
        public GameStateData gameState = new();
        public WaveProgressData waveProgress = new();
        public IdleRewardData idleReward = new();
        public DailyRewardSaveData dailyReward = new();
        public Dictionary<string, long> inventory = new();

        // Card system data
        public CardInventoryData cardInventory = new();

        // New Inventory & Equipment systems
        public InventorySaveData inventoryData = InventorySaveData.CreateEmpty();
        public EquipmentSaveData equipmentData = EquipmentSaveData.CreateEmpty();

        // Crafting system
        public CraftQueueSaveData craftQueue = new();

        // Mission System
        public List<MissionInstance> missions = new();

        // SkillTreeBonus System
        public SkillTreeBonusData skillTreeBonus = new();

        // Pet System
        public List<Pet.PetSaveEntry> pets = new();

        // Event System
        public EventSaveData eventData = new();

        // Laboratory System
        public LaboratorySaveData laboratoryData = new();
    }
}