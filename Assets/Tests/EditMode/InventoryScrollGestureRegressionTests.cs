#if UNITY_EDITOR && UNITY_INCLUDE_TESTS
using System.Reflection;
using IdleDefenseSurvival.Inventory;
using IdleDefenseSurvival.UI.Inventory;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IdleDefenseSurvival.Tests
{
    public sealed class InventoryScrollGestureRegressionTests
    {
        private GameObject _scrollRoot;
        private GameObject _inventoryUiObject;
        private GameObject _slotObject;
        private ScrollRect _scrollRect;
        private RectTransform _content;
        private InventorySlotUI _slotUI;
        private InventoryItem _item;

        [SetUp]
        public void SetUp()
        {
            _scrollRoot = new GameObject("ScrollRect", typeof(RectTransform), typeof(ScrollRect));
            _scrollRoot.GetComponent<RectTransform>().sizeDelta = new Vector2(200f, 100f);

            var viewportObject = new GameObject("Viewport", typeof(RectTransform));
            viewportObject.transform.SetParent(_scrollRoot.transform, false);
            var viewport = viewportObject.GetComponent<RectTransform>();
            viewport.anchorMin = Vector2.zero;
            viewport.anchorMax = Vector2.one;
            viewport.offsetMin = Vector2.zero;
            viewport.offsetMax = Vector2.zero;

            var contentObject = new GameObject("Content", typeof(RectTransform));
            contentObject.transform.SetParent(viewport, false);
            _content = contentObject.GetComponent<RectTransform>();
            _content.anchorMin = new Vector2(0f, 1f);
            _content.anchorMax = new Vector2(1f, 1f);
            _content.pivot = new Vector2(0.5f, 1f);
            _content.sizeDelta = new Vector2(0f, 400f);

            _scrollRect = _scrollRoot.GetComponent<ScrollRect>();
            _scrollRect.viewport = viewport;
            _scrollRect.content = _content;
            _scrollRect.horizontal = false;
            _scrollRect.vertical = true;
            Canvas.ForceUpdateCanvases();
            _scrollRect.verticalNormalizedPosition = 0.5f;
            Canvas.ForceUpdateCanvases();

            _inventoryUiObject = new GameObject("InventoryUI", typeof(RectTransform));
            _inventoryUiObject.SetActive(false);
            var inventoryUI = _inventoryUiObject.AddComponent<InventoryUI>();

            _slotObject = new GameObject("InventorySlot", typeof(RectTransform), typeof(InventorySlotUI));
            _slotObject.transform.SetParent(_content, false);
            _slotUI = _slotObject.GetComponent<InventorySlotUI>();
            _slotUI.Initialize(0, inventoryUI);

            _item = new InventoryItem { ItemId = "test_item" };
            SetField(_slotUI, "_currentItem", _item);
        }

        [TearDown]
        public void TearDown()
        {
            InventoryDragItem.DraggedItem = null;
            Object.DestroyImmediate(_scrollRoot);
            Object.DestroyImmediate(_inventoryUiObject);
        }

        [Test]
        public void ShortVerticalSwipeOnOccupiedSlotMovesParentScrollRect()
        {
            var eventData = CreateEventData(
                new Vector2(100f, 50f),
                new Vector2(100f, 40f));
            _slotUI.OnPointerDown(eventData);
            _scrollRect.OnInitializePotentialDrag(eventData);
            _slotUI.OnBeginDrag(eventData);

            float initialContentY = _content.anchoredPosition.y;
            eventData.position = new Vector2(100f, 80f);
            eventData.delta = new Vector2(0f, 40f);
            _slotUI.OnDrag(eventData);
            _slotUI.OnEndDrag(eventData);

            Assert.AreNotEqual(initialContentY, _content.anchoredPosition.y);
            Assert.IsNull(InventoryDragItem.DraggedItem);
        }

        [Test]
        public void HorizontalSwipeOnOccupiedSlotStillStartsItemDrag()
        {
            var eventData = CreateEventData(
                new Vector2(50f, 50f),
                new Vector2(70f, 50f));
            _slotUI.OnPointerDown(eventData);
            _slotUI.OnBeginDrag(eventData);

            Assert.AreSame(_item, InventoryDragItem.DraggedItem);
        }

        [Test]
        public void CapacityChangeAddsOnlyTheNewSlotViews()
        {
            var containerObject = new GameObject("Grid", typeof(RectTransform));
            var inventoryUIObject = new GameObject("InventoryUI", typeof(RectTransform));
            inventoryUIObject.SetActive(false);
            var inventoryUI = inventoryUIObject.AddComponent<InventoryUI>();
            var prefab = new GameObject("SlotPrefab", typeof(RectTransform), typeof(InventorySlotUI));

            try
            {
                SetField(inventoryUI, "_gridContainer", containerObject.GetComponent<RectTransform>());
                SetField(inventoryUI, "_slotPrefab", prefab);

                InvokeEnsureSlotUIs(inventoryUI, 2);
                var firstSlot = containerObject.transform.GetChild(0);

                InvokeEnsureSlotUIs(inventoryUI, 4);

                Assert.AreEqual(4, containerObject.transform.childCount);
                Assert.AreEqual(4, ((InventorySlotUI[])GetField(inventoryUI, "_slotUIs")).Length);
                Assert.AreSame(firstSlot, containerObject.transform.GetChild(0));
            }
            finally
            {
                Object.DestroyImmediate(containerObject);
                Object.DestroyImmediate(inventoryUIObject);
                Object.DestroyImmediate(prefab);
            }
        }

        private static PointerEventData CreateEventData(Vector2 pressPosition, Vector2 position)
        {
            return new PointerEventData(null)
            {
                button = PointerEventData.InputButton.Left,
                pressPosition = pressPosition,
                position = position,
                delta = position - pressPosition
            };
        }

        private static void SetField(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(
                fieldName,
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"Expected private field '{fieldName}'.");
            field.SetValue(target, value);
        }

        private static object GetField(object target, string fieldName)
        {
            var field = target.GetType().GetField(
                fieldName,
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"Expected private field '{fieldName}'.");
            return field.GetValue(target);
        }

        private static void InvokeEnsureSlotUIs(InventoryUI inventoryUI, int capacity)
        {
            var method = typeof(InventoryUI).GetMethod(
                "EnsureSlotUIs",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(method, "Expected InventoryUI.EnsureSlotUIs.");
            method.Invoke(inventoryUI, new object[] { capacity });
        }
    }
}
#endif
