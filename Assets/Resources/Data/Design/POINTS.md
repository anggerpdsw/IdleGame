# POINTS — Project Continuity & Handoff

## Purpose

Use this file to restore project context after a conversation ends, an agent
reaches its token limit, or work is interrupted. It is a handoff aid, not a
replacement for the source code, current conversation, or system design docs.

The **Latest Handoff** section is a temporary snapshot. Refresh it at meaningful
milestones and before ending a work session. Facts in it can become stale; always
verify the current repository state before acting.

## Resume Procedure

1. Read this file, especially **Latest Handoff**. If the original conversation
   is available, read its latest user request and constraints too.
2. Verify the repository root, current branch and `HEAD`, then inspect
   `git status --short --branch` and the relevant diffs. A recorded snapshot is
   not proof that the worktree is unchanged.
3. Preserve existing user changes. Do not discard, overwrite, or claim ownership
   of modified or untracked files without first understanding their purpose.
4. If the active goal or next action is unclear or conflicts with the user's
   latest request, ask before making assumptions. Do not infer completion from
   an incomplete handoff.
5. Follow the project instructions in [`CLAUDE.md`](../../../../CLAUDE.md) and
   the system-documentation workflow in [`README.md`](./README.md). Check the
   owning design doc, implementation, and loaded JSON data relevant to the task.
6. Make the smallest appropriate change, validate it, and update this handoff
   with what changed, what was verified, and the next concrete step.

## Project Anchors

- **Project:** IdleDefenseSurvival, a 2D auto-shooter / idle-defense game built
  with Unity 6000.3.18f1.
- **Runtime behavior:** current compiled/runtime code is authoritative.
- **Balance and definitions:** current JSON data actually loaded by the game.
- **System intent:** design docs under `Assets/Resources/Data/Design/`, indexed
  by [`README.md`](./README.md).
- **Project-specific rules and routing:** [`CLAUDE.md`](../../../../CLAUDE.md).
- When these sources disagree, inspect the implementation and loaded data,
  establish intended behavior, then correct the source and documentation rather
  than silently relying on stale notes.

## Project Guardrails

- Find the existing domain owner and source of truth before changing behavior;
  reuse existing services and avoid duplicate rules or managers.
- Keep balance/configuration in the appropriate JSON, not hardcoded in gameplay
  code. Keep UI as presentation; domain services own validation and mutations.
- The current game accepts only save version 1 and has no migration path. Bump
  the version and reset development saves for incompatible schema changes; add a
  migration only if preserving released saves becomes a product requirement.
- Use stable IDs for logic and persistence. Do not use display names as keys;
  distinguish definition `ItemId` from instance `InstanceId`.
- Update the relevant design docs when behavior, formulas, data schemas, or
  architecture change. Update the design index when adding a design document.
- Validate the requested behavior, not just compilation. Prefer focused
  existing tests; use Unity Editor compilation when required by the change.
  Record exact validation and failures—never report an unrun check as passing.

## Latest Handoff

### Laboratory scene UI and save version reset

**Date:** 2026-12-20

**Request:** Keep Laboratory presentation in the authored scene, remove runtime
fallback UI, and reset save versioning to v1 without historical migrations.

**Changes:** The Laboratory controller now uses the scene-authored filter
buttons and EventSystem; prefab-generated data entries remain for dynamic
catalog/slot/material content. Progress percentage text is authored in the slot
prefab instead of created at runtime. The controller's scene references are
serialized on the scene component, and its static panel theme/layout is
serialized in the scene instead of found or applied at runtime. Save loading
accepts only version 1 and does not run versioned migration code. Laboratory
research duration text omits zero-valued units and shows total days, with focused
EditMode regression cases.

**Validation:** The final `dotnet build Assembly-CSharp.csproj --no-restore -m:1`
succeeded with 5 existing warnings and 0 errors. The new duration EditMode cases
and Unity scene/prefab import and Play Mode validation remain unverified while
an Editor process is open.

### Inventory expansion cost balance

**Status:** Implemented; Unity runtime verification remains pending.

**Changes:** Replaced the decreasing inventory expansion cost curve with a
progressive Gem cost. Every package remains 8 slots, while cost increases from
10, 15, 23, 34 Gems and so on. Gold and Meat remain unaffected.

