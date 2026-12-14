#if UNITY_EDITOR && UNITY_INCLUDE_TESTS
using IdleDefenseSurvival.Inventory;
using NUnit.Framework;

namespace IdleDefenseSurvival.Tests
{
    public sealed class InventoryExpansionCostTests
    {
        [Test]
        public void ExpansionCost_IncreasesForLaterExpansionPackages()
        {
            var config = new InventoryConfig();

            int first = config.GetExpansionCost(0);
            int second = config.GetExpansionCost(1);
            int third = config.GetExpansionCost(2);

            Assert.That(second, Is.GreaterThan(first));
            Assert.That(third, Is.GreaterThan(second));
        }

        [Test]
        public void ExpansionCost_UsesConfiguredProgressiveCurve()
        {
            var config = new InventoryConfig();

            Assert.That(config.GetExpansionCost(0), Is.EqualTo(10));
            Assert.That(config.GetExpansionCost(1), Is.EqualTo(15));
            Assert.That(config.GetExpansionCost(2), Is.EqualTo(23));
            Assert.That(config.GetExpansionCost(3), Is.EqualTo(34));
        }
    }
}
#endif
