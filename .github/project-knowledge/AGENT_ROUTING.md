# Agent Routing

| Request | Primary agent | Skills / collaboration |
|---|---|---|
| Task classification, scope, and delivery across specialists | `project-orchestrator` | `project-discovery`, `cross-system-impact`, `agent-handoff-coordination` when multiple owners are genuinely needed |
| Card definitions, effects, runtime, lifecycle, Card-specific balance, or Card bugs | `card-system-specialist` | `card-effect-audit`, `card-implementation`, `card-balance-review`, `card-data-validation`, `card-runtime-tracing`, `card-regression-testing`; shared implementation/validation skills as needed |
| Combat, enemy, projectile, wave, ultimate, status | `gameplay-combat` | `bug-investigation`, `regression-check`; collaborate with Card Specialist for Card-specific behavior |
| Attributes, modifiers, economy, rewards, and progression-wide formulas excluding Card ownership | `progression-balance` | `feature-implementation`, `cross-system-impact`; collaborate with Card Specialist when Card power depends on shared progression formulas |
| Inventory, equipment, gem, crafting, consumable, pet | `item-inventory` | `feature-implementation`, `data-json-validation` |
| UI, scene, prefab, Inspector, input | `ui-scene` | `unity-scene-integration`, `cross-system-impact` |
| JSON, shared data contracts, save, serialization, migration | `data-save` | `data-json-validation`, `save-migration`; collaborate with the domain owner |
| Requested 3D characters, monsters, equipment, terrain, maps, Blender modeling/export | `blender-3d-assets` | `blender-modeling`, `blender-unity-asset-integration`; `ui-scene` owns scene/prefab integration |
| Explicit architecture/consistency/SSOT audit or agent/skill ecosystem maintenance | `project-architecture-guardian` audits; `project-orchestrator` coordinates delivery when implementation spans domains | `project-flow-consistency-audit`, `cross-system-impact`, `agent-ecosystem-management`, `skill-ecosystem-management`, `single-source-of-truth-audit`; use domain owners for bounded implementation |
| Final changed-scope review or regression assessment | `qa-code-review` | `regression-check`, `documentation-sync` |

## Collaboration Boundaries

- `project-orchestrator` remains the sole task classifier and delivery coordinator. Domain specialists own implementation inside their systems.
- `card-system-specialist` owns Card-side behavior and Card-specific tuning. `progression-balance` owns shared progression formulas; `gameplay-combat` owns generic combat behavior and APIs; `data-save` owns shared schema/persistence; `ui-scene` owns presentation.
- `project-architecture-guardian` audits architecture and maintains agent/skill integration when requested. It does not replace the orchestrator or domain owners and does not implement unapproved consolidation.
- Blender modeling/export stays separate from Unity scene/prefab lifecycle. Keep the project's 2D presentation unless 3D work is explicitly requested.
- Route only actual dependencies. Give each shared file one writer at a time; pass bounded scope, evidence, ownership, exclusions, and verification criteria.
- Shared skills provide reusable procedures; specialist skills add only domain-specific checks. Prefer existing skills over creating duplicates.
