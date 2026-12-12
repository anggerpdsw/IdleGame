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