**Files:** `InventoryItem.cs`, `InventoryExpansionCostTests.cs`,
`Inventory_Design.md`, `TASK_HISTORY.md`, and this handoff.

**Validation:** Pending C# build and Unity EditMode execution.

### Attribute and Skill Tree level-up points

**Status:** Implemented; Unity runtime verification remains pending.

**Changes:** Fixed Skill Tree level-up accounting so one Skill Point is
reconciled whenever player level increases, even when attribute points remain
unspent. Subscription now retries in `Start()` and after save load to avoid
singleton Awake-order gaps. Confirmation now rejects a zero-point allocation.
Added EditMode coverage for level, allocated-point, and non-negative balance
cases.

**Files:** `SkillTreeBonusManager.cs`, `SkillTreePointRegressionTests.cs`,
`Attribute_Design.md`, `TASK_HISTORY.md`, and this handoff.

**Validation:** Pending C# build and Unity EditMode execution.

### Laboratory material variety

**Status:** Implemented.

**Changes:** Added themed herb/mineral requirements to all 25 Skill Laboratory overrides.
The recipes now cover 24 distinct registered ItemIds instead of repeating ginger, coal,
ginseng, charcoal, mandrake_root, copper, and pig_iron only.

**Verification:** JSON audit found no override without materials and no unregistered
Laboratory ItemId. Added EditMode coverage for minimum material count and pool variety.

### Laboratory pig-iron correction

**Status:** Implemented.

**Changes:** Replaced the invalid `iron` Laboratory requirement with the registered
`pig_iron` mineral for the Attack Damage recipe.

### Copper mineral and monster drop

**Status:** Implemented; Unity Test Runner execution remains pending.

**Changes:** Added Copper to `dataMinerals.json` as a T1 Metal-family item.
Added/replaced Copper sources in `Skeleton Raider` and `Bone Archer` so the
existing drop-pool size is preserved.

**Validation:** JSON parsing and source-count checks passed via final scripts;
the focused EditMode regression test covers the item definition and two enemy sources.

### Laboratory hang/open freeze fix

**Status:** Implemented; Unity runtime freeze verification remains pending.

**Changes:** Added reentrancy guards around Laboratory `RefreshAll`, cached catalog
rebuild signatures, prevented duplicate event subscriptions, and disabled controller
instances that do not own the scene slot/catalog hierarchy.

**Validation:** The current C# build succeeded with 5 warnings and 0 errors, and
`git diff --check` passed. The exact runtime hang is not reproducible by static
inspection; Unity Play Mode confirmation is still needed.

### Laboratory completed-research claim hang

**Status:** Claim-path work reduction and focused regression coverage implemented; runtime freeze verification remains pending.

**Performance contributors removed:** A successful Skill claim rebuilt every Laboratory modifier,
causing repeated modifier-change/stat-refresh notifications. The claim UI also refreshed the full
Laboratory a second time after `OnLaboratoryUpdated` had already refreshed it.

**Changes:** Claims now update only the affected Skill modifier (or equipped Card runtime state).
Card claims still notify dependent UI/stat consumers without reinitializing every equipped Card. The
UI relies on the manager's success event for its single full refresh and refreshes slot state only
when a claim is stale or rejected. Added deterministic coverage for claim readiness boundaries.

**Validation:** `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with 5 existing
warnings and 0 errors; `git diff --check` passed. EditMode tests and runtime freeze reproduction
remain unverified in Unity.

### Laboratory skill category filters and icons

**Status:** Implemented; scene Play Mode appearance remains unverified.

**Changes:** Removed the `Semua` catalog filter and split Skill browsing into `Attack`, `Defense`,
and `Economy`, while keeping Card browsing separate. Every non-None `SkillType` maps to one category.
Created dedicated Attack sword, Defense shield, and Economy coin/growth icons, displayed on skill
catalog cards, selected-skill details, and active research slots.

**Validation:** `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with 5 existing
warnings and 0 errors; `git diff --check` passed for the changed files. Static checks confirmed all
42 non-None `SkillType` values map to a category and the new icon GUIDs are unique. Unity EditMode
execution, sprite import, and scene Play Mode checks remain pending.

### Laboratory skill scaling audit

**Status:** Implemented; Unity Test Runner execution remains pending.

