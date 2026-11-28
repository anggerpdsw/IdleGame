---
name: blender-unity-asset-integration
description: Export Blender 5.3 models and verify their import, materials, hierarchy, and optional prefab/scene use in Unity.
---

# Blender-to-Unity Asset Integration

## Purpose

Move a Blender model into Unity without avoidable scale, axis, material, hierarchy, or asset-identity problems.

## Workflow

1. Identify model type and required Unity use. Use FBX by default for rigged/animated assets; choose another format only for a specific need.
2. Keep `.blend` editable source separate from Unity export files. When creating a dedicated location, use `Assets/Art/Blender/Source/` for sources and `Assets/Art/Models/{Characters,Equipment,Environment}/` for exported assets, adapting category names to the task.
3. Before export, apply object transforms where appropriate, use a consistent meter scale, verify object origins and hierarchy, and set a Unity-compatible axis convention (typically FBX Forward `-Z`, Up `Y`).
4. Export only required objects. Use clear, stable names. Explicitly decide whether materials/textures are embedded or stored as separate dependencies; keep texture references resolvable.
5. Import through Unity's normal `Assets` pipeline. Inspect model scale, orientation, hierarchy, material assignment, textures, rig/avatar settings, and animation clips as applicable.
6. Create or modify a prefab/scene only when requested. Keep presentation and domain logic in their existing owners; do not add gameplay behavior to the asset workflow.
7. Preserve existing `.meta` GUIDs for replaced assets. Do not generate or edit `.meta` manually unless the task specifically requires it and the Unity asset database behavior is understood.
8. Verify file references and report any import or visual check that could not be completed.

## Reuse and Anti-Duplication

Check existing folders and import conventions before introducing a new folder or format. Do not re-export or replace assets outside the requested scope.

## Verification Checklist

- Blender version and export settings are recorded.
- Exported files and texture dependencies exist.
- Unity import has no missing materials/textures.
- Scale, axes, pivots, hierarchy, and requested rig/animation are checked.
- Any prefab/scene changes are explicitly requested and verified.

## Knowledge Updates

Record only reusable pipeline decisions or verified issues in project knowledge. Do not claim the repository has a complete 3D pipeline after a one-off export.

