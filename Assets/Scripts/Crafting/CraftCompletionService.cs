using System;
using System.Collections.Generic;
using IdleDefenseSurvival.Inventory;
using IdleDefenseSurvival.Core.Interfaces;
using UnityEngine;
using IdleDefenseSurvival.Manager;
using IdleDefenseSurvival.Items;

namespace IdleDefenseSurvival.Crafting
{
    /// <summary>
    /// Handles CLAIM of a ready-to-claim craft job.
    /// Generates deterministic reward using CompletionSeed, adds to inventory, removes job on success.
    /// Called only when player clicks Claim (not automatically on timer completion).
    /// </summary>
    public sealed class CraftCompletionService
    {
        private readonly CraftQueueService _queueService;
        private readonly CraftRecipeRepository _repository;
        private readonly CraftContextBuilder _contextBuilder;
        private readonly CraftRollService _rollService;
        private readonly CraftRewardService _rewardService;
        private readonly IInventoryService _inventory;
        private readonly ISaveService _saveManager;

        /// <summary>jobId, success — canonical event</summary>
        public event Action<string, bool> Claimed;
        /// <summary>jobId, reason — canonical event</summary>
        public event Action<string, string> Failed;
        /// <summary>jobId, recipeId, result items — canonical event</summary>
        public event Action<string, string, InventoryItem[]> Result;

        // Legacy aliases for CraftingManager compatibility
        /// <summary>Legacy alias for Claimed</summary>
        public event Action<string, bool> Completed
        {
            add => Claimed += value;
            remove => Claimed -= value;
        }

        public CraftCompletionService(
            CraftQueueService queueService,
            CraftRecipeRepository repository,
            CraftContextBuilder contextBuilder,
            CraftRollService rollService,
            CraftRewardService rewardService,
            IInventoryService inventory,
            ISaveService saveManager)
        {
            _queueService = queueService;
            _repository = repository;
            _contextBuilder = contextBuilder;
            _rollService = rollService;
            _rewardService = rewardService;
            _inventory = inventory;
            _saveManager = saveManager;
        }