**Changes:** Replaced the generic Laboratory skill bonus of `+1 flat per level` with a
data-driven policy:
- Default unoverridden skills use `+1%` relative per Laboratory level.
- Attack Range uses `+0.05` flat per level.
- Attack Damage and Health Point now use `+1%` relative per level.
- Base-zero skills use small explicit flat bonuses (0.25-0.50) instead of a generic `+1`.
- Count skills use small fractional counts (0.05 per level).
- Hit Rate uses `+0.5%` relative per level to avoid oversized hit-chance growth.

**Validation:** `dataLaboratoryRecipes.json` must parse successfully and the focused
Laboratory tests now check the default, Attack Damage, Health Point, and Attack Range recipes.
Final Unity test execution and Play Mode verification remain pending.

### Missing herb monster drops

**Status:** Implemented; Unity runtime test execution remains pending.

**Changes:** Added Tier 1 monster drops for `ginseng`, `nightshade`,
`wolfsbane`, `mandrake_root`, and `poison_ivy` using existing relevant enemies.
No monster stats, spawn weights, or spawn pools were changed.

**Source mapping:**
- Ginseng: Swamp Brute, Mushroom Beast
- Nightshade: Dark Sage, Venom Lizard
- Wolfsbane: Steel Wolf, Ice Wolf
- Mandrake Root: Burrower, Corrupted Drake
- Poison Ivy: Moss Slime, Venom Lizard

**Validation:** Enemy JSON parses successfully, each herb has two distinct
sources, and no duplicate drop entries exist. A focused EditMode regression test
was added. `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with
0 warnings and 0 errors.

### Laboratory balance correction

**Status:** Implemented; Unity runtime test execution remains pending.

**Changes:** Added a specific `AttackRange` Laboratory recipe with
`flatBonusPerLevel = 0.05`, so 20 Laboratory levels add 1.0 range instead of
20 range units. Existing saves keep their Laboratory level and receive the new
override from JSON. Skill previews now distinguish flat and percent bonuses.
Card catalog/detail previews now show the effective Card effect level and
`CardData.CalculateValue(effectiveLevel)` instead of presenting Laboratory
research as normal duplicate-based Card levels.

**Files:** `dataLaboratoryRecipes.json`,
`LaboratoryUIController.cs`, `Laboratory_Design.md`, and
`LaboratoryScalingTests.cs`.

**Validation:** `dotnet build Assembly-CSharp.csproj --no-restore -m:1`
succeeded with 5 existing warnings and 0 errors; `git diff --check` passed.

**Snapshot recorded:** 2026-12-12
**Repository:** `F:\UNITY\IdleGame`  

### Laboratory skill and card research

**Status:** Implemented in source; save/runtime/UI verification remains pending.

**Changes:** Added a Laboratory domain owner, save DTO and save migration v9,
data-driven recipe JSON, five-slot Gem unlock flow, UTC offline research timers,
atomic cost validation/deduction, permanent Skill modifiers, effective Card
Laboratory levels, and a runtime-generated UGUI/TMP Laboratory scene panel.

**Files:** `Assets/Scripts/Laboratory/LaboratoryManager.cs`,
`LaboratoryData.cs`, `LaboratoryUI.cs`,
`Assets/Resources/Data/Laboratory/dataLaboratoryRecipes.json`,
`Assets/Resources/Data/Design/Laboratory_Design.md`, focused EditMode scaling tests,
and save/Card runtime integration files.

**Verification:** C# build and Unity Test Runner execution must be confirmed from
the final build/process result. JSON and source changes are in place. Play Mode
still needs slot unlocking, countdown/offline completion, inventory/currency
deduction, save/reload, and runtime Card/Skill effect checks.

### Enemy health rebalance and inventory scrolling

**Goals:** Reduce enemy health by the requested factor of 1.973 for Tier 1
balance, and restore vertical scrolling in a full inventory.

**Status:** Enemy base health adjustment is implemented. Inventory scrolling
and capacity-driven slot growth are implemented; Unity EditMode/runtime
verification remains pending.

**Changes:** All 90 `health` values in `dataEnemy.json` were divided by 1.973
and rounded to two decimals; wave/tier scaling remains unchanged.
`InventorySlotUI` routes ordinary vertical swipes to its parent `ScrollRect`,
while horizontal swipes continue item dragging and a held vertical gesture can
start item dragging. `InventoryUI` grows slot views on initialization, refresh,
and capacity-change events. `Inventory_Design.md` and `Enemy_Design.md` record
the behavior and balance update.

**Validation:** JSON parsing and the requested health adjustment were checked;
`git diff --check` passed. The Unity-generated C# project build completed with
40 warnings and 0 errors. A focused Unity batch EditMode run exited with code 1
before producing its test-results XML; another Editor process is open on this
project. Do not treat the three regression tests as executed until they pass
through the Editor Test Runner.

**Remaining:** Run `InventoryScrollGestureRegressionTests` in the open Unity
Editor when practical and visually confirm scrolling/dragging in the Inventory
scene. Preserve unrelated existing worktree changes in `InventorySampleSeeder.cs`,
`Assets/_Recovery/`, and `.codebase-memory/`.

### Previous handoff: Crafting Meat cost rebalance

**Goal:** Reduce crafting Meat costs in proportion to actual Meat income, with
no changes to gold, gems, materials, Meat drops, pet feeding, or upgrade costs.

**Status:** Implemented at the shared `GameConstants` base-cost owner. Equipment,
potion, and pet egg costs are now 500/50/300 at rarity 1 and
2,250/225/1,350 at rarity 6 (4.5x rarity multiplier). The guaranteed daily
reward is 500 Meat; drops and idle income are supplementary and variable.

**Files updated:** `GameConstants.cs`, `Crafting_Design.md`, `Economy_Design.md`,
this handoff, and `.github/project-knowledge/TASK_HISTORY.md`.

**Validation:** `dotnet build Assembly-CSharp.csproj --no-restore -m:1`
succeeded with 5 existing warnings and 0 errors. `dataConfigCrafting.json`
parsed successfully; rarity 1/6 outputs were calculated from the source
constants and configured 1.0x/4.5x multipliers. Scoped `git diff --check`
passed. No Unity runtime test was needed for this constants-only balance change.

### Previous handoff: Ravager stationary charge

**Goal:** Make Ravager stop instead of chasing, then charge straight toward the player's position captured at wind-up start.

**Status:** Ravager behavior and regression coverage now match the requested stationary wind-up / straight charge behavior. C# build and format checks passed; Unity runtime verification is unavailable.

**Behavior:** The Ravager no longer applies normal seek movement while waiting or cooling down. It starts its wind-up when the charge cooldown is ready even if the player is outside attack range, locks the direction at wind-up start, charges on that line for the configured duration, then stops for cooldown. Regular attacks remain range-gated and are suppressed during wind-up and charge.

**Files updated:** `EnemyAi.cs`, `ProjectileAndRavagerLifecycleTests.cs`, `Enemy_Design.md`, `FEATURE_REGISTRY.md`, `TASK_HISTORY.md`, and this handoff.

**Validation:** `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with 5 warnings and 0 errors; `dataEnemy.json` charge values parsed; `git diff --check` passed. The EditMode test asserts no chase outside `AttackRange`, locked wind-up direction, and stationary cooldown, but Unity test execution remains unverified because batch mode cannot acquire a licensing token.

