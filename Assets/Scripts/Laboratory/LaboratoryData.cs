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
        public int requiredFromLevel = 1;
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
            type == LaboratoryTargetType.Skill
                ? ScaleLinearCost(coinBase, level)
                : ScaleCost(coinBase, coinGrowth, level);

        public long GetCoinCost(int level, long minimumCost) =>
            Math.Max(GetCoinCost(level), Math.Max(0L, minimumCost));

        public long GetMeatCost(int level) =>
            type == LaboratoryTargetType.Skill
                ? ScaleLinearCost(meatBase, level)
                : ScaleCost(meatBase, meatGrowth, level);

        public long GetMeatCost(int level, long minimumCost) =>
            Math.Max(GetMeatCost(level), Math.Max(0L, minimumCost));

        public long GetDurationSeconds(int level) =>
            type == LaboratoryTargetType.Skill
                ? ScaleLinearCost(durationBaseSeconds, level)
                : ScaleCost(durationBaseSeconds, durationGrowth, level);

        public int GetItemQuantity(LaboratoryItemRequirement requirement, int level)
        {
            if (requirement == null) return 0;
            int requiredFromLevel = Math.Max(1, requirement.requiredFromLevel);
            int targetLevel = Math.Max(1, level);
            if (targetLevel < requiredFromLevel) return 0;

            if (type == LaboratoryTargetType.Skill)
            {
                int levelsAboveUnlock = targetLevel - requiredFromLevel;
                double linearQuantity = requirement.baseQuantity
                    * (1d + (Math.Max(1f, requirement.growth) - 1d) * levelsAboveUnlock);
                if (linearQuantity >= int.MaxValue) return int.MaxValue;
                return Math.Max(1, (int)Math.Round(linearQuantity));
            }

            float quantity = requirement.baseQuantity * MathF.Pow(
                Math.Max(1f, requirement.growth),
                targetLevel - requiredFromLevel);
            return Math.Max(1, (int)MathF.Round(quantity));
        }

        private static long ScaleCost(long baseCost, float growth, int level)
        {
            float scaled = baseCost * MathF.Pow(Math.Max(1f, growth), Math.Max(0, level - 1));
            if (scaled >= long.MaxValue) return long.MaxValue;
            return Math.Max(0, (long)MathF.Round(scaled));
        }

        private static long ScaleLinearCost(long baseCost, int level)
        {
            long targetLevel = Math.Max(1, level);
            if (baseCost <= 0) return 0;
            if (baseCost > long.MaxValue / targetLevel) return long.MaxValue;
            return baseCost * targetLevel;
        }
    }

    [Serializable]
    public class LaboratoryRecipeContainer
    {
        public double targetUpgradeIncomeHours = 2.51d;
        public LaboratoryRecipe defaultSkillRecipe;
        public LaboratoryRecipe defaultCardRecipe;
        public List<LaboratoryRecipe> skillOverrides = new();
        public List<LaboratoryRecipe> cardOverrides = new();
    }

    public static class LaboratoryCostCalculator
    {
        public static long EstimateIncomeCost(
            long rewardPerWave,
            double waveCycleSeconds,
            double targetHours,
            long dailyReward)
        {
            if (rewardPerWave < 0)
                throw new ArgumentOutOfRangeException(nameof(rewardPerWave));
            if (dailyReward < 0)
                throw new ArgumentOutOfRangeException(nameof(dailyReward));
            if (waveCycleSeconds <= 0 || double.IsNaN(waveCycleSeconds) || double.IsInfinity(waveCycleSeconds))
                throw new ArgumentOutOfRangeException(nameof(waveCycleSeconds));
            if (targetHours <= 0 || double.IsNaN(targetHours) || double.IsInfinity(targetHours))
                throw new ArgumentOutOfRangeException(nameof(targetHours));

            double estimatedWaves = Math.Ceiling(targetHours * 3600d / waveCycleSeconds);
            double waveIncome = rewardPerWave * estimatedWaves;
            double dailyIncome = dailyReward * targetHours / 24d;
            double estimate = Math.Max(waveIncome, dailyIncome);
            if (double.IsInfinity(estimate) || estimate >= long.MaxValue)
                return long.MaxValue;

            return Math.Max(0L, (long)Math.Ceiling(estimate));
        }
    }
}
