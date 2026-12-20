# Task History

Use concise, searchable entries for completed development tasks.

Template:

```text
## YYYY-MM-DD - <Task ID or title>
- Request:
- Systems:
- Files changed:
- Agents/skills:
- Existing systems reused:
- Decisions:
- Verification:
- Remaining issues:
```

## 2026-12-20 - Additive save version compatibility
- Request: Fix the version-9 save load error by defaulting fields missing from an older additive save; write new saves as version 1.
- Systems: SaveManager version validation, SaveData defaults, inventory/equipment collection defaults, and save documentation.
- Files changed: `SaveManager.cs`, `SaveData.cs`, `GameConstants.cs`, `IInventoryService.cs`, `IEquipmentService.cs`, `SaveMigrationRegressionTests.cs`, `SaveManager_Design.md`, design `README.md`, `CLAUDE.md`, and this history.
- Existing systems reused: Existing `SaveManager.LoadFromDisk`, `NormalizeSaveDefaults`, and inventory/equipment validation.
- Decisions: Accept versions 1-9, default absent current-schema fields, tag loaded data with the current write version 1, and block versions outside the supported range. Do not convert incompatible field shapes (including legacy per-pet `unlockedSlots`) or discard the original blocked save.
- Verification: `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with 5 warnings and 0 errors; scoped `git diff --check` passed. EditMode tests were not run because Unity was already active.
- Remaining issues: Runtime load/save/reload and Unity EditMode validation remain unverified.

## 2026-12-20 - Fresh account mission and Skill Tree initialization
- Request: Ensure a new level-1 account starts with one active Mission slot and can use its initial Skill Tree point.
- Systems: Fresh-save loading, `OnSaveLoaded` subscribers, Mission generation, Skill Tree choice generation.
- Files changed: `SaveManager.cs`, `SaveMigrationRegressionTests.cs`, `Mission_Design.md`, `Attribute_Design.md`, and this history.
- Existing systems reused: The normal save-load apply/notify flow, `MissionService.OnSaveLoaded`, and `SkillTreeBonusManager.OpenSkillTreeSelection`.
- Decisions: Route a missing-save payload through the same normalization, application, and notification path as a disk-loaded payload; publish `LastLoadedSaveData` before notifying subscribers. Keep the existing default of one Mission slot and one Skill Tree point at level 1.
- Verification: `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with 5 existing warnings and 0 errors; `git diff --check` passed. Added a focused EditMode regression test for data availability during `OnSaveLoaded`; Unity EditMode tests were not run because no standalone test project is available in this environment.
- Remaining issues: Unity Play Mode confirmation of the first-run Mission and Skill Tree UI remains required.

## 2026-12-20 - Laboratory material cost row layout
- Request: Make `MaterialCostSlotPrefab` visible and readable in the Laboratory detail view.
- Systems: Scene-authored Laboratory cost list, vertical layout sizing, and prefab TMP/Image presentation.
- Files changed: `MaterialCostSlotPrefab.prefab`, `Laboratory.unity`, `Laboratory_Design.md`, and this history.
- Existing systems reused: The scene's existing `VerticalLayoutGroup`, prefab hierarchy, and Laboratory palette.
- Decisions: The cost container controls child height, but the row prefab did not declare a preferred height, so its text layout could collapse. Added a 40-pixel `LayoutElement`, widened the row/container, and adjusted text alignment/autosizing.
- Verification: Confirmed the prefab's component references and LayoutElement script GUID; prefab/design-doc `git diff --check` passed. Unity visual preview was not rerun. The broader scene diff contains unrelated trailing whitespace in serialized empty fields, left untouched.
- Remaining issues: Confirm the updated layout at normal resolution and with later-level recipes that show more materials.

## 2026-12-20 - Laboratory income-scaled currency costs
- Request: Balance Laboratory Gold and Meat upgrade costs against progression income; target approximately 2.51 hours of normal game income per upgrade.
- Systems: Laboratory recipes, wave progression, daily reward estimates, UI affordability preview, and atomic research payment.
- Files changed: `LaboratoryData.cs`, `LaboratoryManager.cs`, `LaboratoryUIController.cs`, `SaveManager.cs`, `WaveManager.cs`, `WaveProgressData.cs`, `dataLaboratoryRecipes.json`, `LaboratoryScalingTests.cs`, `Laboratory_Design.md`, `Wave_Design.md`, `SaveManager_Design.md`, `FEATURE_REGISTRY.md`, and this history.
- Existing systems reused: Saved run-income totals and wave progress in `SaveManager`, wave duration in `WaveManager` / `dataWave.json`, `DailyRewardProvider`, and the existing atomic research transaction.
- Decisions: Keep recipe level-growth costs as a minimum, and floor Gold/Meat costs to the larger of persisted average run income per wave projected over 2.51 hours at normal 1x game speed or the prorated daily reward. Preserve cumulative run totals for daily rewards; store separate per-wave averages for Laboratory pricing, save new records immediately, and use a legacy-save fallback from run totals/highest wave. Do not let the game-speed button change the price.
- Verification: `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded in 9m15s with 0 errors and 40 warnings (Unity package/editor warnings plus 5 existing runtime-code warnings); `git diff --check` passed. No standalone test `.csproj` was found, and Unity EditMode tests were not run.
- Remaining issues: The run-average estimate still needs validation against observed earnings across tiers and wave progress; tune `targetUpgradeIncomeHours` if playtests show imbalance.

## 2026-12-20 - Individual Laboratory Skill icons
- Request: Give every Laboratory Skill its own name-matched icon and load it through the existing resource cache.
- Systems: Laboratory catalog, selected Skill detail, active research slots, Resources assets, and EditMode coverage.
- Files changed: `ResourceCache.cs`, `LaboratoryUIController.cs`, `LaboratoryScalingTests.cs`, 42 Skill icon PNGs with Unity metadata, `Laboratory_Design.md`, `FEATURE_REGISTRY.md`, and this history.
- Agents/skills: feature-implementation, unity-scene-integration.
- Existing systems reused: `SkillType`, `ResourceCache.Load<Sprite>`, and the scene-authored category filter icons.
- Decisions: Add one icon named after each of the 42 non-`None` `SkillType` values; load icons only when a Skill is displayed, cache them per Laboratory controller, and report a missing icon once. Keep category filter and Card icons unchanged.
- Verification: `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with 5 unrelated warnings and 0 errors; all 42 PNGs are distinct 128x128 sprites with unique Unity GUIDs; changed-scope `git diff --check` passed.
- Remaining issues: Unity EditMode execution and in-Editor import/scene display validation were unavailable.

