# Feature Registry

Status values: implemented, partial, unverified, planned, broken.

This file is a routing index, not a claim of runtime readiness. Use the design inventory and implementation verification for status changes.

## Verified by repository documentation

| Feature | Status | Primary location | Known limitation |
|---|---|---|---|
| Enemy AI refactor | implemented | `Assets/Scripts/Enemy/EnemyAi.cs` | Verify current worktree state against graph/source |
| Projectile lifecycle and stall cleanup | unverified | `Assets/Scripts/Player/Projectile/Projectile.cs`, `Assets/Scripts/Manager/ProjectilePool.cs` | Kinematic movement, hierarchy-aware enemy target resolution, target-distance fallback, invalid-target cleanup, and lifetime cleanup are implemented; Unity lifecycle and pooling still need runtime validation |
| Ravager charge behavior | unverified | `Assets/Scripts/Enemy/EnemyAi.cs`, `Assets/Resources/Data/dataEnemy.json` | Ravager stays stationary and charges toward the wind-up-time target point without steering or overshooting it; Physics2D contact damage needs Play Mode validation |
| Cards | implemented | `Assets/Scripts/Card/` | Runtime behavior depends on registered behaviors and active scene data |
| Equipment | implemented | `Assets/Scripts/Equipment/` | Set bonus content remains unverified/empty where JSON is empty |
| Crafting | implemented | `Assets/Scripts/Crafting/` | Scene access and Inspector queue wiring require Unity verification |
| Pet system | implemented | `Assets/Scripts/Pet/`, `PetManager.cs` | Runtime scene and prefab wiring require Unity verification |
| Laboratory | partial/unverified | `Assets/Scripts/Laboratory/`, `Assets/Resources/Data/Laboratory/dataLaboratoryRecipes.json` | Five-slot persistence, offline UTC research timers, scene-authored UI, and Skill/Card effects are implemented. Every current SkillType has a 250-level cap, impact-weighted linear Gold/Meat/time bases, and a per-level modifier scaled to preserve its previous maximum; Skill materials scale linearly to avoid runaway counts. Card costs/materials retain exponential scaling and the 2.51-hour normal-speed income floor. Scene wiring and balance still need Unity runtime verification |
| Event system | partial/unverified | `Assets/Scripts/Events/` | Normal UI/start integration and some objective/reward gaps require verification |
| VIP | implemented | `Assets/Scripts/Data/VIPData.cs` | Auto-collect is reserved unless an active call path is verified |
| Victory retry | unverified | `Assets/Scripts/Controller/VictoryController.cs`, `Assets/Scripts/Core/SceneLoader.cs` | Manual retry reloads the same tier at Wave 1; VIP `maxSpeed` auto-retries after a visible 10-second countdown and restores the previous game speed. Unity Play Mode validation remains needed. |
| Blender 3D asset workflow | unverified | `.github/agents/blender-3d-assets.agent.md`; Blender 5.3 installed locally | Current `Assets/Art/` is raster art; no `.blend`, `.fbx`, `.obj`, `.glb`, `.gltf`, or `.dae` asset was found under `Assets/` during this inspection. The workflow is guidance only; no Unity import pipeline or model content has been validated. |

Update entries only after checking current code and call paths.

