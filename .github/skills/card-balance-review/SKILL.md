---
name: card-balance-review
description: Analyze Card power, scaling, trigger rates, synergies, and outliers from actual formulas and canonical balance data.
---

# Card Balance Review

## Purpose

Assess Card strength quantitatively without inventing balance values or duplicating the canonical configuration.

## When To Use

Use for Card tuning requests, suspected dominant/weak Cards, upgrade curve analysis, or Card synergy and wave-impact review.

## Scope And Preconditions

Read `Card_Design.md`, the current loaded `dataCard.json`, the relevant behavior implementation, and the combat/progression formulas that consume it. Establish the target wave/tier, equipped level, build, and comparison baseline; ask for missing material assumptions when necessary.

## Workflow

1. Extract the Card's level formula, parameters/units, rarity, trigger conditions, durations/cooldowns, stack caps, and reset rules.
2. Trace the actual runtime formula and source of randomness; distinguish configured values from code constants and caps.
3. Calculate level-by-level values and, where possible, expected value per trigger/time (for example expected damage or uptime). Show assumptions and units.
4. Compare with Cards or baseline systems that serve the same purpose; evaluate early/mid/late game and relevant enemy/wave scaling.
5. Examine interaction and stacking with equipped Cards, player stats, combat sources, and caps. Check whether a Card dominates or invalidates other builds.
6. Run a small reproducible simulation only when actual formulas, inputs, and deterministic/random assumptions are available. Otherwise report an analytical estimate with confidence.
7. Recommend minimal alternatives with quantified before/after impacts and regression risks. Do not edit tuning unless requested.

## Decision Rules

- `dataCard.json` is the canonical Card definition/balance source; do not copy tuning into code or docs.
- Use implementation values, not descriptive text, to calculate power.
- Separate expected value from worst-case burst and explain probability assumptions.
- Coordinate with `progression-balance` when cross-progression formulas or generalized balance are affected; Card-specific conclusions remain with this agent.
- Do not claim a simulation or playtest occurred unless it was run.

## Validation Checklist

- Formula and parameter units are sourced and cited.
- Levels, triggers, uptime, caps, interactions, and relevant wave/enemy context are included.
- Baselines and assumptions are explicit.
- Recommendations preserve the single source of truth.
- Confidence and validation limits are stated.

## Expected Output

Provide a concise analysis table: Card/level, formula, expected impact, comparison, synergy/outlier risk, confidence, and adjustment options with estimated effects.

## Related

Primary agent: `card-system-specialist`. Reuse `progression-balance` for shared progression methodology; use `card-effect-audit` for uncertain mechanics and `card-runtime-tracing` for missing call paths.

## Failure Handling

If balance values are not loaded, units are ambiguous, or the formula cannot be traced, report what is unknown and do not recommend fabricated numeric tuning.
