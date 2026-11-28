---
name: blender-modeling
description: Create and refine Blender 5.3 models for characters, monsters, equipment, terrain, and maps with reusable, Unity-conscious asset practices.
---

# Blender Modeling

## Purpose

Produce fit-for-purpose, editable Blender assets for this project's explicitly requested 3D content.

## When to Use

Use for modeling or editing player/NPC/monster characters, equipment, props, terrain, or map pieces. Do not use to replace existing 2D artwork unless that is explicitly requested.

## Required Context

- Asset role, intended camera/view, style, target platform, approximate scale, and whether animation/rigging is required
- Relevant game/design context and existing art to match
- Blender 5.3 executable: `C:\Program Files\Blender Foundation\Blender 5.3\blender.exe`

## Workflow

1. Inspect existing assets and agree on brief, deliverables, and any materially ambiguous design choices.
2. Block out silhouette and proportions before detail. Keep topology and materials appropriate to target use.
3. Characters/monsters: plan deformation loops and rig only when animation is required; keep origin/root and naming consistent.
4. Equipment: make attachment points and modular boundaries clear; do not claim compatibility with a rig without checking it.
5. Terrain/maps: prefer modular, reusable pieces and readable collision geometry when needed; do not imply 3D navigation or physics is wired into this 2D project.
6. Create UVs and materials with explicit names and texture dependencies. Avoid needless material-slot/texture proliferation.
7. Save editable `.blend` source and keep exports deterministic. Prefer background Python scripting for repeatable work; do not run destructive scripts against uninspected files.
8. Verify the output exists and inspect mesh/object names, transforms, UV/material presence, and rig/animation data when applicable.

## Reuse and Anti-Duplication

Match the existing art style and reuse existing asset parts/materials when permitted. Do not create a new asset or replace a sprite just because Blender can do so. Preserve the source file and existing Unity `.meta` identity when updating an asset.

## Verification

- Correct Blender 5.3 executable was used.
- Expected asset files and object hierarchy exist.
- Scale, orientation, origin, UVs, materials, and requested rig/animation were checked.
- State clearly when visual inspection or Unity import could not be performed.

## Knowledge Updates

Update task history for completed deliverables. Update system map or feature registry only if a reusable asset pipeline or asset collection was actually established.

