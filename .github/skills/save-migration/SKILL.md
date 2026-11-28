---
name: save-migration
description: Safely change persistent save structures while preserving backward compatibility and migration safety.
---

# Save Migration

1. Read `SaveManager`, `SaveData`, relevant serializers, and save design docs.
2. Determine whether the change is additive or structural.
3. Bump `CURRENT_SAVE_VERSION` for non-additive changes.
4. Add migration/default behavior for old saves.
5. Reject unsupported future versions explicitly.
6. Verify load, save, reload, and shape stability.
7. Update save version documentation.

