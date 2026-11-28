using System;
using System.Collections.Generic;
using System.Linq;
using IdleDefenseSurvival.Inventory;
using IdleDefenseSurvival.Equipment;

namespace IdleDefenseSurvival.Save
{
    /// <summary>
    /// Equipment serializer - handles serialization/deserialization of equipment data.
    /// v4: EquippedItems stores only (Slot, InstanceId) - items live in inventory.
    /// </summary>
    public static class EquipmentSerializer
    {
        /// <summary>
        /// Serializes equipment to save data.
        /// </summary>
        public static EquipmentSaveData Serialize(IEquipmentService equipment)
        {
            if (equipment == null) return EquipmentSaveData.CreateEmpty();

            var equippedItems = new List<EquipmentInstanceIdData>();

            foreach (var kvp in equipment.EquippedItems)
            {
                equippedItems.Add(new EquipmentInstanceIdData
                {
                    Slot = kvp.Key,
                    InstanceId = kvp.Value?.InstanceId
                });
            }

            var unlockedSlots = new List<UnlockedSlotData>();
            foreach (var slot in equipment.SlotData)
            {
                if (slot.IsUnlocked)
                {
                    unlockedSlots.Add(new UnlockedSlotData
                    {
                        Slot = slot.Slot,
                        IsUnlocked = true
                    });
                }
            }

            return new EquipmentSaveData
            {
                EquippedItems = equippedItems.ToArray(),
                UnlockedSlots = unlockedSlots.ToArray(),
                LastModifiedTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            };
        }

        /// <summary>
        /// Deserializes equipment from save data.
        /// </summary>
        public static void Deserialize(IEquipmentService equipment, EquipmentSaveData data)
        {
            if (equipment == null || data == null) return;

            equipment.LoadFromSaveData(data);
        }

        /// <summary>
        /// Converts the v3 nested "Item" payload to the current InstanceId reference.
        /// The nested inventory item's InstanceId is the only accepted migration key;
        /// an absent or conflicting ID must be handled as a blocked save, not guessed
        /// from ItemId or silently skipped by EquipmentService.
        /// </summary>
        public static bool NormalizeLegacyReferences(EquipmentSaveData data, out bool normalized, out string error)
        {
            normalized = false;
            error = string.Empty;

            if (data == null)
            {
                error = "Save data is null";
                return false;
            }

            if (data.EquippedItems == null) return true;

            foreach (var equipped in data.EquippedItems)
            {
                if (equipped == null) continue;

                string legacyInstanceId = equipped.LegacyItem?.InstanceId;
                bool hasCurrentId = !string.IsNullOrWhiteSpace(equipped.InstanceId);
                bool hasLegacyId = !string.IsNullOrWhiteSpace(legacyInstanceId);

                if (hasCurrentId)
                {
                    if (hasLegacyId
                        && !string.Equals(equipped.InstanceId, legacyInstanceId, StringComparison.Ordinal))
                    {
                        error = $"Equipment reference {equipped.InstanceId} conflicts with legacy Item.InstanceId {legacyInstanceId}";
                        return false;
                    }

                    continue;
                }

                if (!hasLegacyId)
                {
                    error = $"Equipment slot {equipped.Slot} has neither InstanceId nor a stable legacy Item.InstanceId";
                    return false;
                }

                equipped.InstanceId = legacyInstanceId;
                normalized = true;
            }

            return true;
        }

