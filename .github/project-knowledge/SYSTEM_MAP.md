# System Map

| Domain | Primary implementation | Data/design |
|---|---|---|
| Player/combat | `Assets/Scripts/Player/`, `Assets/Scripts/Manager/ProjectilePool.cs` | `Player_Design.md`, `Combat_Design.md`, `Projectile_Design.md` |
| Enemy/spawn/wave | `Assets/Scripts/Enemy/`, `EnemySpawner.cs`, `WaveManager.cs` | `Enemy_Design.md`, `Spawn_Design.md`, `Wave_Design.md`, enemy/wave JSON |
| Cards | `Assets/Scripts/Card/`, `Assets/Scripts/Manager/CardManager.cs` | `Card_Design.md`, `Card/dataCard.json` |
| Equipment/item/inventory | `Assets/Scripts/Equipment/`, `Assets/Scripts/Inventory/`, `Assets/Scripts/Item/` | `Equipment_Design.md`, `Inventory_Design.md`, `Item_Design.md` |
| Gems/crafting/materials | `Assets/Scripts/Items/`, `Assets/Scripts/Crafting/` | `Crafting_Design.md`, `Material_Design.md`, `Herb_Design.md` |
| Pets | `Assets/Scripts/Pet/`, `PetManager.cs` | `PetSystem.md`, `Pet/dataPet.json` |
| Economy/rewards | `Assets/Scripts/Economy/`, `Assets/Scripts/Reward/` | `Economy_Design.md`, `Reward_Design.md` |
| Missions/daily/idle/VIP | `Assets/Scripts/Mission/`, `Assets/Scripts/Daily/`, `Assets/Scripts/IdleReward/` | matching design docs |
| Save/scene/UI | `Assets/Scripts/Manager/SaveManager.cs`, `Assets/Scripts/Core/`, `Assets/Scripts/UI/` | `SaveManager_Design.md`, `ScenePersistence_Design.md`, `UI_Design.md` |
| Art and requested 3D assets | `Assets/Art/` (currently raster art); Blender workflow: `.github/agents/blender-3d-assets.agent.md` | `.github/skills/blender-modeling/`, `.github/skills/blender-unity-asset-integration/` |

Use `Assets/Resources/Data/Design/README.md` for task-to-document routing.