## 2026-12-14 - Laboratory completed-research claim freeze
- Request: Reduce the Laboratory freeze reported when research has completed and can be claimed.
- Systems: Laboratory claim flow, stat modifiers, Card runtime notifications, UI refresh, and EditMode coverage.
- Files changed: `LaboratoryManager.cs`, `LaboratoryUIController.cs`, `CardModifierService.cs`, `LaboratoryScalingTests.cs`, `Laboratory_Design.md`, `POINTS.md`, `FEATURE_REGISTRY.md`, and this history.
- Agents/skills: bug-investigation.
- Existing systems reused: `ModifierManager.UpdateModifier`, `CardRuntimeManager.UpgradeCard`, `CardModifierService` notifications, and `OnLaboratoryUpdated`.
- Decisions: Apply only the changed Skill modifier on claim; avoid reinitializing equipped Cards while preserving dependent Card UI/stat notifications; rely on the manager's update event instead of refreshing the full UI twice. Keep the claim reentrancy guard and verify the UTC completion boundary.
- Verification: `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with 5 warnings and 0 errors; `git diff --check` passed. Added a claim-readiness EditMode regression test, but Unity EditMode and Play Mode execution were unavailable, so the exact runtime freeze remains unverified.
- Remaining issues: If the stall persists, determine whether it occurs on scene entry or only after clicking Claim; synchronous `SaveManager.SaveAll()` remains on the successful claim path and may also contribute on slow storage.

## 2026-12-16 - Laboratory skill categories and icons
- Request: Remove the All filter, split Skill browsing into Attack, Defense, and Economy, and create icons for the Laboratory skill categories.
- Systems: Laboratory catalog filters, SkillType categorization, scene tabs, resource sprites, and EditMode coverage.
- Files changed: `LaboratoryUIController.cs`, `Laboratory.unity`, `LabSkill_Attack.png`, `LabSkill_Defense.png`, `LabSkill_Economy.png` with Unity metadata, `LaboratoryScalingTests.cs`, `Laboratory_Design.md`, `POINTS.md`, `FEATURE_REGISTRY.md`, and this history.
- Agents/skills: `unity-scene-integration`.
- Existing systems reused: Existing Laboratory skill catalog cards, category-independent Card filter, `SkillType`, and UGUI/TMP tab group.
- Decisions: Keep Cards as a separate filter; map all non-None `SkillType` values into exactly one of the three categories. Use the category icon for each corresponding skill card, detail view, and active research slot. Create the Card tab dynamically because the authored scene now uses all three existing tab objects for Skill categories.
- Verification: `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with 5 existing warnings and 0 errors; changed-file `git diff --check` passed; static checks found all 42 non-None skills categorized and unique icon GUIDs. Unity EditMode execution, sprite import, and Play Mode scene visual/input verification were not run.
- Remaining issues: Verify generated Card tab sizing and icon import/display in Unity Editor.

## 2026-12-14 - Inventory expansion cost balance
- Request: Fix the decreasing inventory expansion Gem cost curve before release.
- Systems: Inventory capacity configuration and EditMode cost regression coverage.
- Files changed: `InventoryItem.cs`, `InventoryExpansionCostTests.cs`, `Inventory_Design.md`, `POINTS.md`, and this history.
- Agents/skills: bug-investigation, feature-implementation, regression-check.
- Existing systems reused: Existing 8-slot-per-expansion layout, Gem economy, and `InventoryConfig.GetExpansionCost`.
- Decisions: Use `round(10 * 1.5^expansionIndex)` so the Gem cost rises progressively. Each package remains 8 slots; Gold and Meat are unaffected.
- Verification: Pending C# build and Unity EditMode test execution.
- Remaining issues: Confirm final economy balance and expansion UX in Play Mode.

