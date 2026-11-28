#if UNITY_EDITOR && UNITY_INCLUDE_TESTS
using IdleDefenseSurvival.Equipment;
using IdleDefenseSurvival.Inventory;
using IdleDefenseSurvival.Save;
using Newtonsoft.Json;
using NUnit.Framework;

namespace IdleDefenseSurvival.Tests
{
    public sealed class SaveMigrationRegressionTests
    {
        [Test]
        public void LegacyNestedEquipmentItem_NormalizesExactInstanceIdAndValidatesReference()
        {
            string json =
                "{\"EquippedItems\":[{\"Slot\":1,\"Item\":{\"InstanceId\":\"legacy-instance-1\",\"ItemId\":\"old_hat\"}}],\"UnlockedSlots\":[]}";
            EquipmentSaveData equipment = JsonConvert.DeserializeObject<EquipmentSaveData>(json);

            Assert.IsNotNull(equipment);
            Assert.IsNotNull(equipment.EquippedItems[0].LegacyItem);
            Assert.IsEmpty(equipment.EquippedItems[0].InstanceId);

            Assert.IsTrue(
                EquipmentSerializer.NormalizeLegacyReferences(equipment, out bool normalized, out string error),
                error);
            Assert.IsTrue(normalized);
            Assert.AreEqual("legacy-instance-1", equipment.EquippedItems[0].InstanceId);

            var inventory = new InventorySaveData
            {
                Capacity = 1,
                Items = new[]
                {
                    new InventoryItemData
                    {
                        InstanceId = "legacy-instance-1",
                        ItemId = "old_hat",
                        EquipmentType = EquipmentType.Hat,
                        Quantity = 1,
                        SlotIndex = 0
                    }
                }
            };

            Assert.IsTrue(InventorySerializer.ValidateSaveData(inventory, out error), error);
            Assert.IsTrue(EquipmentSerializer.ValidateSaveData(equipment, inventory, out error), error);
        }

        [Test]
        public void LegacyNestedEquipmentItem_WithoutStableIdIsRejected()
        {
            string json = "{\"EquippedItems\":[{\"Slot\":1,\"Item\":{\"ItemId\":\"old_hat\"}}]}";
            EquipmentSaveData equipment = JsonConvert.DeserializeObject<EquipmentSaveData>(json);

            Assert.IsFalse(
                EquipmentSerializer.NormalizeLegacyReferences(equipment, out bool normalized, out string error));
            Assert.IsFalse(normalized);
            StringAssert.Contains("stable legacy Item.InstanceId", error);
        }

        [Test]
        public void LegacyNestedEquipmentItem_ConflictingStableIdsAreRejected()
        {
            string json =
                "{\"EquippedItems\":[{\"Slot\":1,\"InstanceId\":\"current-instance\",\"Item\":{\"InstanceId\":\"legacy-instance\",\"ItemId\":\"old_hat\"}}]}";
            EquipmentSaveData equipment = JsonConvert.DeserializeObject<EquipmentSaveData>(json);

            Assert.IsFalse(
                EquipmentSerializer.NormalizeLegacyReferences(equipment, out bool normalized, out string error));
            Assert.IsFalse(normalized);
            StringAssert.Contains("conflicts with legacy Item.InstanceId", error);
        }

        [Test]
        public void LegacyNestedEquipmentItem_DoesNotResolveByItemIdWhenInstanceIdDiffers()
        {
            string json =
                "{\"EquippedItems\":[{\"Slot\":1,\"Item\":{\"InstanceId\":\"missing-instance\",\"ItemId\":\"old_hat\"}}]}";
            EquipmentSaveData equipment = JsonConvert.DeserializeObject<EquipmentSaveData>(json);
            Assert.IsTrue(
                EquipmentSerializer.NormalizeLegacyReferences(equipment, out _, out string error),
                error);

            var inventory = new InventorySaveData
            {
                Capacity = 1,
                Items = new[]
                {
                    new InventoryItemData
                    {
                        InstanceId = "different-instance",
                        ItemId = "old_hat",
                        EquipmentType = EquipmentType.Hat,
                        Quantity = 1,
                        SlotIndex = 0
                    }
                }
            };

            Assert.IsFalse(EquipmentSerializer.ValidateSaveData(equipment, inventory, out error));
            StringAssert.Contains("does not resolve to an inventory equipment instance", error);
        }
    }
}
#endif
