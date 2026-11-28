---
name: agent-handoff-coordination
description: Coordinate bounded multi-owner implementation work with explicit ownership, dependencies, evidence, and integration validation.
---

# Agent Handoff Coordination

## Purpose

Make cross-specialist work cohesive without duplicated investigation, competing edits, or unverified integration assumptions.

## When To Use

Use when a task truly spans multiple domain owners or when an audit finding requires a bounded implementation handoff. Do not use for a simple task owned by one specialist.

## Scope And Preconditions

The `project-orchestrator` or user owns task routing and reconciliation. Read `AGENT_ROUTING.md`, relevant owner agents, current branch/worktree status, and task history. Ensure every participant receives the same bounded objective and current source evidence.

## Workflow

1. Decompose only at real ownership boundaries. Do not split one continuous trace, duplicate the same audit, or delegate for appearance of parallelism.
2. For each handoff, specify:
   - Objective and expected artifact/result.
   - In-scope and explicitly excluded files/behavior.
   - Owner, collaborating specialist, and decision authority.
   - Exact source paths/symbols, JSON/design docs, relevant callers.
   - Graph generation/query/page and coverage status when graph evidence is used.
   - Direct verification already performed and unresolved questions.
   - Dependencies, shared-file conflicts, approval gates, tests, and integration criteria.
3. Order work by true prerequisites; parallelize only independent work. Give each shared file one writer at a time.
4. Require the receiving specialist to confirm source evidence and report actual edits/commands/results, not only recommendations.
5. Integrate results at boundaries: API/JSON/save compatibility, event duplication, lifecycle, UI/domain separation, docs, and tests.
6. Reconcile conflicting assumptions through source evidence and the orchestrator/user. Do not resolve policy trade-offs silently.
7. Verify the combined changed scope; check the worktree and preserve unrelated modifications.
8. Report handoffs completed, integration checks, unverified runtime paths, and any blocked dependency.

## Decision Rules

- The domain owner controls implementation inside its system.
- Audit findings do not authorize changes; obtain approval when the parent workflow requires it.
- If an agent is idle or a handoff context is incomplete, send a same-task follow-up with the missing evidence; do not create redundant workers.
- Do not declare a subsystem complete because its local tests pass; verify cross-domain integration.

## Validation Checklist

- Ownership and file responsibility are explicit.
- Dependencies and parallel work are valid.
- No duplicate agents changed the same responsibility.
- Received work has testable output and direct evidence.
- Integration, documentation, and remaining gaps are checked.

## Expected Output

Provide a handoff matrix with owner, scope, dependency, result, tests, and unresolved gaps, followed by the integrated outcome.

## Related

Coordinator: `project-orchestrator`; architecture review: `project-architecture-guardian`. Related skills: `cross-system-impact`, `project-flow-consistency-audit`, `regression-check`, `documentation-sync`.

## Failure Handling

If scope, ownership, or a shared contract is unclear, stop that branch and request an explicit decision rather than letting multiple agents make incompatible assumptions.
