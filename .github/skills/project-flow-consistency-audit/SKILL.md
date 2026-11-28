---
name: project-flow-consistency-audit
description: Run evidence-based, read-only audits of architectural consistency and present decision options before any consolidation.
---

# Project Flow Consistency Audit

## Purpose

Compare related implementation flows to find meaningful duplication, architectural drift, pipeline bypasses, unclear state ownership, and unjustified differences. When explicitly in scope, include the agent/skill ecosystem and its routing. Preserve intentional specialization and user choice.

## Modes

- **Audit-only (default):** inspect, compare, and report. Do not edit implementation, data, scenes, prefabs, APIs, or save formats.
- **Approved consolidation:** plan and implement only decision groups the user explicitly approves. Ask separately before starting large or risky consolidation plans.

## Required Context

1. Read `CLAUDE.md`, `.github/copilot-instructions.md`, and relevant files in `.github/project-knowledge/`. For an agent/skill ecosystem audit, inspect the existing `.github/agents/` and `.github/skills/` definitions and `AGENT_ROUTING.md`.
2. Read `Assets/Resources/Data/Design/README.md` and the design documents for the selected scope.
3. Check `TASK_HISTORY.md`, `FEATURE_REGISTRY.md`, `TECHNICAL_DECISIONS.md`, and `KNOWN_ISSUES.md` for prior work and constraints.
4. Inspect the actual source, loaded data, and integration paths. Documentation or graph output alone is not proof of runtime behavior.

## Audit Workflow

1. **Bound scope.** Classify the request as project-wide, system group, single system, feature, or suspected inconsistency. Follow a continuous flow directly; delegate only when separate work needs substantial independent context. Avoid duplicated reviews or splitting a bounded trace by labels.
2. **Establish current standards.** Identify documented and de-facto owners for services, registries, data loading, events, UI, lifecycle, errors, persistence, and naming. Mark competing or absent standards as `STANDARD NOT ESTABLISHED`; do not choose one silently.
3. **Map flows.** For each selected system record entry point, owner, supporting services, data, runtime/handler, events, UI, persistence, and dependencies. For an agent/skill ecosystem scope, also map each artifact's trigger, authority, exclusions, related skills/agents, and route from project instructions to owner.
4. **Compare equivalents.** Distinguish genuine duplicate responsibilities from legitimate gameplay, performance, lifecycle, or platform differences.
5. **Use structural tools carefully.** Use codebase-memory graph searches/traces to discover symbols and callers; check index coverage for evidence paths. For partial, skipped, stale, or unknown coverage, inspect exact source ranges directly. Graph results are navigational evidence, not proof.
6. **Verify each finding.** Read source for both sides of every comparison. Cite exact files and symbols, describe observed behavior, and explain why it matters. Verify relevant JSON, save, UI, or scene wiring when available; label unavailable runtime evidence unverified.
7. **Classify.** Use categories: duplicate responsibility, flow, architecture, data, lifecycle, integration, state ownership, error handling, convention, legacy/migration, or missing standard. Assign confidence High/Medium/Low and severity Critical/High/Medium/Low without inflation.
8. **Separate findings from exceptions.** Report legitimate differences and uncertain leads separately; do not turn stylistic difference into a consolidation request.
9. **Group decisions.** Combine findings that share one architectural decision; identify dependencies between groups and present options A (recommended), B (alternative), C (keep), D (hybrid), and E (custom). Explain benefit, migration cost, and risk.
10. **Stop for approval.** In audit-only mode, present the report and use `ask_user` to capture choices when appropriate. Do not begin consolidation until explicit approval of the relevant group(s).

## Evidence and Report Format

For each finding include:

- ID, category, severity, confidence, systems
- Exact paths and symbols/methods
- Current flows compared
- Why the difference is problematic or acceptable
- Potential impact/risk
- Consolidation options and estimated scope
- Breaking-change likelihood
- Runtime/scene/build verification limitations

For an agent/skill ecosystem scope, additionally report the existing owner/routing map, `REUSE`/`EXTEND`/`CREATE` decisions, overlap, missing handoffs, and references checked. Do not create a second orchestrator or redundant inventory.

Organize broad reports as:

1. Executive summary with counts and method/scope
2. Current flow map (Mermaid when it clarifies actual differences)
3. Inconsistency table
4. Detailed findings
5. Legitimate exceptions and unverified leads
6. Proposed canonical standards, distinguishing current standards from proposals
7. Decision groups, dependencies, and user choices

Every count applies only to the audited scope; never imply an exhaustive full-repository result if paths or integrations were not inspected.

## Approved Consolidation Workflow

1. Confirm the user's selected groups and exclusions.
2. Present a migration plan for large/risky work: canonical pattern, files, order, tests, save/data compatibility, rollback.
3. Implement approved scope only; preserve public behavior, stable IDs, save compatibility, and legitimate exceptions.
4. Verify focused tests/builds/references and integration points. Do not claim unavailable Unity runtime or scene validation.
5. Update only affected design docs and project knowledge; record the approved standard and remaining legacy flows.

## Reuse and Anti-Duplication

Reuse existing services, registries, handler pipelines, and documented decisions. Do not create a new framework just to make systems look uniform. Avoid full-project scans after small tasks; audit only changed systems unless a full audit is explicitly requested.

## Knowledge Updates

During audit-only mode, add or revise only the reusable audit skill/routing requested. Do not record speculative inconsistencies as verified issues. After approved consolidation, update the relevant system map, feature registry, technical decisions, known issues, task history, and design docs.
