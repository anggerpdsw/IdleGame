using System.Collections.Generic;
using UnityEngine;
using IdleDefenseSurvival.Data;
using IdleDefenseSurvival.Enemy;
using IdleDefenseSurvival.Manager;
using IdleDefenseSurvival.Player;

namespace IdleDefenseSurvival.Card.Behavior.Implementations
{
    public sealed class EchoShotCardBehavior : CardBehaviorBase
    {
        public override CardEffectType EffectType => CardEffectType.EchoShot;
        public override CardEventType[] SubscribedEvents => new[] { CardEventType.OnPlayerAttack };

        private int _attackCount;
        private float _echoDelaySeconds;
        private readonly Queue<(float DueTime, Transform Target)> _pendingEchoes = new();

        public override void OnEquip(CardRuntimeState state)
        {
            base.OnEquip(state);
            _attackCount = 0;
            _echoDelaySeconds = Mathf.Max(0f, GetParameter("EchoDelaySeconds"));
            _pendingEchoes.Clear();
        }

        public override void OnUnequip(CardRuntimeState state)
        {
            base.OnUnequip(state);
            _attackCount = 0;
            _pendingEchoes.Clear();
        }

        public override void OnPlayerAttack(Transform target)
        {
            _attackCount++;
            int threshold = Mathf.RoundToInt(GetCurrentValue());
            if (_attackCount >= threshold)
            {
                _pendingEchoes.Enqueue((Time.time + _echoDelaySeconds, target));
                _attackCount = 0;
            }
        }

        public override void Update(float deltaTime)
        {
            while (_pendingEchoes.Count > 0 && _pendingEchoes.Peek().DueTime <= Time.time)
                FireEcho(_pendingEchoes.Dequeue().Target);
        }

        private void FireEcho(Transform target)
        {
            var player = Player.Player.Instance;
            if (player == null) return;

            float damageMultiplier = GetParameter("EchoDamageMultiplier", 0.65f);

            if (!IsValidTarget(target)) return;

            Projectile projectile = ProjectilePool.Instance.Get();
            if (projectile != null)
            {
                projectile.transform.position = player.transform.position;
                projectile.Initialize(target, player, damageMultiplier, false);
            }
        }

        private static bool IsValidTarget(Transform target)
        {
            return target != null
                && target.gameObject.activeInHierarchy
                && target.TryGetComponent<EnemyAi>(out var enemy)
                && enemy.CurrentHealth > 0f;
        }
    }
}
