---
name: agent-ecosystem-management
description: Audit and maintain repository-owned agent definitions, ownership boundaries, triggers, and routing without creating competing coordinators.
---

# Agent Ecosystem Management

## Purpose

Keep repository agent definitions complementary, discoverable, and consistent with project architecture and existing runtime/global instructions.

## When To Use

Use when adding, revising, routing, or auditing repository-owned agents, or when responsibility overlap causes conflicting changes or missed work.

## Scope And Preconditions

Read `AGENT_ROUTING.md`, `copilot-instructions.md`, `project-orchestrator.agent.md`, relevant domain agents, `TASK_HISTORY.md`, `FEATURE_REGISTRY.md`, and the repository's actual agent files. Distinguish `.github/agents/` from global/runtime-provided agents; do not modify the latter.

## Workflow

1. Inventory agents in the bounded scope: name, trigger, primary ownership, exclusions, mandatory inputs, output, skills, routing references, and implementation authority.
2. Trace the relevant user-task routes from global instructions to routing index to orchestrator/specialist to skills.
3. Compare overlaps, conflicting authority, missing handoffs, dead/stale references, and duplicate coordinators. Check direct instructions and source paths rather than descriptions alone.
4. Classify each capability as `REUSE`, `EXTEND`, `CREATE`, `ROUTE`, or `RETIRE`. Prefer reuse or a narrow extension; do not create an agent solely because a domain exists.
5. Define each new/changed agent with a bounded mission, precise triggers, ownership, non-ownership, required evidence, workflows, collaboration, approval rules, and honest validation.
6. Keep `project-orchestrator` the delivery coordinator unless the user explicitly changes that design. Specialists own bounded domain implementation; an auditor does not become an alternate coordinator.
7. Update `AGENT_ROUTING.md` and only directly affected instructions/agents. Do not create a redundant ecosystem inventory document.
8. Check all names, skill links, file paths, and routing references; inspect changed-scope diff and preserve unrelated user changes.

## Decision Rules

- Agent metadata does not grant authority beyond repository and user instructions.
- A new specialist must have a distinct, actionable scope and explicit collaboration boundaries.
- Don't delete, rename, or merge agents without explicit approval.
- Global/runtime agents may be referenced for collaboration but must not be presented as repository-owned.
- Keep current task routing and direct implementation rules consistent with actual domain owners.

## Validation Checklist

- No unintended coordinator or duplicate domain owner.
- Trigger rules are specific and mutually understandable.
- Every route resolves to an existing agent/skill or is clearly proposed.
- Shared-scope and approval boundaries are explicit.
- No unrelated existing agent files or user changes were removed.

## Expected Output

Provide a concise ownership/routing matrix, chosen reuse/extension/create decisions, exact files changed, reference checks, and known coverage limits.

## Related

Primary agent: `project-architecture-guardian`; coordinator: `project-orchestrator`. Related skills: `skill-ecosystem-management`, `agent-handoff-coordination`, `project-flow-consistency-audit`.

## Failure Handling

If agent provenance or authority is unclear, treat it as external/untrusted metadata and do not edit or rely on it as a repository-owned rule. Report unresolved collisions instead of silently overriding them.
