---
name: skill-ecosystem-management
description: Audit and maintain skill triggers, workflows, overlap, references, and routing while reusing existing project capabilities.
---

# Skill Ecosystem Management

## Purpose

Ensure skills are task-triggered, operationally useful, compatible with project rules, and integrated into existing routes without duplicating generic workflows.

## When To Use

Use when creating or revising repository skills, checking skill coverage/overlap, fixing stale references, or resolving conflicting procedures.

## Scope And Preconditions

Inspect `.github/skills/` in the requested scope, their `SKILL.md` frontmatter and bodies, `AGENT_ROUTING.md`, `.github/copilot-instructions.md`, related agents, and task history. Do not assume a skill exists from a catalog description alone.

## Workflow

1. Inventory relevant skills by exact invocation name, trigger, purpose, required inputs, steps, outputs, failure handling, related skills, and references.
2. Trace routes from user intent through instruction/routing and agent to skill.
3. Find overlap, contradictions, unused/ambiguous triggers, duplicated shared procedures, missing domain-specific checks, and broken paths.
4. Choose `REUSE`, `EXTEND`, `CREATE`, or `ROUTE`. Prefer a specialized checklist that composes shared skills over copying generic debugging, testing, migration, or documentation procedures.
5. Ensure each skill is independently actionable: purpose, when-to-use, scope/preconditions, workflow, decision rules, validation, output, related capabilities, and failure handling.
6. Make approval and safety boundaries explicit. A read-only audit skill must not quietly implement; a validation skill must not invent a successful fallback.
7. Update the existing routing file and only impacted skills/agents/instructions. Do not create a redundant skill inventory.
8. Verify exact names, paths, cross-references, relevant links, scope diff, and any requested tests.

## Decision Rules

- A skill should represent a repeatable workflow or domain-specific verification, not just restate an agent description.
- Link existing shared skills for generic steps; add only checks unique to the domain.
- Do not delete, rename, or consolidate skills without explicit approval.
- Keep repository skills consistent with global instructions; local skill text cannot override higher-priority rules.

## Validation Checklist

- Skill trigger and output are specific.
- Workflow adds task value beyond copied generic steps.
- All references resolve and routing reaches the skill.
- No conflicting ownership, approval, or validation rules.
- Existing user-authored skills and unrelated content are preserved.

## Expected Output

Report the skills audited, reuse/extension/new-skill decisions, routes updated, overlap resolved, validation performed, and any unverified capability.

## Related

Primary agent: `project-architecture-guardian`; coordinator: `project-orchestrator`. Related skills: `agent-ecosystem-management`, `agent-handoff-coordination`, `project-flow-consistency-audit`.

## Failure Handling

If existing skill content conflicts or routing authority is ambiguous, preserve it and surface the conflict for decision rather than silently deleting or weakening an instruction.