## 2026-12-14 - Attribute and Skill Tree level-up points
- Request: Fix the missing +1 Skill Tree point when the player levels up while attribute points remain unspent.
- Systems: Player level-up events, AccountData, SkillTreeBonusManager, save initialization, and EditMode regression coverage.
- Files changed: `SkillTreeBonusManager.cs`, `SkillTreePointRegressionTests.cs`, `Attribute_Design.md`, `POINTS.md`, and this history.
- Agents/skills: bug-investigation, regression-check.
- Existing systems reused: Existing `AccountManager.OnLevelUp`, `SaveManager` persistence, and `SkillTreeBonusData.allocatedSkills`.
- Decisions: Attribute points and Skill Tree points remain independent. Skill Tree balance is reconciled as `level - allocatedSkillPoints`, and singleton event subscription retries across Awake/Start/save-load timing. Confirmation rejects allocation without an available Skill Point.
- Verification: Pending Unity C# build and EditMode test execution.
- Remaining issues: Confirm runtime level-up behavior and save/reload recovery in Play Mode.

## 2026-12-14 - Laboratory hang/open freeze fix
- Request: Stop Laboratory scene opening and button presses from hanging or freezing.
- Systems: Laboratory UI lifecycle, catalog rebuild, event subscriptions, scene hierarchy, and regression tests.
- Files changed: `LaboratoryUIController.cs`, `LaboratoryScalingTests.cs`, `Laboratory_Design.md`, and this handoff.
- Agents/skills: bug-investigation, feature-implementation, regression-check.
- Existing systems reused: Existing Laboratory scene hierarchy, catalog slot prefabs, inventory/currency events, and Laboratory state model.
- Decisions: Reentrancy guard all `RefreshAll` calls; cache catalog rebuild by target level and in-progress state; remove subscriptions before readding them; disable duplicate/placeholder controller components that lack the scene hierarchy.
- Verification: `dotnet build Assembly-CSharp.csproj --no-restore -m:1` and JSON validation pending final run.
- Remaining issues: Unity Play Mode freeze reproduction and event-log confirmation remain required.

## 2026-12-14 - Missing herb monster drops
- Request: Add obtainable monster drops for ginseng, nightshade, wolfsbane, mandrake_root, and poison_ivy.
- Systems: Enemy drop data, herb/potion materials, enemy drop design, herb design, and EditMode regression coverage.
- Files changed: `Assets/Resources/Data/dataEnemy.json`, `EnemyHerbDropRegressionTests.cs`, `EnemyDrop_Design.md`, `Herb_Design.md`, `POINTS.md`, and this handoff.
- Agents/skills: bug-investigation, feature-implementation, data-json-validation, regression-check.
- Existing systems reused: Existing `EnemyData.dropItems`, `EnemyRewardDistributor`, `InventoryService`, T1 herb rarity, and relevant monster families.
- Decisions: No new monsters or combat/spawn tuning were added. Ginseng uses Swamp Brute/Mushroom Beast, Nightshade uses Dark Sage/Venom Lizard, Wolfsbane uses Steel/Ice Wolf, Mandrake uses Burrower/Corrupted Drake, and Poison Ivy uses Moss Slime/Venom Lizard. Each source is T1 with 0.25% weight and 1-2 quantity.
- Verification: `dataEnemy.json` is valid JSON; 90 enemies parse; all five herbs have two distinct sources; no duplicate drop entries; `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with 0 warnings and 0 errors.
- Remaining issues: Unity EditMode test execution and live drop-rate observation remain unverified.

## 2026-12-14 - Laboratory skill scaling audit
- Request: Audit every Laboratory skill upgrade so a single level does not grant an oversized or inappropriate bonus.
- Systems: Laboratory recipes, skill modifiers, Laboratory UI preview, design documentation, and EditMode scaling tests.
- Files changed: `dataLaboratoryRecipes.json`, `LaboratoryScalingTests.cs`, `Laboratory_Design.md`, `POINTS.md`, and this handoff.
- Agents/skills: bug-investigation, feature-implementation, regression-check.
- Existing systems reused: Existing Laboratory recipe override system, `StatModifier`, `ModifierCalculator`, and `PlayerStatsManager`.
- Decisions: Use `+1%` relative scaling for ordinary skills. Preserve small explicit flat/count bonuses for base-zero skills and use `+0.05` for Attack Range, `+1%` for Attack Damage/Health Point, and `+0.5%` relative for Hit Rate.
- Verification: JSON parses successfully with 25 explicit overrides; `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with 0 errors. Added focused tests for default, high-impact, and conservative override scaling.
- Remaining issues: Unity Test Runner and Play Mode verification remain pending.

