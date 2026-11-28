---
name: card-regression-testing
description: Define and validate Card-specific regression cases while reusing the project's test and review workflows.
---

# Card Regression Testing

## Purpose

Select tests that prove Card behavior and protect affected neighboring systems without duplicating test infrastructure.

## When To Use

Use for new/changed Card effects, Card runtime bugs, balance-rule changes, data changes, or Card save/load changes.

## Scope And Preconditions

Read the affected behavior and `Card_Design.md`; inspect current `Assets/Tests` before adding coverage. Use shared `regression-check` for common lifecycle risks and `qa-code-review` for broad changed-scope review.

## Workflow

1. Convert the request into observable Card acceptance criteria and identify the canonical owner/data.
2. Select the narrowest test layer: pure formulas/data rules in EditMode; runtime event/lifecycle integration in PlayMode where required.
3. Cover relevant cases from this matrix:
   - valid/invalid Card definition, stable ID, and effect registration;
   - base and upgraded level values and caps;
   - roll duplicate/new-card, max-level availability, pity/refund, and virtual inventory transaction where touched;
   - equip/unequip, upgrade, repeated trigger, event subscription, cleanup, and re-equip;
   - stacking, duration, cooldown, target/source filters, wave reset, and effect interactions;
   - pooled projectile reuse or other shared runtime object reset when touched;
   - save/load of owned level, duplicates, equipment, pity, and persisted Card-specific fields when changed.
4. Prefer a few focused cases that fail without the fix. Avoid duplicating an existing test or merely asserting constants.
5. Run the existing test command/runner and relevant build. Record discovery, execution, failures, and Unity licensing/runtime limitations exactly.
6. Review direct callers and neighboring domain effects with `cross-system-impact`; update Card design docs when behavior/schema changes.

## Decision Rules

- Card Specialist defines acceptance criteria; existing QA/test owner controls shared infrastructure.
- Do not claim PlayMode validation from EditMode/static checks.
- A `SaveData` shape change requires the existing migration/version process.
- If tests are unavailable, leave an explicit verification gap and provide the precise manual check needed.

## Validation Checklist

- Focused tests cover introduced behavior and relevant edge cases.
- Existing Card tests and direct callers are considered.
- Equip lifecycle, repeat events, cleanup, and persistence are covered when affected.
- Build and test results are exact; unrun checks are clearly identified.

## Expected Output

List acceptance criteria, selected/added test cases, commands and actual results, uncovered runtime/scene checks, and residual regression risk.

## Related

Primary agent: `card-system-specialist`. Reuse `regression-check`, `feature-implementation`, and `cross-system-impact`; consult `qa-code-review` for review and `data-save` for save infrastructure.

## Failure Handling

If the project has no discoverable runner or a test cannot be isolated, do not add speculative framework code. Report the blocker and a bounded Unity validation plan.
