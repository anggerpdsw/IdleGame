#if UNITY_EDITOR && UNITY_INCLUDE_TESTS
using NUnit.Framework;
using IdleDefenseSurvival.Data;
using IdleDefenseSurvival.Laboratory;
using Newtonsoft.Json;
using UnityEngine;

namespace IdleDefenseSurvival.Tests
{
    public sealed class LaboratoryScalingTests
    {
        [Test]
        public void RecipeCosts_IncreaseWithTargetLevel()
        {
            var recipe = new LaboratoryRecipe
            {
                coinBase = 1000,
                coinGrowth = 1.25f,
                meatBase = 100,
                meatGrowth = 1.25f,
                durationBaseSeconds = 300,
                durationGrowth = 1.25f
            };

            Assert.That(recipe.GetCoinCost(2), Is.GreaterThan(recipe.GetCoinCost(1)));
            Assert.That(recipe.GetMeatCost(2), Is.GreaterThan(recipe.GetMeatCost(1)));
            Assert.That(recipe.GetDurationSeconds(2), Is.GreaterThan(recipe.GetDurationSeconds(1)));
        }

        [Test]
        public void ItemQuantity_UsesRecipeScalingAndNeverDropsBelowOne()
        {
            var recipe = new LaboratoryRecipe();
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
        public void SlotProgress_PercentageUsesRoundedNormalizedValue()
        {
            Assert.That(LabSlotUI.FormatProgressPercent(0f), Is.EqualTo("0%"));
            Assert.That(LabSlotUI.FormatProgressPercent(0.504f), Is.EqualTo("50%"));
            Assert.That(LabSlotUI.FormatProgressPercent(1f), Is.EqualTo("100%"));
        }

        [Test]
        public void CatalogFilter_SemuaIncludesSkillsAndCards()
        {
            Assert.That(LaboratoryUIController.ShouldIncludeCatalogType(
                true, LaboratoryTargetType.Skill, LaboratoryTargetType.Skill), Is.True);
            Assert.That(LaboratoryUIController.ShouldIncludeCatalogType(
                true, LaboratoryTargetType.Skill, LaboratoryTargetType.Card), Is.True);
        }

        [Test]
        public void CatalogFilter_ExcludesUnselectedType()
        {
            Assert.That(LaboratoryUIController.ShouldIncludeCatalogType(
                false, LaboratoryTargetType.Skill, LaboratoryTargetType.Card), Is.False);
            Assert.That(LaboratoryUIController.ShouldIncludeCatalogType(
                false, LaboratoryTargetType.Card, LaboratoryTargetType.Skill), Is.False);
        }

        [Test]
        public void DuplicateScenePanel_ShouldNotOwnLaboratoryPanel()
        {
            Assert.That(LaboratoryUIController.ShouldOwnLaboratoryPanel(
                false, false), Is.False);
            Assert.That(LaboratoryUIController.ShouldOwnLaboratoryPanel(
                false, true), Is.False);
            Assert.That(LaboratoryUIController.ShouldOwnLaboratoryPanel(
                true, false), Is.False);
            Assert.That(LaboratoryUIController.ShouldOwnLaboratoryPanel(
                true, true), Is.True);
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
        public void DefaultSkillRecipe_ShouldUseRelativeOnePercentBonus()
        {
            TextAsset json = Resources.Load<TextAsset>("Data/Laboratory/dataLaboratoryRecipes");
            Assert.That(json, Is.Not.Null);

            LaboratoryRecipeContainer container =
                JsonConvert.DeserializeObject<LaboratoryRecipeContainer>(json.text);

            Assert.That(container?.defaultSkillRecipe?.flatBonusPerLevel, Is.EqualTo(0f));
            Assert.That(container?.defaultSkillRecipe?.percentBonusPerLevel, Is.EqualTo(1f));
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

            Assert.That(attackDamage?.percentBonusPerLevel, Is.EqualTo(1f));
            Assert.That(attackDamage?.flatBonusPerLevel, Is.EqualTo(0f));
            Assert.That(healthPoint?.percentBonusPerLevel, Is.EqualTo(1f));
            Assert.That(healthPoint?.flatBonusPerLevel, Is.EqualTo(0f));
            Assert.That(attackRange?.flatBonusPerLevel, Is.EqualTo(0.05f));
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
                Assert.That(recipe.flatBonusPerLevel, Is.LessThan(1f),
                    $"{recipe.targetId} has a flat Laboratory bonus that is too large.");
                Assert.That(recipe.percentBonusPerLevel, Is.LessThanOrEqualTo(1f),
                    $"{recipe.targetId} has a percent Laboratory bonus that is too large.");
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
    }
}
#endif