## 2026-12-14 - Laboratory sci-fi layout and slot progress
- Request: Redesign the Laboratory scene to resemble the supplied sci-fi upgrade reference and provide a clearer research slot progress area.
- Systems: Laboratory UI theme, research slot cards, catalog cards, material cost cards, and Laboratory design documentation.
- Files changed: `LaboratoryUIController.cs`, `LabSlotUI.cs`, `LabCatalogItemUI.cs`, `LabMaterialCostUI.cs`, `LaboratoryScalingTests.cs`, `Laboratory_Design.md`, and this handoff.
- Agents/skills: feature-implementation, regression-check, project repository instructions.
- Existing systems reused: Existing Laboratory scene hierarchy, slot bindings, countdown/claim flow, TMP/UGUI components, catalog grids, and current research state model.
- Decisions: Use deeper navy/blue panel styling, wider 154-pixel slot cards, explicit progress percentage over the slider, and blue/gold action affordances while preserving the existing runtime behavior.
- Verification: `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with 0 errors; focused progress percentage test coverage was added.
- Remaining issues: Unity Play Mode visual confirmation is still required to verify final spacing across target resolutions.

## 2026-12-14 - Laboratory Unicode and Semua filter freeze
- Request: Remove unsupported TMP Unicode arrows and prevent the Laboratory UI from stopping or becoming unresponsive after pressing `Semua`.
- Systems: Laboratory detail text, catalog filter rebuild, currency/inventory refresh, and EditMode coverage.
- Files changed: `LaboratoryUIController.cs`, `LaboratoryScalingTests.cs`, `Laboratory_Design.md`, and this handoff.
- Agents/skills: bug-investigation, feature-implementation, regression-check.
- Existing systems reused: Existing Laboratory catalog, TMP text fields, Unity event subscriptions, and catalog item prefabs.
- Decisions: Replace unsupported level arrows with ASCII `->`; re-entering the current filter is ignored; catalog rebuild is guarded; currency/inventory events refresh slots and detail costs without rebuilding all catalog cards.
- Verification: `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with 0 errors. Added filter and ASCII-safe progress regression cases.
- Remaining issues: Runtime Play Mode confirmation remains required for the exact freeze symptom and final TMP display.

## 2026-12-12 - Laboratory skill and card research
- Request: Implement the existing Laboratory scene as a five-slot, save-persistent skill/card upgrade system with Gem slot unlocks, UTC offline timers, scaling Gold/Meat/Herb/Mineral costs, and gameplay effects.
- Systems: Laboratory runtime/UI, save migration v9, economy, inventory, card runtime, skill modifiers, and scene navigation.
- Files changed: `LaboratoryManager.cs`, `LaboratoryData.cs`, `LaboratoryUI.cs`, `LaboratoryScalingTests.cs`, `dataLaboratoryRecipes.json`, `Laboratory_Design.md`, save/Card runtime/constants data, design index, feature registry, and this handoff.
- Agents/skills: feature-implementation, codebase-memory, project repository instructions.
- Existing systems reused: `SaveManager.TryExecuteAtomicSaveTransaction`, `EconomyManager`, `InventoryService`, `CardRuntimeManager`, `ModifierManager`, `CardDatabase`, `ItemDatabase`, and existing UGUI/TMP patterns.
- Decisions: Slot 1 starts unlocked; slots 2-5 cost 50/150/300/500 Gem. All active research uses UTC ticks and one research per slot. Skills use permanent flat/percent modifiers; cards use effective Laboratory level in Card runtime while preserving duplicate-based base card level. Recipe JSON supplies defaults and target overrides.
- Verification: C# build is in progress or must be confirmed after the Unity project finishes generating; JSON recipe parsing and the focused scaling test were added. Unity scene and Play Mode runtime verification remain required.
- Remaining issues: Confirm the runtime-generated Canvas in the blank Laboratory scene, Test Runner licensing, save migration v8→v9, and currency/item transactions in Play Mode.
```

## 2026-11-28 - Initial Copilot workflow setup
- Request: Create a persistent, repository-aware AI agent and skill ecosystem.
- Systems: Repository instruction, agent routing, project knowledge, save-design synchronization.
- Files changed: `.github/copilot-instructions.md`, `.github/agents/`, `.github/skills/`, `.github/project-knowledge/`, save design references.
- Agents/skills: project-orchestrator workflow; project-discovery, feature-implementation, regression-check, documentation-sync.
- Existing systems reused: existing `CLAUDE.md`, design documentation index, codebase-memory graph, and `.claude/settings.json` MCP configuration.
- Decisions: No gameplay code or data changed; setup uses a compact central orchestrator plus focused specialists and task-oriented skills.
- Verification: Existing `.github` configuration was absent; repository structure and current save constants were inspected; codebase-memory project was ready and key source paths had no recorded coverage gap.
- Remaining issues: Unity scene/prefab/play-mode validation was not executed; event runtime activation and objective/reward gaps remain unverified.

## 2026-11-28 - Blender 3D asset workflow
- Request: Add an agent and skills for Blender modeling of characters, monsters, equipment, terrain, and maps.
- Systems: Copilot agent routing, asset authoring, Blender-to-Unity integration guidance.
- Files changed: `.github/agents/blender-3d-assets.agent.md`, `.github/skills/blender-modeling/`, `.github/skills/blender-unity-asset-integration/`, project routing/context/registry.
- Agents/skills: `blender-3d-assets`; `blender-modeling`; `blender-unity-asset-integration`; existing `unity-scene-integration` remains for scene/prefab lifecycle.
- Existing systems reused: Existing project instructions, art folder conventions, and Unity scene integration workflow.
- Decisions: Keep 2D presentation as default; use Blender only when 3D assets are explicitly requested. Prefer editable `.blend` sources and FBX exports where appropriate; keep scene/prefab changes opt-in.
- Verification: Confirmed Blender 5.3 executable exists at the requested path and Unity version is 6000.3.18f1. No common model format files were found under `Assets/` during inspection.
- Remaining issues: No model was created or imported; actual visuals, export settings, Unity import, prefab wiring, and runtime suitability remain unverified.

## 2026-11-28 - Atomic mission reward claims
- Request: Implement the approved expanded transaction for mission item and currency rewards.
- Systems: Mission, reward popup, inventory, economy, and save persistence.
- Files changed: Mission/reward/economy/inventory/save services, reward popup, focused EditMode test, and related design documentation.
- Agents/skills: `cross-system-impact`, `save-migration`, `feature-implementation`, `regression-check`.
- Existing systems reused: `InventoryService.AddItemsAtomically`, `SaveManager.GatherAllData`/`PersistDurably`, and the existing mission/reward popup flow.
- Decisions: Keep the existing save schema; apply item, currency, mission status, and cooldown before writing one full snapshot. Preserve the prior save if atomic file replacement fails. Leave the mission claimable when validation fails.
- Verification: `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with five existing warnings; changed-file diagnostics reported no errors; `git diff --check` passed. VS Code test discovery found no runnable test items, so Unity EditMode execution remains unverified.
- Remaining issues: Broader audit follow-ups remain for the skill-tree point-accounting documentation/code mismatch and historical stackable-save compatibility.

