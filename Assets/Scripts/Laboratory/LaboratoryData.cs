using System;
using System.Collections.Generic;

namespace IdleDefenseSurvival.Laboratory
{
    public enum LaboratoryTargetType
    {
        Skill,
        Card
    }

    [Serializable]
    public class LaboratorySaveData
    {
        public int unlockedSlots = 1;
        public Dictionary<string, int> skillLevels = new();
        public Dictionary<string, int> cardLevels = new();
        public List<LaboratoryResearchSaveData> research = new();
    }

    [Serializable]
    public class LaboratoryResearchSaveData
    {
        public int slotIndex;
        public LaboratoryTargetType targetType;
        public string targetId;
        public int targetLevel;
        public long startTimeTicks;
        public long endTimeTicks;
    }

    [Serializable]
    public class LaboratoryItemRequirement
    {
        public string itemId;
        public int baseQuantity = 1;
        public float growth = 1.2f;
    }

    [Serializable]
    public class LaboratoryRecipe
    {
        public string id;
        public string name;
        public LaboratoryTargetType type;
        public string targetId;
        public int maxLabLevel = 10;
        public long coinBase = 500;
        public float coinGrowth = 1.25f;
        public long meatBase = 50;
        public float meatGrowth = 1.25f;
        public long durationBaseSeconds = 300;
        public float durationGrowth = 1.25f;
        public float flatBonusPerLevel;
        public float percentBonusPerLevel;
        public List<LaboratoryItemRequirement> requiredItems = new();

        public long GetCoinCost(int level) =>
            ScaleCost(coinBase, coinGrowth, level);

        public long GetMeatCost(int level) =>
            ScaleCost(meatBase, meatGrowth, level);

        public long GetDurationSeconds(int level) =>
            ScaleCost(durationBaseSeconds, durationGrowth, level);

        public int GetItemQuantity(LaboratoryItemRequirement requirement, int level)
        {
            if (requirement == null) return 0;
            float quantity = requirement.baseQuantity * MathF.Pow(
                Math.Max(1f, requirement.growth),
                Math.Max(0, level - 1));
            return Math.Max(1, (int)MathF.Round(quantity));
        }

        private static long ScaleCost(long baseCost, float growth, int level)
        {
            float scaled = baseCost * MathF.Pow(Math.Max(1f, growth), Math.Max(0, level - 1));
            if (scaled >= long.MaxValue) return long.MaxValue;
            return Math.Max(0, (long)MathF.Round(scaled));
        }
    }

    [Serializable]
    public class LaboratoryRecipeContainer
    {
        public LaboratoryRecipe defaultSkillRecipe;
        public LaboratoryRecipe defaultCardRecipe;
        public List<LaboratoryRecipe> skillOverrides = new();
        public List<LaboratoryRecipe> cardOverrides = new();
    }
}
