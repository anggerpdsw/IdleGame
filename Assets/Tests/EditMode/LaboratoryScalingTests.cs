#if UNITY_EDITOR && UNITY_INCLUDE_TESTS
using System.Collections.Generic;
using NUnit.Framework;
using IdleDefenseSurvival.Core;
using IdleDefenseSurvival.Data;
using IdleDefenseSurvival.Items;
using IdleDefenseSurvival.Laboratory;
using Newtonsoft.Json;
using UnityEngine;

namespace IdleDefenseSurvival.Tests
{
    public sealed class LaboratoryScalingTests
    {
        [Test]
        public void SkillRecipeCostsAndDuration_IncreaseLinearly()
        {
            var recipe = new LaboratoryRecipe
            {
                type = LaboratoryTargetType.Skill,
                coinBase = 1000,
                coinGrowth = 1.25f,
                meatBase = 100,
                meatGrowth = 1.25f,
                durationBaseSeconds = 300,
                durationGrowth = 1.25f
            };

            Assert.That(recipe.GetCoinCost(1), Is.EqualTo(1000));
            Assert.That(recipe.GetCoinCost(2), Is.EqualTo(2000));
            Assert.That(recipe.GetMeatCost(2), Is.EqualTo(200));
            Assert.That(recipe.GetDurationSeconds(2), Is.EqualTo(600));
            Assert.That(recipe.GetDurationSeconds(3), Is.EqualTo(900));
        }

        [Test]
        public void CardRecipeCosts_KeepConfiguredGrowth()
        {
            var recipe = new LaboratoryRecipe
            {
                type = LaboratoryTargetType.Card,
                coinBase = 1000,
                coinGrowth = 1.25f,
                meatBase = 100,
                meatGrowth = 1.25f,
                durationBaseSeconds = 300,
                durationGrowth = 1.25f
            };

            Assert.That(recipe.GetCoinCost(2), Is.EqualTo(1250));
            Assert.That(recipe.GetMeatCost(2), Is.EqualTo(125));
            Assert.That(recipe.GetDurationSeconds(2), Is.EqualTo(375));
        }

        [Test]
        public void IncomeBasedUpgradeCost_UsesNormalSpeedWaveIncome()
        {
            long cost = LaboratoryCostCalculator.EstimateIncomeCost(
                rewardPerWave: 20,
                waveCycleSeconds: 40,
                targetHours: 2.51,
                dailyReward: 0);

            Assert.That(cost, Is.EqualTo(4520));
        }

        [Test]
        public void RunIncomeEstimate_DividesCumulativeEarningsAcrossRunWaves()
        {
            Assert.That(
                WaveProgressData.CalculateAverageIncomePerWave(4814, 8),
                Is.EqualTo(601));
        }

        [Test]
        public void IncomeBasedUpgradeCost_UsesDailyRewardFloorWhenNoWaveIncomeIsRecorded()
        {
            long cost = LaboratoryCostCalculator.EstimateIncomeCost(
                rewardPerWave: 0,
                waveCycleSeconds: 40,
                targetHours: 2.51,
                dailyReward: 10000);

            Assert.That(cost, Is.EqualTo(1046));
        }

        [Test]
        public void CardRecipeCurrencyCosts_NeverFallBelowIncomeEstimate()
        {
            var recipe = new LaboratoryRecipe
            {
                type = LaboratoryTargetType.Card,
                coinBase = 1000,
                coinGrowth = 1.25f,
                meatBase = 100,
                meatGrowth = 1.25f
            };

            Assert.That(recipe.GetCoinCost(1, 10800), Is.EqualTo(10800));
            Assert.That(recipe.GetMeatCost(1, 540), Is.EqualTo(540));
            Assert.That(
                recipe.GetCoinCost(2, 1),
                Is.EqualTo(recipe.GetCoinCost(2)));
        }