## 2026-11-28 - Ingredient-based recipe lookup
- Request: Resolve the `GetRecipesForItem` contract by returning recipes that use the requested item as an ingredient.
- Systems: Crafting recipe repository and `ICraftService` API documentation.
- Files changed: `Assets/Scripts/Crafting/CraftRecipeRepository.cs`, `Assets/Scripts/Items/ICraftService.cs`, `Assets/Resources/Data/Design/Crafting_Design.md`, and `Assets/Tests/EditMode/CraftRecipeRepositoryRegressionTests.cs`.
- Agents/skills: `cross-system-impact`, `feature-implementation`, `regression-check`.
- Existing systems reused: Loaded `CraftRecipeData.Ingredients`, including injected ingredients after recipe loading.
- Decisions: Match IDs case-insensitively across all recipe categories and unlock states; blank IDs return no results. This is ingredient lookup only, not output lookup.
- Verification: `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with five existing warnings; `git diff --check` passed. Unity EditMode execution could not run because the Unity CLI had no licensing access token and produced no test results.
- Remaining issues: Broader audit follow-ups remain for skill-tree point-accounting documentation/code mismatch and historical stackable-save compatibility. Equipment output IDs are currently derived from recipe display names in `CraftRewardService` and still lack an explicit stable output-ID field.

## 2026-11-28 - Projectile cleanup and Ravager charge
- Request: Diagnose projectiles stopping and accumulating; make Ravager approach, telegraph, and dash straight toward the player's telegraph-time position.
- Systems: Projectile pooling/lifecycle and enemy charge behavior.
- Files changed: `Assets/Scripts/Player/Projectile/Projectile.cs`, `Assets/Prefabs/Bullet.prefab`, `Assets/Scripts/Enemy/EnemyAi.cs`, `Assets/Scripts/Enemy/EnemyData.cs`, `Assets/Resources/Data/dataEnemy.json`, focused EditMode tests, the feature registry, and projectile/enemy design docs.
- Agents/skills: `bug-investigation`, `feature-implementation`, `regression-check`, `cross-system-impact`, `documentation-sync`.
- Existing systems reused: `EnemyDeathHandler.OnEnemyKilled`, `ProjectilePool`, the existing enemy movement/attack flow, and JSON-backed `EnemyData`.
- Decisions: Return projectiles when a target is dead or inactive and impose a finite Bullet-prefab lifetime; reset dead-target state on bounce/pierce retargets. Ravager locks its dash direction at wind-up start, cancels wind-up when stunned, and applies direct contact damage only once per dash.
- Verification: `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with five existing warnings; `git diff --check` passed; `dataEnemy.json` parses successfully; editor diagnostics found no errors. VS Code discovered no runnable test items for the new EditMode file, so the tests did not execute.
- Remaining issues: Unity EditMode/play-mode validation remains necessary for the new regression cases and Physics2D contact damage; no runtime validation has been performed.