**Follow-up (2026-11-29):** Ravager charge snapshots the target point and limits each physics step to the remaining straight-line distance, stopping at that point or the configured duration cap. Knockback cannot push it during an active dash. Enemy projectile hit resolution checks the Player component through the target hierarchy; malformed targets are logged and pooled instead of leaving a zero-direction projectile active.

**Follow-up validation:** `dotnet build Assembly-CSharp.csproj --no-restore -m:1` succeeded with 5 warnings and 0 errors; `git diff --check` passed. The focused Unity EditMode command exited with code 1 before producing test results because the licensing client reported an unavailable access token. Retry Unity EditMode/PlayMode validation when licensing is available. Preserve unrelated pre-existing modifications in the worktree.

## Checkpoint Template

Replace or update **Latest Handoff** at the next meaningful checkpoint. Keep it
factual and concise:

```text
Recorded at:
User goal / acceptance criteria:
Status: not started / in progress / blocked / complete
Changes made (files and purpose):
Decisions and constraints:
Validation run (exact command or Unity check + result):
Remaining work (next actionable step):
Blockers / questions:
Git branch, HEAD, and status checked at:
```

At interruption or context handoff, record the smallest concrete next action,
important findings that are not obvious from the code, and any unverified
assumptions. Do not copy a large conversation transcript here; link to durable
project documentation or identify the exact files and symbols to inspect.
