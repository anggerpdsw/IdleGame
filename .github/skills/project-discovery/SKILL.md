---
name: project-discovery
description: Targeted repository discovery for understanding a system without full-repository scanning.
---

# Project Discovery

## Purpose

Find the relevant owner, implementation, data, dependencies, and verification surface for a task.

## Workflow

1. Read task routing in `.github/project-knowledge/SYSTEM_MAP.md` and design docs index.
2. Find existing symbols with codebase-memory graph search.
3. Trace only relevant call directions.
4. Read exact source snippets and coverage-missed ranges.
5. Check JSON and design documentation.
6. Record verified and unverified status separately.

## Anti-Duplication

Do not scan the entire repository. Reuse task history and feature registry. Stop once the domain owner and integration points are identified.

