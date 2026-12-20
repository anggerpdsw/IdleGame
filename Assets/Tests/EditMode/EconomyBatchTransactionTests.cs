#if UNITY_EDITOR && UNITY_INCLUDE_TESTS
using System.Collections.Generic;
using System.Reflection;
using IdleDefenseSurvival.Economy;
using NUnit.Framework;
using UnityEngine;

namespace IdleDefenseSurvival.Tests
{
    public sealed class EconomyBatchTransactionTests
    {
        private static readonly FieldInfo InstanceField = typeof(EconomyManager).GetField(
            "_instance",
            BindingFlags.Static | BindingFlags.NonPublic);

        private EconomyManager _previousInstance;
        private GameObject _managerObject;
        private EconomyManager _manager;

        [SetUp]
        public void SetUp()
        {
            _previousInstance = (EconomyManager)InstanceField.GetValue(null);
            InstanceField.SetValue(null, null);
            _managerObject = new GameObject("EconomyBatchTransactionTest");
            _manager = _managerObject.AddComponent<EconomyManager>();
        }

        [TearDown]
        public void TearDown()
        {
            if (_managerObject != null)
                Object.DestroyImmediate(_managerObject);

            InstanceField.SetValue(null, _previousInstance);
        }

        [Test]
        public void TryAddCurrencyBatch_RejectsOverflowWithoutChangingAnyBalance()
        {
            _manager.SetCurrencyData(new CurrencyData(10, long.MaxValue, 30));
            var amounts = new Dictionary<CurrencyType, long>
            {
                [CurrencyType.Gold] = 5,
                [CurrencyType.Gem] = 1
            };

            Assert.IsFalse(_manager.TryAddCurrencyBatch(amounts, "test"));
            Assert.AreEqual(10, _manager.GetCurrency(CurrencyType.Gold));
            Assert.AreEqual(long.MaxValue, _manager.GetCurrency(CurrencyType.Gem));
            Assert.AreEqual(30, _manager.GetCurrency(CurrencyType.Meat));
        }

        [Test]
        public void TryAddCurrencyBatch_UpdatesAllBalancesBeforePublishingEvents()
        {
            _manager.SetCurrencyData(new CurrencyData(10, 20, 30));
            bool observersSawCompleteBatch = true;
            _manager.OnCurrencyChanged.AddListener((type, oldAmount, newAmount) =>
            {
                observersSawCompleteBatch &=
                    _manager.GetCurrency(CurrencyType.Gold) == 15 &&
                    _manager.GetCurrency(CurrencyType.Gem) == 27 &&
                    _manager.GetCurrency(CurrencyType.Meat) == 30;
            });

            var amounts = new Dictionary<CurrencyType, long>
            {
                [CurrencyType.Gold] = 5,
                [CurrencyType.Gem] = 7
            };

            Assert.IsTrue(_manager.TryAddCurrencyBatch(amounts, "test"));
            Assert.IsTrue(observersSawCompleteBatch);
            Assert.AreEqual(15, _manager.GetCurrency(CurrencyType.Gold));
            Assert.AreEqual(27, _manager.GetCurrency(CurrencyType.Gem));
        }

        [Test]
        public void TrySpendCurrencyBatch_RejectsInsufficientBalanceWithoutChangingAnyCurrency()
        {
            _manager.SetCurrencyData(new CurrencyData(100, 20, 30));
            var amounts = new Dictionary<CurrencyType, long>
            {
                [CurrencyType.Gold] = 5,
                [CurrencyType.Meat] = 40
            };

            Assert.IsFalse(_manager.TrySpendCurrencyBatch(amounts, "test"));
            Assert.AreEqual(100, _manager.GetCurrency(CurrencyType.Gold));
            Assert.AreEqual(20, _manager.GetCurrency(CurrencyType.Gem));
            Assert.AreEqual(30, _manager.GetCurrency(CurrencyType.Meat));
        }

        [Test]
        public void TrySpendCurrencyBatch_UpdatesAllBalancesBeforePublishingEvents()
        {
            _manager.SetCurrencyData(new CurrencyData(100, 20, 30));
            bool observersSawCompleteBatch = true;
            _manager.OnCurrencyChanged.AddListener((type, oldAmount, newAmount) =>
            {
                observersSawCompleteBatch &=
                    _manager.GetCurrency(CurrencyType.Gold) == 95 &&
                    _manager.GetCurrency(CurrencyType.Gem) == 20 &&
                    _manager.GetCurrency(CurrencyType.Meat) == 23;
            });

            var amounts = new Dictionary<CurrencyType, long>
            {
                [CurrencyType.Gold] = 5,
                [CurrencyType.Meat] = 7
            };

            Assert.IsTrue(_manager.TrySpendCurrencyBatch(amounts, "test"));
            Assert.IsTrue(observersSawCompleteBatch);
            Assert.AreEqual(95, _manager.GetCurrency(CurrencyType.Gold));
            Assert.AreEqual(23, _manager.GetCurrency(CurrencyType.Meat));
        }
    }
}
#endif
