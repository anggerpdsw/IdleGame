#if UNITY_EDITOR && UNITY_INCLUDE_TESTS
using NUnit.Framework;
using Newtonsoft.Json;
using UnityEngine;
using IdleDefenseSurvival.Data;

namespace IdleDefenseSurvival.Tests
{
    public sealed class EnemyHerbDropRegressionTests
    {
        private static readonly string[] RequiredHerbs =
        {
            "ginseng",
            "nightshade",
            "wolfsbane",
            "mandrake_root",
            "poison_ivy"
        };

        [Test]
        public void HerbDrops_HaveAtLeastTwoDistinctEnemySources()
        {
            TextAsset json = Resources.Load<TextAsset>("Data/dataEnemy");
            Assert.That(json, Is.Not.Null);

            EnemyDatabase database = JsonConvert.DeserializeObject<EnemyDatabase>(json.text);
            Assert.That(database?.enemies, Is.Not.Null);

            foreach (string herbId in RequiredHerbs)
            {
                int sourceCount = 0;
                foreach (EnemyData enemy in database.enemies)
                {
                    if (enemy.dropItems == null) continue;

                    foreach (var drop in enemy.dropItems)
                    {
                        if (drop != null
                            && string.Equals(drop.ItemId, herbId, System.StringComparison.OrdinalIgnoreCase))
                        {
                            sourceCount++;
                            break;
                        }
                    }
                }

                Assert.That(sourceCount, Is.GreaterThanOrEqualTo(2),
                    $"{herbId} must have at least two distinct enemy sources.");
            }
        }

        [Test]
        public void Copper_HasDefinitionAndTwoMetalEnemySources()
        {
            TextAsset mineralsJson =
                Resources.Load<TextAsset>("Data/Items/Material/dataMinerals");
            Assert.That(mineralsJson, Is.Not.Null);

            var minerals =
                JsonConvert.DeserializeObject<IdleDefenseSurvival.Items.ItemData[]>(mineralsJson.text);
            Assert.That(minerals, Is.Not.Null);
            Assert.That(
                System.Array.Exists(minerals,
                    item => item != null
                        && string.Equals(item.Id, "copper", System.StringComparison.OrdinalIgnoreCase)),
                Is.True,
                "Copper must be registered in dataMinerals.json.");

            TextAsset enemyJson = Resources.Load<TextAsset>("Data/dataEnemy");
            Assert.That(enemyJson, Is.Not.Null);

            EnemyDatabase database =
                JsonConvert.DeserializeObject<EnemyDatabase>(enemyJson.text);
            Assert.That(database?.enemies, Is.Not.Null);

            int sourceCount = 0;
            foreach (EnemyData enemy in database.enemies)
            {
                if (enemy.dropItems == null) continue;
                foreach (var drop in enemy.dropItems)
                {
                    if (drop != null
                        && string.Equals(drop.ItemId, "copper",
                            System.StringComparison.OrdinalIgnoreCase))
                    {
                        sourceCount++;
                        break;
                    }
                }
            }

            Assert.That(sourceCount, Is.GreaterThanOrEqualTo(2),
                "Copper must have at least two distinct metal enemy sources.");
        }
    }
}
#endif
