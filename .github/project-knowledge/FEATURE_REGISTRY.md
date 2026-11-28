# Feature Registry

Status values: implemented, partial, unverified, planned, broken.

This file is a routing index, not a claim of runtime readiness. Use the design inventory and implementation verification for status changes.

## Verified by repository documentation

| Feature | Status | Primary location | Known limitation |
|---|---|---|---|
| Enemy AI refactor | implemented | `Assets/Scripts/Enemy/EnemyAi.cs` | Verify current worktree state against graph/source |
| Projectile stale-target cleanup | unverified | `Assets/Scripts/Player/Projectile/Projectile.cs`, `Assets/Scripts/Manager/ProjectilePool.cs` | Code builds; Unity lifecycle and pooling behavior still need runtime validation |
| Ravager charge behavior | unverified | `Assets/Scripts/Enemy/EnemyAi.cs`, `Assets/Resources/Data/dataEnemy.json` | Approach, telegraph, and locked-direction dash are implemented; Physics2D contact damage needs Play Mode validation |
| Cards | implemented | `Assets/Scripts/Card/` | Runtime behavior depends on registered behaviors and active scene data |
| Equipment | implemented | `Assets/Scripts/Equipment/` | Set bonus content remains unverified/empty where JSON is empty |
| Crafting | implemented | `Assets/Scripts/Crafting/` | Scene access and Inspector queue wiring require Unity verification |
| Pet system | implemented | `Assets/Scripts/Pet/`, `PetManager.cs` | Runtime scene and prefab wiring require Unity verification |
| Event system | partial/unverified | `Assets/Scripts/Events/` | Normal UI/start integration and some objective/reward gaps require verification |
| VIP | implemented | `Assets/Scripts/Data/VIPData.cs` | Auto-collect is reserved unless an active call path is verified |
| Blender 3D asset workflow | unverified | `.github/agents/blender-3d-assets.agent.md`; Blender 5.3 installed locally | Current `Assets/Art/` is raster art; no `.blend`, `.fbx`, `.obj`, `.glb`, `.gltf`, or `.dae` asset was found under `Assets/` during this inspection. The workflow is guidance only; no Unity import pipeline or model content has been validated. |

Update entries only after checking current code and call paths.

