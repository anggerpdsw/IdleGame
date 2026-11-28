---
name: card-implementation
description: Implement or repair Card definitions, effects, lifecycle, and integration through the existing Card architecture.
---

# Card Implementation

## Purpose

Provide the Card-specific implementation path while reusing the shared `feature-implementation` workflow.

## When To Use

Use for a new Card, a Card-specific behavior, a lifecycle change, or a Card bug fix. Use `card-effect-audit` first when the cause or existing owner is unclear.

## Scope And Preconditions

Read `Card_Design.md`, the relevant `dataCard.json` entry/schema, and the current implementation. Confirm the Card ID, owning service, exact desired behavior, and whether save shape or another domain contract changes.

## Workflow

1. Trace the relevant data and runtime path with `card-runtime-tracing`; search for existing behavior before adding code.
2. Classify as stat/query data, custom behavior, progression/roll, equipment/upgrade, UI, persistence, or cross-domain integration.
3. Keep definitions and tuning in `dataCard.json`. Preserve stable IDs; use existing `CardDatabase`, `CardInventory`, `CardManager`, services, registry, and behavior interfaces.
4. For custom behavior, register through `CardBehaviorRegistry`, subscribe only to necessary events, put the effect in its domain owner, and implement equip/unequip/upgrade/dispose behavior.
5. Keep `CardModifierService` a query/refresh façade. Do not add a competing manager, handler registry, save path, or UI-owned gameplay rule.
6. Handoff shared combat, progression, data, persistence, or UI implementation to the appropriate existing owner using the scope contract in `AGENT_ROUTING.md`.
7. Add focused Card-specific tests through `card-regression-testing`; use `feature-implementation`, `data-json-validation`, `save-migration`, and `documentation-sync` for shared procedures.
8. Update `Card_Design.md` and directly affected domain docs when behavior/schema/formulas change. Verify exact references, data, tests, and build.

## Decision Rules

- Preserve Card inventory/save schema unless explicitly required; any save-shape change follows `data-save` and `save-migration`.
- A new Card ID must be stable and unique; display names are not logic keys.
- Do not invent fallback behavior to conceal unregistered effects or invalid data.
- If another domain contract must change, keep its specialist the implementation owner and verify integration afterward.
- If a balance choice materially changes expected power and the request is underspecified, present evidence-backed options.

## Validation Checklist

- Data parses and passes schema/content checks.
- Effect has the correct registration and one intended runtime path.
- Equip/unequip, upgrade, repeated trigger, reset, and cleanup behavior work.
- Domain integration and UI presentation are separated.
- Persistence/load compatibility is tested if applicable.
- Focused tests/build and documentation references are reported accurately.

## Expected Output

Summarize Card behavior and source of truth, existing path reused, files changed, domain handoffs, tests/build/runtime results, documentation, and remaining risks.

## Related

Primary agent: `card-system-specialist`. Shared skills: `feature-implementation`, `project-discovery`, `cross-system-impact`, `data-json-validation`, `save-migration`, `regression-check`, `documentation-sync`. Collaborate with `gameplay-combat`, `progression-balance`, `data-save`, `ui-scene`, or `qa-code-review` only when their domain is affected.

## Failure Handling

If the intended owner, loaded data, or effect contract cannot be verified, pause implementation and report the exact missing evidence. Do not make a parallel path or silently alter unrelated Card behavior.