        [Test]
        public void SkillItemQuantity_ScalesLinearlyAndNeverDropsBelowOne()
        {
            var recipe = new LaboratoryRecipe { type = LaboratoryTargetType.Skill };
            var requirement = new LaboratoryItemRequirement
            {
                baseQuantity = 2,
                growth = 1.5f
            };

            Assert.That(recipe.GetItemQuantity(requirement, 1), Is.EqualTo(2));
            Assert.That(recipe.GetItemQuantity(requirement, 3), Is.GreaterThan(2));
            Assert.That(recipe.GetItemQuantity(requirement, 0), Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void SkillMaterials_ScaleLinearlyThroughLevel250()
        {
            var recipe = new LaboratoryRecipe { type = LaboratoryTargetType.Skill };
            var requirement = new LaboratoryItemRequirement
            {
                baseQuantity = 2,
                growth = 1.2f
            };

            Assert.That(recipe.GetItemQuantity(requirement, 250), Is.EqualTo(102));
        }

        [Test]
        public void CardItemQuantity_KeepsConfiguredExponentialGrowth()
        {
            var recipe = new LaboratoryRecipe { type = LaboratoryTargetType.Card };
            var requirement = new LaboratoryItemRequirement
            {
                baseQuantity = 2,
                growth = 1.2f
            };

            Assert.That(recipe.GetItemQuantity(requirement, 10), Is.EqualTo(10));
        }

        [Test]
        public void ItemQuantity_UnlocksAtConfiguredLevelAndScalesFromUnlock()
        {
            var recipe = new LaboratoryRecipe();
            var requirement = new LaboratoryItemRequirement
            {
                baseQuantity = 2,
                growth = 1.5f,
                requiredFromLevel = 5
            };

            Assert.That(recipe.GetItemQuantity(requirement, 4), Is.Zero);
            Assert.That(recipe.GetItemQuantity(requirement, 5), Is.EqualTo(2));
            Assert.That(recipe.GetItemQuantity(requirement, 6), Is.EqualTo(3));
        }

        [Test]
        public void SlotProgress_PercentageUsesRoundedNormalizedValue()
        {
            Assert.That(LabSlotUI.FormatProgressPercent(0f), Is.EqualTo("0%"));
            Assert.That(LabSlotUI.FormatProgressPercent(0.504f), Is.EqualTo("50%"));
            Assert.That(LabSlotUI.FormatProgressPercent(1f), Is.EqualTo("100%"));
        }

        [TestCase(0L, "0d")]
        [TestCase(-30L, "0d")]
        [TestCase(60L, "01m")]
        [TestCase(3600L, "01j")]
        [TestCase(3605L, "01j 05d")]
        [TestCase(86400L, "1 hari")]
        [TestCase(90061L, "1 hari 01j 01m 01d")]
        public void FormatDuration_OmitsZeroUnitsAndUsesTotalDays(long seconds, string expected)
        {
            Assert.That(LaboratoryUIController.FormatDuration(seconds), Is.EqualTo(expected));
        }

        [Test]
        public void SkillCategories_CoverEveryDefinedSkill()
        {
            foreach (IdleDefenseSurvival.Stats.SkillType skill
                in System.Enum.GetValues(typeof(IdleDefenseSurvival.Stats.SkillType)))
            {
                if (skill == IdleDefenseSurvival.Stats.SkillType.None)
                    continue;

                Assert.That(
                    LaboratoryUIController.GetSkillCategory(skill),
                    Is.Not.EqualTo(LaboratorySkillCategory.None),
                    $"{skill} must belong to a Laboratory category.");
            }
        }

        [Test]
        public void SkillCategories_GroupOffenseDefenseAndEconomy()
        {
            Assert.That(LaboratoryUIController.GetSkillCategory(
                IdleDefenseSurvival.Stats.SkillType.AttackDamage),
                Is.EqualTo(LaboratorySkillCategory.Attack));
            Assert.That(LaboratoryUIController.GetSkillCategory(
                IdleDefenseSurvival.Stats.SkillType.HealthPoint),
                Is.EqualTo(LaboratorySkillCategory.Defense));
            Assert.That(LaboratoryUIController.GetSkillCategory(
                IdleDefenseSurvival.Stats.SkillType.GoldGain),
                Is.EqualTo(LaboratorySkillCategory.Economy));
            Assert.That(LaboratoryUIController.GetSkillCategory(
                IdleDefenseSurvival.Stats.SkillType.None),
                Is.EqualTo(LaboratorySkillCategory.None));
        }

        [Test]
        public void SkillCategoryIcons_AreAvailableAsResources()
        {
            Assert.That(Resources.Load<Sprite>("Art/Laboratory/LabSkill_Attack"), Is.Not.Null);
            Assert.That(Resources.Load<Sprite>("Art/Laboratory/LabSkill_Defense"), Is.Not.Null);
            Assert.That(Resources.Load<Sprite>("Art/Laboratory/LabSkill_Economy"), Is.Not.Null);
        }

        [Test]
        public void SkillIcons_AreAvailableForEveryDefinedSkill()
        {
            var icons = new HashSet<Sprite>();
            foreach (IdleDefenseSurvival.Stats.SkillType skill
                in System.Enum.GetValues(typeof(IdleDefenseSurvival.Stats.SkillType)))
            {
                if (skill == IdleDefenseSurvival.Stats.SkillType.None)
                    continue;

                Sprite icon = LaboratoryResources.GetSkillIcon(skill);
                Assert.That(
                    icon,
                    Is.Not.Null,
                    $"{skill} must have an icon under Resources/Art/Laboratory/Skills.");
                Assert.That(icons.Add(icon), Is.True, $"{skill} must not reuse another Skill's icon.");
            }
        }

        [Test]
        public void DuplicateScenePanel_ShouldNotOwnLaboratoryPanel()
        {
            var controllerObject = new GameObject("LaboratoryCanvas");
            var duplicateControllerObject = new GameObject("DuplicateController");
            var slotsObject = new GameObject("Slots");
            var catalogObject = new GameObject("Catalog");
            slotsObject.transform.SetParent(controllerObject.transform);
            catalogObject.transform.SetParent(controllerObject.transform);

            try
            {
                Assert.That(LaboratoryUIController.ShouldOwnLaboratoryPanel(
                    controllerObject.transform, slotsObject.transform, catalogObject.transform),
                    Is.True);
                Assert.That(LaboratoryUIController.ShouldOwnLaboratoryPanel(
                    duplicateControllerObject.transform, slotsObject.transform, catalogObject.transform),
                    Is.False);
            }
            finally
            {
                Object.DestroyImmediate(controllerObject);
                Object.DestroyImmediate(duplicateControllerObject);
            }
        }

        [Test]
        public void ClaimReadiness_RequiresResearchAndElapsedCompletionTime()
        {
            Assert.That(LaboratoryManager.IsClaimReady(null, 100), Is.False);
            Assert.That(LaboratoryManager.IsClaimReady(
                new LaboratoryResearchSaveData { endTimeTicks = 101 }, 100), Is.False);
            Assert.That(LaboratoryManager.IsClaimReady(
                new LaboratoryResearchSaveData { endTimeTicks = 100 }, 100), Is.True);
            Assert.That(LaboratoryManager.IsClaimReady(
                new LaboratoryResearchSaveData { endTimeTicks = 99 }, 100), Is.True);
        }

        [Test]
        public void AttackRangeRecipe_ShouldUseSmallFlatBonusPerLevel()
        {
            var recipe = new LaboratoryRecipe
            {
                targetId = "AttackRange",
                flatBonusPerLevel = 0.05f,
                percentBonusPerLevel = 0
            };

            Assert.That(recipe.flatBonusPerLevel * 20, Is.EqualTo(1f).Within(0.001f));
        }

        [Test]
        public void CardLaboratoryBonus_ShouldIncreaseEffectiveEffectLevelOnly()
        {
            var card = new CardData
            {
                BaseValue = 10f,
                ValuePerLevel = 2f
            };

            int normalCardLevel = 3;
            int laboratoryLevel = 2;
            int effectiveLevel = normalCardLevel + laboratoryLevel;

            Assert.That(card.CalculateValue(normalCardLevel), Is.EqualTo(14f));
            Assert.That(card.CalculateValue(effectiveLevel), Is.EqualTo(18f));
        }

        [Test]
        public void DefaultSkillRecipe_ShouldPreserveTheOriginalCapAtLevel250()
        {
            TextAsset json = Resources.Load<TextAsset>("Data/Laboratory/dataLaboratoryRecipes");
            Assert.That(json, Is.Not.Null);

            LaboratoryRecipeContainer container =
                JsonConvert.DeserializeObject<LaboratoryRecipeContainer>(json.text);

            Assert.That(container?.defaultSkillRecipe?.flatBonusPerLevel, Is.EqualTo(0f));
            Assert.That(container?.defaultSkillRecipe?.maxLabLevel, Is.EqualTo(250));
            Assert.That(container?.defaultSkillRecipe?.percentBonusPerLevel, Is.EqualTo(0.08f));
            Assert.That(
                container.defaultSkillRecipe.percentBonusPerLevel * container.defaultSkillRecipe.maxLabLevel,
                Is.EqualTo(20f).Within(0.001f));
        }

        [Test]
        public void HighImpactSkills_ShouldNotUseLargeFlatLaboratoryBonuses()
        {
            TextAsset json = Resources.Load<TextAsset>("Data/Laboratory/dataLaboratoryRecipes");
            Assert.That(json, Is.Not.Null);

            LaboratoryRecipeContainer container =
                JsonConvert.DeserializeObject<LaboratoryRecipeContainer>(json.text);

            Assert.That(container?.skillOverrides, Is.Not.Null);
            LaboratoryRecipe attackDamage = container.skillOverrides.Find(r =>
                r != null && r.targetId == "AttackDamage");
            LaboratoryRecipe healthPoint = container.skillOverrides.Find(r =>
                r != null && r.targetId == "HealthPoint");
            LaboratoryRecipe attackRange = container.skillOverrides.Find(r =>
                r != null && r.targetId == "AttackRange");

            Assert.That(attackDamage?.maxLabLevel, Is.EqualTo(250));
            Assert.That(attackDamage?.percentBonusPerLevel, Is.EqualTo(0.1f));
            Assert.That(attackDamage?.flatBonusPerLevel, Is.EqualTo(0f));
            Assert.That(healthPoint?.maxLabLevel, Is.EqualTo(250));
            Assert.That(healthPoint?.percentBonusPerLevel, Is.EqualTo(0.08f));
            Assert.That(healthPoint?.flatBonusPerLevel, Is.EqualTo(0f));
            Assert.That(attackRange?.flatBonusPerLevel, Is.EqualTo(0.004f));
        }

        [Test]
        public void EverySkillType_HasAnExplicitLaboratoryCostAndDurationBase()
        {
            TextAsset json = Resources.Load<TextAsset>("Data/Laboratory/dataLaboratoryRecipes");
            Assert.That(json, Is.Not.Null);

            LaboratoryRecipeContainer container =
                JsonConvert.DeserializeObject<LaboratoryRecipeContainer>(json.text);
            Assert.That(container?.skillOverrides, Is.Not.Null);
            var skillIds = new HashSet<string>(
                container.skillOverrides.ConvertAll(recipe => recipe.targetId),
                System.StringComparer.OrdinalIgnoreCase);

            foreach (IdleDefenseSurvival.Stats.SkillType skill
                in System.Enum.GetValues(typeof(IdleDefenseSurvival.Stats.SkillType)))
            {
                if (skill == IdleDefenseSurvival.Stats.SkillType.None)
                    continue;

                Assert.That(skillIds.Contains(skill.ToString()), Is.True,
                    $"{skill} needs its own Laboratory cost and duration base.");
            }
        }

        [Test]
        public void HighImpactSkills_HaveHigherLinearCostAndResearchTimeBases()
        {
            TextAsset json = Resources.Load<TextAsset>("Data/Laboratory/dataLaboratoryRecipes");
            Assert.That(json, Is.Not.Null);

            LaboratoryRecipeContainer container =
                JsonConvert.DeserializeObject<LaboratoryRecipeContainer>(json.text);
            LaboratoryRecipe attackDamage = container.skillOverrides.Find(recipe =>
                recipe != null && recipe.targetId == "AttackDamage");
            LaboratoryRecipe knockbackForce = container.skillOverrides.Find(recipe =>
                recipe != null && recipe.targetId == "KnockbackForce");

            Assert.That(attackDamage.coinBase, Is.GreaterThan(knockbackForce.coinBase));
            Assert.That(attackDamage.meatBase, Is.GreaterThan(knockbackForce.meatBase));
            Assert.That(
                attackDamage.durationBaseSeconds,
                Is.GreaterThan(knockbackForce.durationBaseSeconds));
        }

        [Test]
        public void LaboratoryOverrides_ShouldStayWithinConservativeScaling()
        {
            TextAsset json = Resources.Load<TextAsset>("Data/Laboratory/dataLaboratoryRecipes");
            Assert.That(json, Is.Not.Null);

            LaboratoryRecipeContainer container =
                JsonConvert.DeserializeObject<LaboratoryRecipeContainer>(json.text);
            Assert.That(container?.skillOverrides, Is.Not.Null);

            foreach (LaboratoryRecipe recipe in container.skillOverrides)
            {
                if (recipe == null) continue;
                Assert.That(recipe.maxLabLevel, Is.EqualTo(250),
                    $"{recipe.targetId} must use the shared Skill cap.");
                Assert.That(recipe.flatBonusPerLevel * recipe.maxLabLevel, Is.LessThanOrEqualTo(10f),
                    $"{recipe.targetId} exceeds the previous maximum flat bonus.");
                Assert.That(recipe.percentBonusPerLevel * recipe.maxLabLevel, Is.LessThanOrEqualTo(25f),
                    $"{recipe.targetId} exceeds the previous maximum percent bonus.");
            }
        }

        [Test]
        public void AttackDamageRecipe_ShouldUseRegisteredPigIronItem()
        {
            TextAsset json = Resources.Load<TextAsset>("Data/Laboratory/dataLaboratoryRecipes");
            Assert.That(json, Is.Not.Null);

            LaboratoryRecipeContainer container =
                JsonConvert.DeserializeObject<LaboratoryRecipeContainer>(json.text);
            LaboratoryRecipe attackDamage = container?.skillOverrides?.Find(r =>
                r != null && r.targetId == "AttackDamage");

            Assert.That(attackDamage, Is.Not.Null);
            Assert.That(attackDamage.requiredItems, Is.Not.Null);
            Assert.That(
                attackDamage.requiredItems.Exists(r =>
                    r != null
                    && r.itemId == "pig_iron"),
                Is.True);
            Assert.That(
                attackDamage.requiredItems.Exists(r =>
                    r != null
                    && r.itemId == "iron"),
                Is.False);
        }

        [Test]
        public void SkillOverrides_ShouldHaveVariedRegisteredMaterials()
        {
            TextAsset json = Resources.Load<TextAsset>("Data/Laboratory/dataLaboratoryRecipes");
            Assert.That(json, Is.Not.Null);

            LaboratoryRecipeContainer container =
                JsonConvert.DeserializeObject<LaboratoryRecipeContainer>(json.text);
            Assert.That(container?.skillOverrides, Is.Not.Null);
            Assert.That(container.skillOverrides.Count, Is.GreaterThan(0));

            var uniqueItemIds = new System.Collections.Generic.HashSet<string>(
                System.StringComparer.OrdinalIgnoreCase);

            foreach (LaboratoryRecipe recipe in container.skillOverrides)
            {
                Assert.That(recipe.requiredItems, Is.Not.Null,
                    $"{recipe.targetId} must define its Laboratory materials.");
                Assert.That(recipe.requiredItems.Count, Is.GreaterThanOrEqualTo(2),
                    $"{recipe.targetId} should require one herb and one mineral.");

                foreach (LaboratoryItemRequirement requirement in recipe.requiredItems)
                {
                    Assert.That(requirement, Is.Not.Null);
                    Assert.That(string.IsNullOrWhiteSpace(requirement.itemId), Is.False);
                    uniqueItemIds.Add(requirement.itemId);
                }
            }

            Assert.That(uniqueItemIds.Count, Is.GreaterThanOrEqualTo(15),
                "Laboratory recipes must use a sufficiently varied material pool.");
        }

        [Test]
        public void Recipes_ShouldUnlockMoreRegisteredMaterialsAtHigherLevels()
        {
            TextAsset recipesJson = Resources.Load<TextAsset>("Data/Laboratory/dataLaboratoryRecipes");
            TextAsset mineralsJson = Resources.Load<TextAsset>("Data/Items/Material/dataMinerals");
            TextAsset herbsJson = Resources.Load<TextAsset>("Data/Items/Material/dataHerbs");
            Assert.That(recipesJson, Is.Not.Null);
            Assert.That(mineralsJson, Is.Not.Null);
            Assert.That(herbsJson, Is.Not.Null);

            LaboratoryRecipeContainer container =
                JsonConvert.DeserializeObject<LaboratoryRecipeContainer>(recipesJson.text);
            var registeredItemIds = new System.Collections.Generic.HashSet<string>(
                System.StringComparer.OrdinalIgnoreCase);
            foreach (ItemData item in JsonConvert.DeserializeObject<System.Collections.Generic.List<ItemData>>(mineralsJson.text))
                registeredItemIds.Add(item.Id);
            foreach (ItemData item in JsonConvert.DeserializeObject<System.Collections.Generic.List<ItemData>>(herbsJson.text))
                registeredItemIds.Add(item.Id);

            var recipes = new System.Collections.Generic.List<LaboratoryRecipe>
            {
                container.defaultSkillRecipe,
                container.defaultCardRecipe
            };
            recipes.AddRange(container.skillOverrides);
            recipes.AddRange(container.cardOverrides);

            foreach (LaboratoryRecipe recipe in recipes)
            {
                Assert.That(recipe, Is.Not.Null);
                var recipeItemIds = new System.Collections.Generic.HashSet<string>(
                    System.StringComparer.OrdinalIgnoreCase);

                foreach (LaboratoryItemRequirement requirement in recipe.requiredItems)
                {
                    Assert.That(registeredItemIds.Contains(requirement.itemId), Is.True,
                        $"{recipe.id} references unregistered material {requirement.itemId}.");
                    Assert.That(recipeItemIds.Add(requirement.itemId), Is.True,
                        $"{recipe.id} contains duplicate material {requirement.itemId}.");
                    Assert.That(requirement.requiredFromLevel, Is.InRange(1, recipe.maxLabLevel),
                        $"{recipe.id} has a material unlock outside its level range.");
                }

                int CountAtLevel(int level) => recipe.requiredItems.FindAll(
                    requirement => recipe.GetItemQuantity(requirement, level) > 0).Count;

                int previousCount = 0;
                for (int level = 1; level <= recipe.maxLabLevel; level++)
                {
                    int count = CountAtLevel(level);
                    Assert.That(count, Is.GreaterThanOrEqualTo(previousCount),
                        $"{recipe.id} removes materials as its level increases.");
                    previousCount = count;
                }

                Assert.That(CountAtLevel(1), Is.LessThan(CountAtLevel(5)),
                    $"{recipe.id} should add materials at level 5.");
                Assert.That(CountAtLevel(5), Is.LessThan(CountAtLevel(10)),
                    $"{recipe.id} should add materials at level 10.");
                if (recipe.maxLabLevel >= 15)
                {
                    Assert.That(CountAtLevel(10), Is.LessThan(CountAtLevel(15)),
                        $"{recipe.id} should add materials at level 15.");
                    Assert.That(CountAtLevel(15), Is.LessThan(CountAtLevel(20)),
                        $"{recipe.id} should add materials at level 20.");
                }
            }
        }
    }
}
#endif
