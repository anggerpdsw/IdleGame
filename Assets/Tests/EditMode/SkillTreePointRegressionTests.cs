#if UNITY_EDITOR && UNITY_INCLUDE_TESTS
using System.Collections.Generic;
using IdleDefenseSurvival.SkillTree;
using NUnit.Framework;

namespace IdleDefenseSurvival.Tests
{
    public sealed class SkillTreePointRegressionTests
    {
        [Test]
        public void LevelUp_CalculatesOneSkillPointWithNoAllocatedPoints()
        {
            Assert.AreEqual(
                2,
                SkillTreeBonusManager.CalculateCorrectUnspentPoints(
                    2,
                    new Dictionary<string, int>()));
        }

        [Test]
        public void LevelUp_SubtractsAlreadyAllocatedSkillPoints()
        {
            var allocated = new Dictionary<string, int>
            {
                ["AttackDamage"] = 3,
                ["HealthPoint"] = 2
            };

            Assert.AreEqual(
                5,
                SkillTreeBonusManager.CalculateCorrectUnspentPoints(10, allocated));
        }

        [Test]
        public void UnspentSkillPoints_NeverBecomeNegative()
        {
            var allocated = new Dictionary<string, int>
            {
                ["AttackDamage"] = 8
            };

            Assert.AreEqual(
                0,
                SkillTreeBonusManager.CalculateCorrectUnspentPoints(5, allocated));
        }
    }
}
#endif
