#if UNITY_EDITOR && UNITY_INCLUDE_TESTS
using System.Collections.Generic;
using System.Reflection;
using IdleDefenseSurvival.Crafting;
using IdleDefenseSurvival.Items;
using IdleDefenseSurvival.Controller;
using NUnit.Framework;

namespace IdleDefenseSurvival.Tests
{
    public sealed class CraftRecipeRepositoryRegressionTests
    {
        private static readonly FieldInfo AllRecipesField = typeof(CraftRecipeRepository).GetField(
            "_allRecipes",
            BindingFlags.Instance | BindingFlags.NonPublic);

        [Test]
        public void GetRecipesForItem_ReturnsLoadedRecipesWithMatchingIngredients()
        {
            var repository = new CraftRecipeRepository();
            var recipes = (Dictionary<string, CraftRecipeData>)AllRecipesField.GetValue(repository);
            var matchingRecipe = new CraftRecipeData
            {
                RecipeId = "recipe_matching_material",
                Ingredients = new[]
                {
                    new CraftIngredient { ItemId = "iron_ore" },
                    new CraftIngredient { ItemId = "IRON_ORE" }
                }
            };
            var otherCategoryRecipe = new CraftRecipeData
            {
                RecipeId = "recipe_matching_consumable",
                Category = ItemCategory.Consumable,
                Ingredients = new[] { new CraftIngredient { ItemId = "iron_ore" } }
            };
            var unrelatedEquipmentRecipe = new CraftRecipeData
            {
                RecipeId = "recipe_unrelated_equipment",
                EquipmentType = EquipmentType.Hat,
                Ingredients = new[] { new CraftIngredient { ItemId = "cloth" } }
            };

            recipes.Add(matchingRecipe.RecipeId, matchingRecipe);
            recipes.Add(otherCategoryRecipe.RecipeId, otherCategoryRecipe);
            recipes.Add(unrelatedEquipmentRecipe.RecipeId, unrelatedEquipmentRecipe);

            var result = repository.GetRecipesForItem("IRON_ORE");

            CollectionAssert.AreEquivalent(
                new[] { matchingRecipe, otherCategoryRecipe },
                result);
        }

        [Test]
        public void GetRecipesForItem_ReturnsEmptyForBlankItemId()
        {
            var repository = new CraftRecipeRepository();

            Assert.IsEmpty(repository.GetRecipesForItem("  "));
        }

        [Test]
        public void CraftCostAffordability_WhiteWhenOwnedMeetsRequired()
        {
            Assert.IsTrue(CraftingUIController.CanAffordAmount(100, 100));
        }

        [Test]
        public void CraftCostAffordability_FalseWhenOwnedIsBelowRequired()
        {
            Assert.IsFalse(CraftingUIController.CanAffordAmount(99, 100));
        }

        [Test]
        public void CraftCostAffordability_AllCurrenciesMustBeAffordable()
        {
            var cost = new CurrencySnapshot(
                gold: 500,
                gem: 20,
                additionalCosts: new[] { new CostEntry { CurrencyId = "Meat", Amount = 250 } });

            Assert.IsTrue(CraftingUIController.CanAffordCurrency(cost, 500, 20, 250));
            Assert.IsFalse(CraftingUIController.CanAffordCurrency(cost, 499, 20, 250));
            Assert.IsFalse(CraftingUIController.CanAffordCurrency(cost, 500, 19, 250));
            Assert.IsFalse(CraftingUIController.CanAffordCurrency(cost, 500, 20, 249));
        }
    }
}
#endif
