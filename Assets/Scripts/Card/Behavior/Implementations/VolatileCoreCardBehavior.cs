using UnityEngine;
using System.Collections.Generic;
using IdleDefenseSurvival.Data;
using IdleDefenseSurvival.Manager;
using IdleDefenseSurvival.Enemy;
using IdleDefenseSurvival.Stats;

namespace IdleDefenseSurvival.Card.Behavior.Implementations
{
    public sealed class VolatileCoreCardBehavior : CardBehaviorBase
    {
        private sealed class CoreZone
        {
            public Vector2 Position;
            public float DurationSeconds;
            public float ElapsedSeconds;
            public float NextTickSeconds = 1f;
            public float Radius;
            public float DamagePerSecondMultiplier;
        }

        public override CardEffectType EffectType => CardEffectType.VolatileCore;
        public override CardEventType[] SubscribedEvents => new[] { CardEventType.OnEnemyKilled };

        private int _killCount;
        private int _killThreshold;
        private readonly List<CoreZone> _coreZones = new();
        private readonly HashSet<EnemyAi> _enemyBuffer = new();

        public override void OnEquip(CardRuntimeState state)
        {
            base.OnEquip(state);
            _killCount = 0;
            _killThreshold = Mathf.Max(1, Mathf.RoundToInt(GetCurrentValue()));
            _coreZones.Clear();
        }

        public override void OnUnequip(CardRuntimeState state)
        {
            _killCount = 0;
            _coreZones.Clear();
        }

        public override void OnUpgrade(CardRuntimeState state, int oldLevel, int newLevel)
        {
            base.OnUpgrade(state, oldLevel, newLevel);
            _killThreshold = Mathf.Max(1, Mathf.RoundToInt(GetCurrentValue()));
        }

        public override void OnEnemyKilled(EnemyAi enemy, string damageSource)
        {
            if (enemy == null || !IsPlayerOwnedKill(damageSource)) return;

            _killCount++;
            if (_killCount >= _killThreshold)
            {
                _killCount -= _killThreshold;
                CreateVolatileCore(enemy.transform.position);
            }
        }

        public override void Update(float deltaTime)
        {
            for (int i = _coreZones.Count - 1; i >= 0; i--)
            {
                CoreZone zone = _coreZones[i];
                zone.ElapsedSeconds += deltaTime;
                while (zone.NextTickSeconds <= zone.DurationSeconds
                    && zone.NextTickSeconds <= zone.ElapsedSeconds)
                {
                    ApplyCoreDamage(zone);
                    zone.NextTickSeconds += 1f;
                }

                if (zone.ElapsedSeconds >= zone.DurationSeconds)
                    _coreZones.RemoveAt(i);
            }
        }

        private void CreateVolatileCore(Vector2 position)
        {
            _coreZones.Add(new CoreZone
            {
                Position = position,
                DurationSeconds = Mathf.Max(0f, GetParameter("DurationSeconds")),
                Radius = Mathf.Max(0f, GetParameter("Radius")),
                DamagePerSecondMultiplier = Mathf.Max(0f, GetParameter("DamagePerSecondMultiplier"))
            });
        }

        private void ApplyCoreDamage(CoreZone zone)
        {
            float attackDamage = PlayerStatsManager.Instance.GetStat(SkillType.AttackDamage);
            float damageAmount = attackDamage * zone.DamagePerSecondMultiplier;
            if (damageAmount <= 0f) return;

            Collider2D[] hits = Physics2D.OverlapCircleAll(
                zone.Position,
                zone.Radius,
                LayerMask.GetMask("Enemy"));

            _enemyBuffer.Clear();
            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<EnemyAi>(out var enemy)
                    && enemy.CurrentHealth > 0f)
                    _enemyBuffer.Add(enemy);
            }

            var damageData = new DamageData(
                damageAmount,
                DamageType.Normal,
                CriticalType.None,
                DamageSource.Player.ToString());
            foreach (var enemy in _enemyBuffer)
                enemy.TakeDamage(damageData);

            _enemyBuffer.Clear();
        }
    }
}