## 2026-11-28 - Card and architecture agent ecosystem
- Request: Add exactly two repository agents—a Card System Specialist and a Project Architecture & Consistency Specialist—with focused skills and explicit routing/synergy.
- Systems: Repository agent/skill ecosystem, Card ownership, cross-domain handoffs, architecture and source-of-truth audits.
- Files changed: Added `.github/agents/card-system-specialist.agent.md` and `.github/agents/project-architecture-guardian.agent.md`; added six Card skills and four architecture/ecosystem skills under `.github/skills/`; updated `AGENT_ROUTING.md`, `.github/copilot-instructions.md`, the orchestrator/combat/progression agent instructions, and `project-flow-consistency-audit`; updated this history and `Assets/Resources/Data/Design/POINTS.md`.
- Agents/skills: Exactly two new agents; `card-effect-audit`, `card-implementation`, `card-balance-review`, `card-data-validation`, `card-runtime-tracing`, `card-regression-testing`, `agent-ecosystem-management`, `skill-ecosystem-management`, `single-source-of-truth-audit`, and `agent-handoff-coordination`.
- Existing systems reused: `project-orchestrator` remains the sole coordinator; reused and extended `project-flow-consistency-audit`, `cross-system-impact`, `feature-implementation`, `data-json-validation`, `save-migration`, `regression-check`, and `documentation-sync`; preserved `progression-balance`, `gameplay-combat`, `data-save`, `ui-scene`, and `qa-code-review` ownership boundaries.
- Decisions: Card Specialist owns Card-side behavior and Card-specific tuning; other specialists retain their domains. The Architecture Guardian audits and maintains ecosystem routing but does not become a second orchestrator or implement unapproved consolidation. No animation agent was added because this scoped request specified exactly two agents.
- Verification: Confirmed 10 repository agent files (8 existing + 2 new) and 22 skill files (12 existing + 10 new), unique frontmatter names, required skill references, routing entries for all repository agents/new skills, and clean formatting for new files. `git diff --check` passed; it emitted only existing line-ending warnings. No gameplay code changed and no Unity tests were required.
- Remaining issues: Existing modified/untracked worktree content was preserved and not audited as part of this agent/skill task. Unity runtime behavior is outside this documentation-only change.

## 2026-11-29 - Card data and runtime audit
- Request: Audit all 85 cards in `dataCard.json` against registered behavior, event dispatch, gameplay consumers, persistence, and descriptions; fix confirmed mismatches.
- Systems: Card behavior/runtime, player attacks/projectile pooling, enemy damage attribution, enemy death effects, wave lifecycle, card save data, and card descriptions.
- Files changed: Corrected affected Card behaviors and descriptions; added additive World Breaker progress fields to `OwnedCardData` and both `SaveManager` copy paths; corrected player-damage source classification in `EnemyAi`; synchronized `Card_Design.md`, `Wave_Design.md`, and `POINTS.md`; added focused EditMode regression cases.
- Findings fixed: Death Momentum's duplicate kill callback; Overcharge's overwritten high-mana charge; Last Bullet's projectile-time state loss/evasion bypass; Echo Shot's ignored delay/target; Shrapnel stopping at a dead collider; Volatile Core's immediate player-centered burst; Overkill Conversion's missing ratio/level cap/free equip stack/repeated expiry decrement; World Breaker's missing persistence and excluded Bleed, Shrapnel, Blood Trail, and Pet damage sources; Feast or Famine and Death Momentum's fixed damage values; wave-start/reset subscriptions; and mismatched descriptions/stack limits for Elite/Boss Hunter, Crazy Gambler, Desperados, Storm Charger, Apocalypse Engine, World Breaker, and Apex Evolution.
- Verification: Audited all 85 Card definitions and 49 registered behavior implementations. `dotnet build Assembly-CSharp.csproj --no-restore` succeeded with 5 warnings and 0 errors; `dataCard.json` parsed successfully; `git diff --check` passed. Unity EditMode tests were not executed: Unity batch mode could not acquire a licensing access token and test discovery found no matching runnable tests.
- Decisions: Overkill Conversion uses `(overkill damage / enemy max HP) * 3%`, capped by the card's `CurrentValue` per kill and 30% total; one successful gain refreshes the 4-second shared duration. Last Bullet applies to one projectile (the first of the volley) and snapshots its card modifiers so pooled projectiles cannot inherit them.
- Remaining issues: Unity EditMode and PlayMode runtime behavior remains unverified. The five build warnings are in existing UI/Projectile fields and were not changed as unrelated.

## 2026-11-29 - Projectile stall recurrence
- Request: Diagnose and fix projectiles stopping mid-flight across enemy, pet, and player attacks.
- Systems: Shared `Projectile` movement/hit detection, pool initialization, and projectile lifecycle tests.
- Files changed: `Assets/Scripts/Player/Projectile/Projectile.cs`, `Assets/Tests/EditMode/ProjectileAndRavagerLifecycleTests.cs`, `Assets/Resources/Data/Design/Projectile_Design.md`, `CLAUDE.md`, `FEATURE_REGISTRY.md`, `POINTS.md`, and this history.
- Findings fixed: All projectile owners share the Bullet prefab and `Projectile` movement path. Movement now explicitly advances its kinematic Rigidbody2D with `MovePosition`; initialization synchronizes the Rigidbody2D position after pooled transform relocation; target-distance fallback resolves a shot at the configured hit radius if a trigger callback is missed, avoiding a stationary zero-direction shot.
- Verification: `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with 5 warnings and 0 errors; `git diff --check` passed. Added a focused EditMode regression for a projectile reaching a nearby enemy without a trigger callback. Unity EditMode/PlayMode tests were not run because the Unity batch process cannot acquire a licensing access token.
- Remaining issues: Runtime confirmation across player, pet, and enemy projectiles remains necessary; the test runner limitation prevents execution here.

## 2026-11-29 - Ravager stationary charge behavior
- Request: Change Ravager to stop rather than chase and charge in a straight line toward the player's position captured at wind-up start.
- Systems: Enemy AI charge state machine and Ravager regression coverage.
- Files changed: `Assets/Scripts/Enemy/EnemyAi.cs`, `Assets/Tests/EditMode/ProjectileAndRavagerLifecycleTests.cs`, `Assets/Resources/Data/Design/Enemy_Design.md`, `FEATURE_REGISTRY.md`, `POINTS.md`, and this history.
- Decisions: Ravager remains stationary outside attack range; charge starts when cooldown is ready, not when it reaches attack range. The direction remains locked at wind-up start, so the player can dodge during the telegraph. Existing JSON wind-up/dash/cooldown values and range-gated normal attacks remain unchanged.
- Verification: `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with 5 warnings and 0 errors; `dataEnemy.json` Ravager charge fields parsed and `git diff --check` passed. Unity EditMode/PlayMode execution remains unavailable because the Unity batch process cannot acquire a licensing token.
- Remaining issues: Confirm charge reach and contact damage in Play Mode.