        /// <summary>
        /// Validates equipment save data integrity.
        /// </summary>
        public static bool ValidateSaveData(EquipmentSaveData data, out string error)
        {
            error = string.Empty;

            if (data == null)
            {
                error = "Save data is null";
                return false;
            }

            if (data.EquippedItems == null)
            {
                error = "EquippedItems array is null";
                return false;
            }

            var seenInstanceIds = new HashSet<string>();
            var seenSlots = new HashSet<EquipmentType>();

            foreach (var equipData in data.EquippedItems)
            {
                if (equipData == null)
                {
                    error = "EquippedItems array contains a null entry";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(equipData.InstanceId))
                {
                    error = $"Equipment slot {equipData.Slot} has no InstanceId";
                    return false;
                }

                if (equipData.Slot == EquipmentType.None
                    || !Enum.IsDefined(typeof(EquipmentType), equipData.Slot))
                {
                    error = $"Invalid equipment slot: {equipData.Slot}";
                    return false;
                }

                if (!seenInstanceIds.Add(equipData.InstanceId))
                {
                    error = $"Duplicate InstanceId: {equipData.InstanceId}";
                    return false;
                }

                if (!seenSlots.Add(equipData.Slot))
                {
                    error = $"Duplicate slot: {equipData.Slot}";
                    return false;
                }
            }

            var seenUnlockedSlots = new HashSet<EquipmentType>();
            foreach (var unlockedSlot in data.UnlockedSlots ?? Array.Empty<UnlockedSlotData>())
            {
                if (unlockedSlot == null)
                {
                    error = "UnlockedSlots array contains a null entry";
                    return false;
                }

                if (unlockedSlot.Slot == EquipmentType.None
                    || !Enum.IsDefined(typeof(EquipmentType), unlockedSlot.Slot))
                {
                    error = $"Invalid unlocked equipment slot: {unlockedSlot.Slot}";
                    return false;
                }

                if (!unlockedSlot.IsUnlocked)
                {
                    error = $"UnlockedSlots contains a locked slot: {unlockedSlot.Slot}";
                    return false;
                }

                if (!seenUnlockedSlots.Add(unlockedSlot.Slot))
                {
                    error = $"Duplicate unlocked slot: {unlockedSlot.Slot}";
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Validates equipment references against the inventory payload before either
        /// service applies state. References must resolve by stable InstanceId; matching
        /// by ItemId could silently attach a different equipment instance.
        /// </summary>
        public static bool ValidateSaveData(
            EquipmentSaveData data,
            InventorySaveData inventoryData,
            out string error)
        {
            if (!ValidateSaveData(data, out error)) return false;
            if (data.EquippedItems.Length == 0) return true;

            if (inventoryData?.Items == null)
            {
                error = "Equipped items are present but inventory data is missing";
                return false;
            }

            foreach (var equipped in data.EquippedItems)
            {
                InventoryItemData inventoryItem = null;
                foreach (var candidate in inventoryData.Items)
                {
                    if (candidate == null || !candidate.EquipmentType.HasValue) continue;

                    if (string.Equals(candidate.InstanceId, equipped.InstanceId, StringComparison.Ordinal))
                    {
                        inventoryItem = candidate;
                        break;
                    }
                }

                if (inventoryItem == null)
                {
                    error = $"Equipped item {equipped.InstanceId} does not resolve to an inventory equipment instance";
                    return false;
                }

                if (inventoryItem.EquipmentType != equipped.Slot)
                {
                    error = $"Equipped item {equipped.InstanceId} is stored as {inventoryItem.EquipmentType} but references slot {equipped.Slot}";
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Repairs common equipment save data issues.
        /// </summary>
        public static EquipmentSaveData RepairSaveData(EquipmentSaveData data)
        {
            if (data == null) return EquipmentSaveData.CreateEmpty();

            var repaired = new EquipmentSaveData
            {
                EquippedItems = data.EquippedItems ?? Array.Empty<EquipmentInstanceIdData>(),
                UnlockedSlots = data.UnlockedSlots ?? Array.Empty<UnlockedSlotData>(),
                LastModifiedTimestamp = data.LastModifiedTimestamp
            };

            var validEquipped = new List<EquipmentInstanceIdData>();
            var seenIds = new HashSet<string>();
            var seenSlots = new HashSet<EquipmentType>();

            foreach (var equipData in repaired.EquippedItems)
            {
                if (equipData == null || string.IsNullOrEmpty(equipData.InstanceId)) continue;

                // Generate new InstanceId if empty or duplicate
                if (seenIds.Contains(equipData.InstanceId))
                {
                    equipData.InstanceId = Guid.NewGuid().ToString();
                }
                seenIds.Add(equipData.InstanceId);

                // Fix slot conflicts - move to first available compatible slot
                EquipmentType targetSlot = equipData.Slot;
                if (seenSlots.Contains(targetSlot))
                {
                    // Find first available slot
                    foreach (EquipmentType slot in EquipmentTypeExtensions.GetAllTypes())
                    {
                        if (!seenSlots.Contains(slot))
                        {
                            targetSlot = slot;
                            break;
                        }
                    }
                }

                equipData.Slot = targetSlot;
                seenSlots.Add(targetSlot);
                validEquipped.Add(equipData);
            }

            repaired.EquippedItems = validEquipped.ToArray();
            return repaired;
        }
    }
}
