#if UNITY_EDITOR && UNITY_INCLUDE_TESTS
using System;
using System.Reflection;
using IdleDefenseSurvival.Equipment;
using IdleDefenseSurvival.Data;
using IdleDefenseSurvival.Inventory;
using IdleDefenseSurvival.Manager;
using IdleDefenseSurvival.Save;
using Newtonsoft.Json;
using NUnit.Framework;
using UnityEngine;

namespace IdleDefenseSurvival.Tests
{
    public sealed class SaveMigrationRegressionTests
    {
        [Test]
        public void SaveLoadedNotification_ExposesDataToSubscribers()
        {
            var gameObject = new GameObject(nameof(SaveManager));
            var saveManager = gameObject.AddComponent<SaveManager>();
            var saveData = new SaveData();
            SaveData observedData = null;
            Action onSaveLoaded = () => observedData = saveManager.LastLoadedSaveData;
            SaveManager.OnSaveLoaded += onSaveLoaded;

            try
            {
                var notifyMethod = typeof(SaveManager).GetMethod(
                    "NotifySaveLoaded",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.IsNotNull(notifyMethod);

                notifyMethod.Invoke(saveManager, new object[] { saveData });

                Assert.AreSame(saveData, observedData);
            }
            finally
            {
                SaveManager.OnSaveLoaded -= onSaveLoaded;
                UnityEngine.Object.DestroyImmediate(gameObject);
            }
        }

        [TestCase(1, true)]
        [TestCase(9, true)]
        [TestCase(0, false)]
        [TestCase(10, false)]
        public void SaveVersionPolicy_AcceptsOnlyCompatibleVersions(int version, bool expected)
        {
            Assert.AreEqual(expected, SaveManager.IsSupportedSaveVersion(version));
        }

        [Test]
        public void MissingSaveFields_ReceiveCurrentDefaults()
        {
            SaveData data = JsonConvert.DeserializeObject<SaveData>(
                "{\"version\":9}",
                new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });

            Assert.IsNotNull(data);
            Assert.IsNotNull(data.account);
            Assert.IsNotNull(data.currency);
            Assert.IsNotNull(data.gameState);
            Assert.IsNotNull(data.inventoryData);
            Assert.IsEmpty(data.inventoryData.Items);
            Assert.IsEmpty(data.inventoryData.SocketedGems);
            Assert.IsNotNull(data.equipmentData);
            Assert.IsEmpty(data.equipmentData.EquippedItems);
            Assert.IsEmpty(data.equipmentData.UnlockedSlots);
            Assert.IsNotNull(data.craftQueue);
            Assert.IsNotNull(data.eventData);
            Assert.IsNotNull(data.laboratoryData);
        }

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
