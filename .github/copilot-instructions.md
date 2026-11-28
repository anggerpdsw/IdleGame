# IdleDefenseSurvival Copilot Instructions

Use repository knowledge before implementation:

- Read `CLAUDE.md` for project rules.
- Read the relevant document under `Assets/Resources/Data/Design/`.
- Read `Assets/Resources/Data/Design/README.md` for task routing.
- Read `.github/project-knowledge/PROJECT_CONTEXT.md` and `SYSTEM_MAP.md` for this AI workflow.
- Use the codebase-memory graph for structural C# discovery and direct source reads for verification.
- Call `check_index_coverage` for evidence files relied on; use missed ranges or direct grep/view when coverage is partial.

Before changing code:

1. Identify the domain owner and existing implementation.
2. Reuse existing services, registries, handlers, models, utilities, and event paths.
3. Check JSON and design documentation; verify runtime code before trusting stale documentation.
4. Preserve save compatibility unless a migration is explicitly required and documented.
5. Keep UI out of gameplay/business logic.
6. Do not create parallel managers or duplicate pipelines.
7. Update only knowledge and design documents directly affected by the change.

Use `TASK_HISTORY.md` before repeating substantial investigation. Use `FEATURE_REGISTRY.md` to distinguish implemented, partial, planned, and unverified features.

Route Card definitions, effects, runtime behavior, Card-specific balance, and Card bugs to `.github/agents/card-system-specialist.agent.md`; retain `progression-balance` for shared progression formulas and the relevant domain specialist for non-Card systems. Use Card-specific skills from `AGENT_ROUTING.md` and collaborate across actual ownership boundaries.

For explicit architecture, source-of-truth, consistency, or agent/skill ecosystem audits, use `.github/agents/project-architecture-guardian.agent.md` with the applicable skills. The guardian audits and maintains ecosystem routing; `.github/agents/project-orchestrator.agent.md` remains the task classifier and delivery coordinator.

For requests to audit consistency across implementations or propose consolidation, use `.github/skills/project-flow-consistency-audit/SKILL.md`. Default to read-only audit; group decisions and wait for explicit user approval before consolidation. Route findings to only the specialists covering the audited systems.

For explicitly requested 3D modeling or Blender asset work, route through `.github/agents/blender-3d-assets.agent.md` and the Blender skills. The project is currently 2D; do not replace sprites or assume 3D gameplay integration without an explicit request.

