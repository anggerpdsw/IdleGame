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
- Preserve save compatibility. If the `SaveData` shape changes, follow the
  save-version and migration process documented in `CLAUDE.md` and
  `SaveManager_Design.md`.
- Use stable IDs for logic and persistence. Do not use display names as keys;
  distinguish definition `ItemId` from instance `InstanceId`.
- Update the relevant design docs when behavior, formulas, data schemas, or
  architecture change. Update the design index when adding a design document.
- Validate the requested behavior, not just compilation. Prefer focused
  existing tests; use Unity Editor compilation when required by the change.
  Record exact validation and failures—never report an unrun check as passing.

## Latest Handoff

**Snapshot recorded:** 2026-11-28  
**Repository:** `F:\UNITY\IdleGame`  
**Branch / HEAD at inspection:** `main` / `e3e591c`

### Card and architecture agent ecosystem

- **Goal:** add exactly two repository agents for Card ownership and project
  architecture/consistency, with focused skills and routing boundaries.
- **Status:** complete. Added `card-system-specialist` and
  `project-architecture-guardian`, six Card skills, and four distinct
  architecture/ecosystem skills. Integrated them into `AGENT_ROUTING.md`,
  Copilot instructions, the project orchestrator, and relevant specialist
  instructions. Extended the existing `project-flow-consistency-audit` rather
  than adding a duplicate audit framework.
- **Decisions:** `project-orchestrator` remains the sole delivery coordinator.
  Card owns Card-specific behavior/tuning; combat, progression, data/save, and
  UI specialists retain their domains. The architecture guardian audits and
  maintains ecosystem routing, but does not implement unapproved consolidation.
- **Validation:** verified 10 agent files (8 existing + 2 new), 22 skill files
  (12 existing + 10 new), unique frontmatter names, required references, and
  routing entries. `git diff --check` passed with only line-ending warnings.
  Card source coverage metadata matched the indexed generation; direct source
  reads were used to confirm runtime ownership. No gameplay code changed, so no
  Unity tests were run.
- **Remaining work:** none for this documentation/agent task.

### Worktree preservation

Branch and `HEAD` were checked after the task. The worktree contains numerous
pre-existing modified and untracked source, data, scene, art, and documentation
files; they were preserved and not audited as part of this task. Re-run
`git status --short --branch` before resuming and inspect exact diffs before
editing any of them. The current agent/skill changes are in `.github/`, with
this handoff in `Assets/Resources/Data/Design/POINTS.md`.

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