## 2026-11-29 - Projectile target and Ravager charge follow-up
- Request: Fix recurring enemy projectiles that stop and ensure Ravager behaves like a straight-line arrow rather than continuing to follow the player.
- Systems: Shared projectile target resolution and pooling; Ravager charge movement and knockback handling.
- Files changed: `Assets/Scripts/Player/Projectile/Projectile.cs`, `Assets/Scripts/Enemy/EnemyAi.cs`, `Assets/Tests/EditMode/ProjectileAndRavagerLifecycleTests.cs`, projectile/enemy design docs, `FEATURE_REGISTRY.md`, `POINTS.md`, and this history.
- Decisions: Enemy projectile targets resolve the Player component through the target hierarchy; an invalid target logs an explicit error and returns the projectile to its pool rather than allowing a zero-direction stall. Ravager snapshots the target point at wind-up, charges in the locked direction, and stops at that point or the configured duration cap. Knockback cannot redirect an active dash; a stun cancels wind-up and clears drift.
- Verification: `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with 5 warnings and 0 errors; `git diff --check` passed. A focused Unity EditMode run exited with code 1 before producing test results because the Unity licensing client reported that the access token was unavailable.
- Remaining issues: Runtime confirmation of enemy projectile movement/hits, Ravager endpoint, and charge contact damage is still required; Unity tests need a usable editor licensing token.

## 2026-11-29 - Crafting Meat cost rebalance
- Request: Lower crafting Meat prices to reflect actual game income without changing other currencies, drops, feeding, or upgrade costs.
- Systems: Shared crafting currency cost constants, rarity-scaled craft cost resolution, Meat income documentation.
- Files changed: `Assets/Scripts/Utilities/GameConstants.cs`, `Assets/Resources/Data/Design/Crafting_Design.md`, `Assets/Resources/Data/Design/Economy_Design.md`, `Assets/Resources/Data/Design/POINTS.md`, and this history.
- Decisions: Set rarity-1 base Meat costs to 500 (equipment), 50 (potion), and 300 (pet egg), approximately one, one-tenth, and three-fifths of the guaranteed 500-Meat daily reward. Preserve the existing linear rarity multiplier and count scaling; rarity 6 costs are 2,250/225/1,350. Gold, gems, recipe costs, materials, Meat drops, pet feeding, and upgrade costs remain unchanged. No constant-only test was added.
- Verification: `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with 5 existing warnings and 0 errors; `dataConfigCrafting.json` parsed and rarity 1/6 totals were calculated from source constants and configured multipliers; scoped `git diff --check` passed.
- Remaining issues: None expected; Unity runtime tests are unnecessary for this constants-only balance change.

