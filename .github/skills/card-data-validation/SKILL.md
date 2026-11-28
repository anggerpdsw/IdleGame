---
name: card-data-validation
description: Validate Card JSON schema, stable IDs, progression configuration, effect references, and runtime compatibility.
---

# Card Data Validation

## Purpose

Apply Card-specific checks on top of shared `data-json-validation` so syntactically valid but unusable Card content is caught.

## When To Use

Use when adding or editing Cards, changing `dataCard.json`, investigating a Card that fails to load/roll/equip, or auditing catalog integrity.

## Scope And Preconditions

Verify the runtime loader and model (`DatabaseJSONCache.DatabaseCard`, `CardDataContainer`, `CardDatabase`) plus `Card_Design.md`. Do not assume a JSON file is active because it exists.

## Workflow

1. Parse the actual resource JSON and confirm the loader path and loaded container.
2. Validate schema version and required container fields; verify `Progression` arrays match slot/level limits and costs/thresholds have valid ranges.
3. Validate Card IDs for non-empty uniqueness and stable use. Check display names are not used as logic identifiers.
4. Require exactly one of `EffectType` or `SkillType`; validate enum values, `Mode`, rarity, finite numeric values, and level parameters.
5. For parameters, compare names, units, ranges, and required keys with the consuming behavior. Do not reject optional parameters without checking runtime fallback semantics.
6. For behavior Cards, verify the effect is registered and the runtime can create/equip it. A valid enum alone does not prove a working behavior.
7. For mutations, verify allowed placement, unique IDs, one modifier/effect selector, supported mutation types, and consumer compatibility.
8. Check rarity configuration, available-card behavior, and UI/display assumptions where the change can affect them.
9. Run shared `data-json-validation` checks and the narrowest applicable tests/build; report any semantics not enforced by runtime validation.

## Decision Rules

- Preserve the repository's actual schema; do not add fields or enums from examples without tracing consumers.
- Do not move Card balance into code or a duplicate JSON file.
- Distinguish runtime validation from additional audit-only checks.
- If a shared schema/loader contract changes, involve the `data-save` specialist rather than creating a Card-only loader.

## Validation Checklist

- JSON parses and resource path resolves.
- IDs, required fields, types, enums, modes, ranges, and progression lengths are checked.
- Every Card effect/skill/mutation has a valid runtime consumer/registration.
- Parameter semantics and UI/save compatibility are reviewed.
- Errors identify the exact Card ID and field; no successful fallback masks invalid data.

## Expected Output

Return pass/fail results with Card ID, field/path, severity, runtime enforcement status, impact, and corrective action. Separate schema errors from compatibility warnings.

## Related

Primary agent: `card-system-specialist`. Shared skill: `data-json-validation`. Use `card-effect-audit` for behavior mismatches and `card-runtime-tracing` for consumer discovery.

## Failure Handling

If the loader or schema is ambiguous, inspect and report the actual model and code. Do not silently normalize broken data or change the shared schema without owner review.
