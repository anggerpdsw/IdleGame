---
name: single-source-of-truth-audit
description: Trace competing data, formula, runtime, and persistence owners to verify which source is authoritative and where drift occurs.
---

# Single Source of Truth Audit

## Purpose

Identify whether a domain rule has one verifiable owner and whether consumers, UI, persistence, or duplicate data paths bypass or contradict it.

## When To Use

Use when JSON, code, docs, UI, save data, caches, or services appear to define the same value or rule; or when a specialist is unsure which implementation to change.

## Scope And Preconditions

Name the exact rule/value and affected feature. Read the domain design doc and project knowledge, then trace live code, loaded data, and direct consumers. Use `cross-system-impact` for a broader dependency map; this skill focuses on authority and drift.

## Workflow

1. Define the rule, stable identifiers, expected lifetime, and exact reported mismatch.
2. Identify candidates: authored data, loader/model, service/calculator/registry, save state, UI/cache copies, constants, and docs.
3. Trace writes, loads, transformations, and reads for each candidate. Verify resource path, initialization order, invalidation, and event refresh where relevant.
4. Build a compact ownership map: rule/value → canonical owner → read/write paths → transformations → consumers → persistence/cache → docs.
5. Compare actual semantics and units; distinguish intended derived values from duplicate authorities and display-only copies.
6. Confirm candidate drift in source and loaded data. Mark stale docs, inactive files, unverified scene/runtime wiring, and graph-coverage gaps explicitly.
7. Recommend one minimal authority or clarify that a documented proposal needs approval. Do not consolidate or edit unrelated consumers in audit-only mode.
8. If implementation is approved, route each bounded domain change to its owner and verify migration/cache/event compatibility.

## Decision Rules

- Runtime code and actually loaded JSON outrank stale docs.
- A UI display/cache is not a second authority unless it mutates the domain rule.
- Save snapshots are persistent state, not necessarily the authority for definitions or formulas.
- Similar calculations may be intentionally distinct; compare semantics and consumers before labeling duplication.
- Never infer source-of-truth status from filenames, comments, or agent ownership descriptions alone.

## Validation Checklist

- Candidate sources and direct callers are enumerated within scope.
- Load/write/read paths and refresh/invalidation are traced.
- Conflicting values are shown with units and source evidence.
- Intentional specializations and unverified edges are identified.
- Recommendation separates verified current architecture from a proposed change.

## Expected Output

Return an evidence table with candidate, actual role, read/write path, runtime status, conflict/consistency, and owner; conclude with the verified authoritative source, confidence, risks, and minimal next action.

## Related

Primary agent: `project-architecture-guardian`; domain implementation stays with the relevant specialist. Related skills: `cross-system-impact`, `project-flow-consistency-audit`, `data-json-validation`, `save-migration`.

## Failure Handling

If runtime selection or resource loading cannot be verified, do not assert which copy is active. Report the candidates and the exact missing runtime evidence.
