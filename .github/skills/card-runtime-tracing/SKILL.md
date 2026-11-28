---
name: card-runtime-tracing
description: Trace a Card through loading, ownership, equip, registration, trigger, effect, presentation, cleanup, and persistence.
---

# Card Runtime Tracing

## Purpose

Produce an evidence-based end-to-end Card flow and identify the exact missing or incorrect hop.

## When To Use

Use when an effect does not activate, survives unequip unexpectedly, resets incorrectly, fails after loading, or its code owner is unclear.

## Scope And Preconditions

Start with a Card ID or effect. Read `Card_Design.md` and the matching data row; use codebase-memory to discover symbols/callers, check coverage for relied-on source, and verify code directly.

## Workflow

Trace only applicable stages, in order:

1. **Data/load:** `dataCard.json` → resource cache → `CardDatabase` validation and lookup.
2. **Acquisition/progression:** `CardManager` transaction → pure `CardRollService` result/virtual inventory → real `CardInventory`; include upgrade path if relevant.
3. **Equipment/runtime:** trace `CardEquipmentService` equip/load flow, `CardModifierService.Refresh`, and `CardRuntimeManager.Initialize/EquipCard` in source to confirm the actual order.
4. **Registration:** resolve `EffectType` and `CardBehaviorRegistry`; distinguish `DefaultCardBehavior` from a custom `ICardBehavior`.
5. **Trigger/execution:** map `SubscribedEvents`, dispatch source, behavior callback/Update, target/source conditions, and final domain consumer.
6. **Stat/presentation:** trace modifier/query usage and `ICardHUDProvider`/Card UI only if relevant. Keep presentation separate from effect execution.
7. **Cleanup/persistence:** trace unequip, `OnUnequip`, `Dispose`, event unsubscribe, state reset, pool reset, `SaveData.cardInventory`, SaveManager load/save, and wave/battle reset.
8. Verify each edge in source; mark graph evidence as navigational, not runtime proof. Identify absent links only within the traced scope.

## Decision Rules

- Use `CardModifierService` as a query/refresh façade, not as the behavior owner.
- `CardRollService` generates results; `CardManager` owns transaction/pity/inventory mutation.
- Do not infer persistence for temporary behavior state; verify `SaveData` and `SaveManager`.
- Do not confuse HUD state with gameplay state or equipped inventory with active runtime behavior.
- Separate static call paths from verified runtime execution.

## Validation Checklist

- Relevant stages have concrete symbol/file evidence.
- Entry, owner, consumer, event, and state lifecycle are identified.
- Save/UI/pooling edges are checked when applicable.
- Missing links and confidence are explicit.
- No speculative “fix” precedes a verified root cause.

## Expected Output

Provide a compact flow such as `data → loader → owner → registry → trigger → consumer → presentation/save`, with exact symbols, branch conditions, failure point, and validation gap.

## Related

Primary agent: `card-system-specialist`. Use `card-effect-audit` for effect correctness, `project-discovery` for initial discovery, and `cross-system-impact` for changed dependencies.

## Failure Handling

If a stage is not indexed, inspect source directly. If runtime wiring or scene references cannot be verified, mark that segment unverified rather than filling the gap with assumptions.
