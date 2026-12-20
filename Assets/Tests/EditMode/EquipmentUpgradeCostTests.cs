#if UNITY_EDITOR && UNITY_INCLUDE_TESTS
using IdleDefenseSurvival.Upgrade;
using NUnit.Framework;

namespace IdleDefenseSurvival.Tests
{
    public sealed class EquipmentUpgradeCostTests
    {
        [Test]
        public void UpgradeCost_IsFivePercentOfCraftCostPerCurrentLevel()
        {
            Assert.AreEqual(
                2625,
                UpgradeManager.CalculateUpgradeCostFromCraftCost(52500, 1, 1));
            Assert.AreEqual(
                49875,
                UpgradeManager.CalculateUpgradeCostFromCraftCost(52500, 19, 1));
        }

        [Test]
        public void MultipleUpgradeCost_SumsEachSequentialLevel()
        {
            Assert.AreEqual(
                15750,
                UpgradeManager.CalculateUpgradeCostFromCraftCost(52500, 1, 3));
        }
    }
}
#endif
