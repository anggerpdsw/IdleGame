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

