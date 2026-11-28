#if UNITY_EDITOR && UNITY_INCLUDE_TESTS
using System.Collections.Generic;
using System.Reflection;
using IdleDefenseSurvival;
using IdleDefenseSurvival.Data;
using IdleDefenseSurvival.Equipment;
using IdleDefenseSurvival.Inventory;
using IdleDefenseSurvival.Items;
using IdleDefenseSurvival.Manager;
using IdleDefenseSurvival.Modifiers;
using IdleDefenseSurvival.Modifiers.Effects;
using IdleDefenseSurvival.Stats;
using NUnit.Framework;
using UnityEngine;

namespace IdleDefenseSurvival.Tests
{
    public sealed class EquipmentLifecycleRegressionTests
    {
        private TestEquipmentRepository _repository;
        private EquipmentEffectService _effectService;
        private EquipmentSetBonusService _setBonusService;

        [SetUp]
        public void SetUp()
        {
            _repository = new TestEquipmentRepository();
            _effectService = new EquipmentEffectService(_repository);
            EffectRegistry.Instance.RegisterEffect(
                SpecialEffectType.HealEverySecond,
                new TrackingEffectFactory());
        }

        [TearDown]
        public void TearDown()
        {
            _setBonusService?.Clear();
            _repository?.ClearActiveEffects();
            EffectRegistry.Instance.RegisterEffect<HealEverySecondEffect>();
        }

        [Test]
        public void UpdateEffects_DeactivatesAndRemovesAnEffectThatCompletes()
        {
            var effect = new TrackingEffect { KeepActive = false };
            _repository.AddActiveEffect(effect);

            _effectService.UpdateEffects(0.25f);

            Assert.AreEqual(1, effect.UpdateCount);
            Assert.AreEqual(1, effect.DeactivateCount);
            Assert.AreEqual(0, _repository.ActiveEffects.Count);
        }

        [Test]
        public void SetTierEffects_AreRemovedWithTheirOwnTier()
        {
            var firstTier = CreateTier(2);
            var secondTier = CreateTier(3);
            var set = new SetBonusData
            {
                SetId = "test_set",
                Tiers = new[] { firstTier, secondTier }
            };
            _setBonusService = new EquipmentSetBonusService(
                _repository,
                new EquipmentModifierService(_repository),
                new EquipmentEventDispatcher());

            _setBonusService.CheckSetBonusTier(set, 0, 2);
            _setBonusService.CheckSetBonusTier(set, 2, 3);
            Assert.AreEqual(2, _repository.ActiveEffects.Count);

            _setBonusService.CheckSetBonusTier(set, 3, 2);
            Assert.AreEqual(1, _repository.ActiveEffects.Count);

            _setBonusService.CheckSetBonusTier(set, 2, 1);
            Assert.AreEqual(0, _repository.ActiveEffects.Count);
        }

        [Test]
        public void ModifierManagerUpdate_RemovesExpiredUnityTimeModifiers()
        {
            var manager = ModifierManager.Instance;
            bool createdManager = manager == null;
            GameObject managerObject = createdManager
                ? new GameObject("ModifierManagerRegressionTest")
                : manager.gameObject;

            if (createdManager)
                manager = managerObject.AddComponent<ModifierManager>();

            try
            {
                const string modifierId = "test_expired_unity_time_modifier";
                manager.AddModifier(new StatModifier
                {
                    Id = modifierId,
                    Source = ModifierSource.Buff,
                    Stat = SkillType.AttackDamage,
                    Mode = ModifierMode.Flat,
                    Value = 10f,
                    Permanent = false,
                    ExpireTime = Time.time - 1f
                });

                typeof(ModifierManager)
                    .GetField("_expiryCleanupTimer", BindingFlags.Instance | BindingFlags.NonPublic)
                    .SetValue(manager, 1f);
                manager.SendMessage("Update", SendMessageOptions.RequireReceiver);

                Assert.IsFalse(manager.HasModifier(modifierId));
            }
            finally
            {
                manager.ClearAll();
                if (createdManager)
                    Object.DestroyImmediate(managerObject);
            }
        }

        private static SetBonusTier CreateTier(int requiredPieces) => new()
        {
            RequiredPieces = requiredPieces,
            SpecialEffects = new[]
            {
                new SpecialEffectEntry
                {
                    EffectType = SpecialEffectType.HealEverySecond,
                    IsActive = true
                }
            }
        };

        private sealed class TrackingEffectFactory : IEffectFactory
        {
            public SpecialEffectType EffectType => SpecialEffectType.HealEverySecond;
            public IEquipmentEffect Create() => new TrackingEffect();

            public IEquipmentEffect Create(
                SpecialEffectEntry config,
                InventoryItem item,
                EquipmentType slot)
            {
                var effect = new TrackingEffect();
                effect.Initialize(config, item, slot);
                return effect;
            }
        }

        private sealed class TrackingEffect : BaseEquipmentEffect
        {
            public override SpecialEffectType EffectType => SpecialEffectType.HealEverySecond;
            public bool KeepActive = true;
            public int UpdateCount { get; private set; }
            public int DeactivateCount { get; private set; }

            public override bool OnUpdate(EquipmentContext context, float deltaTime)
            {
                UpdateCount++;
                return KeepActive;
            }

            public override void OnDeactivate(EquipmentContext context)
            {
                DeactivateCount++;
                base.OnDeactivate(context);
            }
        }

        private sealed class TestEquipmentRepository : IEquipmentRepository
        {
            private readonly Dictionary<EquipmentType, InventoryItem> _equipped = new();
            private readonly Dictionary<string, int> _setCounts = new();
            private readonly HashSet<EquipmentType> _unlockedSlots = new();
            private readonly List<IEquipmentEffect> _activeEffects = new();

            public IReadOnlyDictionary<EquipmentType, InventoryItem> EquippedItems => _equipped;
            public BuildProfile BuildProfile => IdleDefenseSurvival.BuildProfile.All;
            public IReadOnlyCollection<EquipmentType> UnlockedSlots => _unlockedSlots;
            public IReadOnlyList<IEquipmentEffect> ActiveEffects => _activeEffects;
            public IEnumerable<string> ActiveSetIds => _setCounts.Keys;

            public bool TryGetEquipped(EquipmentType slot, out InventoryItem item) =>
                _equipped.TryGetValue(slot, out item);

            public void SetEquipped(EquipmentType slot, InventoryItem item) => _equipped[slot] = item;
            public bool RemoveEquipped(EquipmentType slot, out InventoryItem item) => _equipped.Remove(slot, out item);
            public bool IsSlotUnlocked(EquipmentType slot) => _unlockedSlots.Contains(slot);

            public void SetSlotUnlocked(EquipmentType slot, bool unlocked)
            {
                if (unlocked) _unlockedSlots.Add(slot);
                else _unlockedSlots.Remove(slot);
            }

            public void UpdateSetPieceCount(string setId, int newCount)
            {
                if (newCount > 0) _setCounts[setId] = newCount;
                else _setCounts.Remove(setId);
            }

            public int GetSetPieceCount(string setId) => _setCounts.TryGetValue(setId, out var count) ? count : 0;
            public void ClearSetCounts() => _setCounts.Clear();
            public IReadOnlyDictionary<string, int> SnapshotSetCounts() => new Dictionary<string, int>(_setCounts);
            public void AddActiveEffect(IEquipmentEffect effect) => _activeEffects.Add(effect);
            public void RemoveActiveEffect(IEquipmentEffect effect) => _activeEffects.Remove(effect);
            public void ClearActiveEffects() => _activeEffects.Clear();
        }
    }
}
#endif