        /// <summary>
        /// Claims a ready-to-claim job: validates, generates reward deterministically, adds to inventory, removes job.
        /// </summary>
        public void ClaimJob(string jobId)
        {
            Debug.Log($"[CraftCompletionService] ClaimJob ENTRY | JobId={jobId}");
            try
            {
                if (_queueService == null)
                {
                    Debug.LogError($"[CraftCompletionService] _queueService is NULL!");
                    Failed?.Invoke(jobId, "Internal error: queue service missing");
                    Claimed?.Invoke(jobId, false);
                    return;
                }
                Debug.Log($"[CraftCompletionService] _queueService={_queueService.GetHashCode()}");
                var job = _queueService.GetJob(jobId);
                Debug.Log($"[CraftCompletionService] GetJob returned job={job != null} | job?.JobId={job?.JobId} status={job?.Status} ready={job?.IsReadyToClaim}");
                if (job == null)
                {
                    Debug.LogWarning($"[CraftCompletionService] Job not found | JobId={jobId}");
                    Failed?.Invoke(jobId, "Job not found!");
                    Claimed?.Invoke(jobId, false);
                    return;
                }

                if (!job.IsReadyToClaim)
                {
                    Debug.LogWarning($"[CraftCompletionService] Job not ready to claim | JobId={jobId}, Status={job.Status}, Progress={job.Progress}");
                    Failed?.Invoke(jobId, "Job not ready to claim");
                    Claimed?.Invoke(jobId, false);
                    return;
                }

                if (!_repository.TryGetRecipe(job.RecipeId, out var recipe))
                {
                    Debug.LogWarning($"[CraftCompletionService] Recipe not found | JobId={jobId}, RecipeId={job.RecipeId}");
                    Failed?.Invoke(jobId, "Recipe not found");
                    Claimed?.Invoke(jobId, false);
                    return;
                }
                Debug.Log($"[CraftCompletionService] Recipe found: {recipe.RecipeId} | DisplayName={recipe.DisplayName}");

                // Use stored CompletionSeed for deterministic reward generation
                long completionSeed = job.CompletionSeed;
                if (completionSeed == 0)
                {
                    Debug.LogWarning($"[CraftCompletionService] Invalid completion seed | JobId={jobId}");
                    Failed?.Invoke(jobId, "Invalid completion seed");
                    Claimed?.Invoke(jobId, false);
                    return;
                }
                Debug.Log($"[CraftCompletionService] CompletionSeed={completionSeed}");

                // Roll and generate rewards using the stored seed
                var context = _contextBuilder.Build();
                Debug.Log($"[CraftCompletionService] Context built: craftingLevel={context.PlayerStats?.CraftingLevel ?? 0} blacksmith={context.PlayerStats?.BlacksmithLevel ?? 0}");
                
                // ----------- Quantity-aware crafting: loop job.Count times with deterministic seed offsets -----------
                int jobCount = Math.Max(1, job.Count);
                var allItems = new List<InventoryItem>();
                bool anyFailure = false;

                for (int qty = 0; qty < jobCount; qty++)
                {
                    int seedForThis = (int)(completionSeed + qty);

                    // Egg recipes bypass roll service - hatch directly
                    if (recipe.IsEgg)
                    {
                        var eggResult = HatchEgg(recipe, seedForThis);
                        if (eggResult != null)
                            allItems.Add(eggResult);
                        continue;
                    }

                    var rollResult = _rollService.RollCraftSeeded(job.RecipeId, context, seedForThis);
                    Debug.Log($"[CraftCompletion] RollCraft qty={qty + 1}/{jobCount} success={rollResult.Success} entries={rollResult.Entries?.Count ?? 0}");

                    if (!rollResult.Success || rollResult.Entries.Count == 0)
                    {
                        anyFailure = true;
                        Debug.LogWarning($"[CraftCompletion] Roll failed for qty {qty + 1}: {rollResult.FailureReason}");
                        break;
                    }

                    var qtyItems = _rewardService.GenerateRewards(rollResult, recipe, context, seedForThis);
                    Debug.Log($"[CraftCompletion] GenerateRewards qty={qty + 1} returned items={qtyItems?.Length ?? 0}");

                    if (qtyItems != null && qtyItems.Length > 0)
                        allItems.AddRange(qtyItems);
                }

                if (anyFailure)
                {
                    Failed?.Invoke(jobId, "Crafting failed for one or more quantities");
                    Claimed?.Invoke(jobId, false);
                    return;
                }

                Debug.Log($"[CraftCompletionService] Total generated items={allItems.Count} (job.Count={jobCount})");

                // Preflight and apply the complete output batch. If capacity cannot fit
                // every item, the job remains claimable and none of its outputs are added.
                if (!_inventory.AddItemsAtomically(allItems))
                {
                    Failed?.Invoke(jobId, "Inventory cannot fit all craft rewards");
                    Claimed?.Invoke(jobId, false);
                    return;
                }

                // All rewards applied successfully — remove job from queue
                bool removed = _queueService.RemoveJob(jobId);
                if (!removed)
                {
                    Failed?.Invoke(jobId, "Craft job could not be removed after reward grant");
                    Claimed?.Invoke(jobId, false);
                    return;
                }

                _saveManager.PersistCurrentStateDurably();

                // Progression notifications are post-commit bookkeeping. They must not
                // turn a completed inventory grant back into a retryable claim.
                var account = AccountManager.Instance;
                if (account != null)
                {
                    foreach (var item in allItems)
                    {
                        try
                        {
                            LevelType expType;
                            string desc;

                            if (item.GetItemCategory() == ItemCategory.Consumable)
                            {
                                expType = LevelType.Alchemist;
                                desc = $"Craft Potion: {item.GetRarity()} {item.ItemId}";
                            }
                            else // Equipment, Material, etc.
                            {
                                expType = LevelType.Blacksmith;
                                desc = $"Craft Equipment: {item.GetRarity()} {item.GetEquipmentType()}";
                            }

                            account.AddExp((int)item.GetRarity(), expType, desc);
                        }
                        catch (Exception exception)
                        {
                            Debug.LogException(exception);
                        }
                    }
                }

                Claimed?.Invoke(jobId, true);
                if (allItems.Count > 0)
                    Result?.Invoke(jobId, job.RecipeId, allItems.ToArray());
            }
            catch (Exception ex)
            {
                Debug.LogError($"[CraftCompletionService] Unexpected exception | JobId={jobId}, ex={ex}");
                Failed?.Invoke(jobId, "Internal error");
                Claimed?.Invoke(jobId, false);
            }
        }

        /// <summary>
        /// Hatch egg recipe: grant pet or upgrade duplicate.
        /// No InventoryItem returned - pet goes directly to PetManager.
        /// </summary>
        private InventoryItem HatchEgg(CraftRecipeData recipe, int seed)
        {
            var petManager = IdleDefenseSurvival.Pet.PetManager.Instance;
            if (petManager == null)
            {
                Debug.LogError("[CraftCompletion] PetManager not found - cannot hatch egg");
                return null;
            }

            string petId;
            bool isNewPet;

            // Specific pet or random by rarity
            if (!string.IsNullOrEmpty(recipe.SpecificPetId))
            {
                petId = recipe.SpecificPetId;
            }
            else
            {
                petId = petManager.GetRandomPetByRarity(recipe.Rarity, seed);
                if (string.IsNullOrEmpty(petId))
                {
                    Debug.LogError($"[CraftCompletion] No pet found for rarity {recipe.Rarity}");
                    return null;
                }
            }

            // Grant or upgrade
            string result = petManager.HandleEggHatch(petId, out isNewPet);
            if (string.IsNullOrEmpty(result))
            {
                Debug.LogError($"[CraftCompletion] Failed to hatch pet {petId}");
                return null;
            }

            Debug.Log($"[CraftCompletion] Hatched {petId} (new={isNewPet})");

            // Pet tidak masuk inventory - return null
            // UI pet unlock/duplicate handled via PetManager events
            return null;
        }
    }
}