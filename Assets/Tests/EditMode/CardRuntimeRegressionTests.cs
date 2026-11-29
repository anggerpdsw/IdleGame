#if UNITY_EDITOR && UNITY_INCLUDE_TESTS
using IdleDefenseSurvival.Card.Behavior.Implementations;
using IdleDefenseSurvival.Data;
using Newtonsoft.Json;
using NUnit.Framework;

namespace IdleDefenseSurvival.Tests
{
    public sealed class CardRuntimeRegressionTests
    {
        [TestCase(50f, 100f, 3f, 2f, 1.5f)]
        [TestCase(500f, 100f, 3f, 2f, 2f)]
        [TestCase(0f, 100f, 3f, 2f, 0f)]
        [TestCase(100f, 0f, 3f, 2f, 0f)]
        public void OverkillConversion_UsesRatioAndPerKillCap(
            float overkillDamage,
            float enemyMaxHealth,
            float ratioPercent,
            float perKillCap,
            float expectedPercent)
        {
            float actualPercent = OverkillConversionCardBehavior.CalculateConvertedRangePercent(
                overkillDamage,
                enemyMaxHealth,
                ratioPercent,
                perKillCap);

            Assert.AreEqual(expectedPercent, actualPercent, 0.0001f);
        }

        [Test]
        public void OwnedCardData_WorldBreakerProgressDefaultsAndRoundTrips()
        {
            OwnedCardData legacyData = JsonConvert.DeserializeObject<OwnedCardData>(
                "{\"CardId\":\"world_breaker\",\"Level\":1}");

            Assert.AreEqual(0, legacyData.WorldBreakerStacks);
            Assert.AreEqual(0, legacyData.WorldBreakerKillProgress);

            var currentData = new OwnedCardData
            {
                CardId = "world_breaker",
                Level = 1,
                WorldBreakerStacks = 12,
                WorldBreakerKillProgress = 345
            };
            OwnedCardData roundTripped = JsonConvert.DeserializeObject<OwnedCardData>(
                JsonConvert.SerializeObject(currentData));

            Assert.AreEqual(12, roundTripped.WorldBreakerStacks);
            Assert.AreEqual(345, roundTripped.WorldBreakerKillProgress);
        }
    }
}
#endif