## 2026-12-11 - Victory retry and VIP auto-retry
- Request: Make Retry start again at Wave 1, show a 10-second countdown and auto-retry for VIP, and preserve the previous game speed.
- Systems: Victory UI, run initialization, scene reload, VIP `maxSpeed`, game speed.
- Files changed: `Assets/Scripts/Controller/VictoryController.cs`, `Assets/Scripts/Controller/GameSpeedController.cs`, `Assets/Scripts/Manager/GameManager.cs`, `Assets/Scripts/Core/SceneLoader.cs`, `Assets/Scripts/Manager/WaveManager.cs`, `Assets/Scenes/Game.unity`, wave/VIP/scene-persistence design docs, feature registry, and this history.
- Decisions: Retry reloads the Game scene in `Single` mode because it is the last ordinary scene loaded; persistent services survive, and `GameManager.HandleGameLoaded` resets the run at the same tier. VIP `maxSpeed` gates a realtime 10-second countdown. The speed is captured before run completion resets global time scale, then restored by the new speed controller.
- Verification: `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with 5 existing warnings and 0 errors. Unity Play Mode was not run; `git diff --check` still reports trailing whitespace in the pre-existing retry-button serialization in `Game.unity`.
- Remaining issues: Verify the countdown appearance, scene reload, and speed restoration in Unity Play Mode.

## 2026-12-11 - Preserve game speed across retry
- Request: Retry and auto-retry must restore the player's last game speed instead of resetting to 1×.
- Systems: Victory result, game speed controller, run completion reset.
- Files changed: `Assets/Scripts/Controller/VictoryController.cs`, `Assets/Scripts/Controller/GameSpeedController.cs`, and wave/VIP design docs.
- Decisions: Track the last speed applied by `GameSpeedController` in static state, because `WaveManager.EndRun` correctly resets `Time.timeScale` to 1×. Retry passes that stored speed through `SetSpeed`, which clamps to 7.5× for VIP and 5.5× for non-VIP.
- Verification: C# build is required after the change; Unity Play Mode should verify defeat/win retry paths and VIP/non-VIP limits.

## 2026-12-12 - Clear player status effects on run retry
- Request: Player status effects such as Burn must not survive a die/retry and affect the fresh run.
- Systems: Persistent player status manager, run completion, run initialization.
- Files changed: `Assets/Scripts/Player/PlayerStatusEffectManager.cs`, `Assets/Scripts/Manager/WaveManager.cs`, status/wave design docs, and this history.
- Decisions: `ClearAllEffects` removes active Burn/Slow/Stun/Unregeneration sources, resets tick and visual state, restores joystick state, and removes an applied slow modifier. WaveManager calls it at run end and run initialization.
- Verification: C# build and Play Mode retry checks remain required.

## 2026-12-12 - Run-end damage immunity
- Request: Keep the player immune after a defeat/victory until Retry or Close, preventing repeated die/death effects while the popup is open.
- Systems: Player vitals, regeneration, wave run lifecycle.
- Files changed: `Assets/Scripts/Player/PlayerVitalsController.cs`, `Assets/Scripts/Player/Player.cs`, `Assets/Scripts/Manager/WaveManager.cs`, status/wave design docs.
- Decisions: `EndRun()` enables run-ended immunity and `InitializeRun()` disables it for the fresh run. Immune vitals ignore damage and skip regeneration while waiting.
- Verification: C# build and Play Mode popup/damage checks remain required.

## 2026-12-20 - Equipment upgrade cost rebalance
- Request: Make equipment upgrade costs reasonable relative to crafting costs.
- Systems: Duplicate-equipment upgrade pricing, atomic Gold/Meat spending, upgrade UI preview.
- Files changed: `Assets/Scripts/Upgrade/UpgradeManager.cs`, `Assets/Scripts/UI/Upgrade/UpgradePanelUI.cs`, `Assets/Scripts/Economy/EconomyManager.cs`, `Assets/Scripts/Core/Interfaces/IEconomyService.cs`, `Assets/Scripts/Utilities/GameConstants.cs`, focused EditMode tests, Equipment/Crafting/Economy design docs, and this history.
- Decisions: Each level costs 5% of the rarity-adjusted crafting Gold and Meat cost multiplied by the item's current level. Bulk upgrades sum sequential levels and stop at max level. Both currencies are validated and deducted atomically; the UI preview and affordability check use the same calculation.
- Verification: `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with 5 warnings and 0 errors; `git diff --check` passed. Unity EditMode/PlayMode tests were not run.
- Remaining issues: Verify upgrade previews, insufficient-balance handling, and bulk upgrades in Unity Play Mode.

## 2026-12-20 - Laboratory linear Skill upgrade pricing
- Request: Make Laboratory Skill upgrade costs and research duration grow linearly, with higher starting values for more gameplay-impactful Skills.
- Systems: Laboratory Skill recipe scaling, Skill research affordability, duration preview, and Skill recipe data.
- Files changed: `Assets/Scripts/Laboratory/LaboratoryData.cs`, `Assets/Scripts/Laboratory/LaboratoryManager.cs`, `Assets/Resources/Data/Laboratory/dataLaboratoryRecipes.json`, `Assets/Tests/EditMode/LaboratoryScalingTests.cs`, `Laboratory_Design.md`, `FEATURE_REGISTRY.md`, and this history.
- Decisions: Skill Gold, Meat, and duration equal their per-Skill base multiplied by target level. All current non-`None` SkillTypes have explicit bases, tiered from utility skills to high-impact attack/survival skills. Skill costs no longer use the shared income floor; Card progression and its 2.51-hour income floor are unchanged.
- Verification: JSON validation confirmed 42 profiles cover all current non-`None` SkillTypes; `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with 40 warnings and 0 errors; `git diff --check` passed. Unity EditMode/PlayMode tests were not run.
- Remaining issues: Verify visual balance and long-duration research pacing in Play Mode.

## 2026-12-20 - Laboratory Skill level cap expansion
- Request: Raise Skill Laboratory level caps to 250 without allowing max-level Skills to become overpowered.
- Systems: Skill level caps, per-level modifiers, Skill material scaling, and max-level regression coverage.
- Files changed: `Assets/Scripts/Laboratory/LaboratoryData.cs`, `Assets/Scripts/Laboratory/LaboratoryManager.cs`, `Assets/Resources/Data/Laboratory/dataLaboratoryRecipes.json`, `Assets/Tests/EditMode/LaboratoryScalingTests.cs`, `Laboratory_Design.md`, `FEATURE_REGISTRY.md`, and this history.
- Decisions: Set all current Skill caps to 250 and reduce per-level bonuses proportionally to preserve their prior total at maximum level. Skill material quantity uses linear growth from its unlock level to avoid exponential overflow; Card caps and scaling remain unchanged.
- Verification: JSON/formula checks confirmed all 42 Skill profiles use level 250 and their prior max bonuses are preserved; `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with 5 warnings and 0 errors; `git diff --check` passed. Unity EditMode/PlayMode tests were not run.
- Remaining issues: Verify late-game pacing and max-level balance in Play Mode.

