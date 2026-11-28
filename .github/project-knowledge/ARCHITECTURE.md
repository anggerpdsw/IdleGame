# Architecture

- Runtime namespaces use `IdleDefenseSurvival`.
- Domain behavior is owned by services/managers/registries, not UI.
- Cards use database, inventory, equipment, roll, upgrade, modifier, behavior registry, and runtime layers.
- Equipment is routed through `IEquipmentService` and specialized sub-services.
- Crafting uses a staged pipeline ending in persistence/completion and queue services.
- Combat uses player/enemy AI, projectile pooling, status controllers, and wave/spawn services.
- Save/load is centralized through `SaveManager`, with domain serializers and `SaveData`.
- JSON under `Assets/Resources/Data/` is primary balance/content data.
- Design intent lives under `Assets/Resources/Data/Design/`.

UI, scene, and prefab integration must verify real runtime wiring; file presence alone does not prove an active feature.

