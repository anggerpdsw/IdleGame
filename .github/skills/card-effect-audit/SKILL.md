---
name: card-effect-audit
description: Audit a Card effect from authored definition through registration, triggers, gameplay effects, cleanup, and presentation.
---

# Card Effect Audit

## Purpose

Find Card behavior mismatches and lifecycle defects using a traceable source-to-runtime audit rather than inferred descriptions.

## When To Use

Use when a Card effect is missing, duplicated, mis-triggered, incorrectly scaled, stacking unexpectedly, or interacting incorrectly with another system.

## Scope And Preconditions

Audit the affected Card IDs/effects and their direct consumers. Read `Card_Design.md`, the corresponding `dataCard.json` entries, and current runtime code first. Use `card-runtime-tracing` for a full lifecycle trace; use shared `bug-investigation` for symptom-to-root-cause work.

## Workflow

1. Record each Card's stable ID, `EffectType`/`SkillType`, `Mode`, base/level values, and `Parameters` from the loaded data source.
2. Locate the enum and `CardBehaviorRegistry` mapping. Verify whether the effect is stat-only or has a custom `ICardBehavior`.
3. Trace `CardRuntimeManager.EquipCard`, event subscriptions, each trigger producer, the behavior callback, and the final domain consumer.
4. Check condition boundaries, target selection, damage source/ownership, units, timing, duration, cooldown, stacking/caps, and wave-reset rules against the actual code.
5. Trace equip, unequip, upgrade, disable, scene lifetime, and `Dispose`/event cleanup. Check that behavior state has one owner and updates once.
6. Trace UI/HUD consumers separately. Verify UI displays domain state and does not apply the gameplay rule.
7. Compare multiple interacting Cards and shared effects for duplicate events, recursion, stale state, and order dependence. Read source for each side before calling behavior duplicated or conflicting.
8. Run focused tests or a controlled Unity validation when available. Clearly label any behavior inferred only from static code.

## Decision Rules

- Treat runtime code and loaded JSON as authoritative over stale docs.
- `CardModifierService` is a query/refresh façade, not the behavior owner.
- Do not infer registration from a valid enum value; verify the registry and the runtime equip gate.
- Distinguish a missing trigger from an effect with no event subscription by design.
- Do not propose numeric changes until units, formula, level scaling, and consumer are known.

## Validation Checklist

- Card data and runtime effect agree.
- Registration and event trigger are verified.
- Conditions, targets, units, stacking, duration, cooldown, reset, and cleanup are checked.
- Cross-domain effect and other-Card interactions are traced.
- UI/persistence assumptions are checked where relevant.
- Evidence and unverified runtime behavior are separated.

## Expected Output

Provide a compact finding table with ID, severity, confidence, evidence paths/symbols, observed behavior, impact, root cause, and proposed fix. Separate verified defects from uncertain leads and list tests/runtime checks performed.

## Related

Primary agent: `card-system-specialist`. Related skills: `card-runtime-tracing`, `card-data-validation`, `card-regression-testing`, `bug-investigation`, `cross-system-impact`, `project-flow-consistency-audit`.

## Failure Handling

If data is not loaded, symbols are missing, or runtime evidence is unavailable, state the gap and stop short of a definitive gameplay claim. Do not repair unrelated issues during an audit.
