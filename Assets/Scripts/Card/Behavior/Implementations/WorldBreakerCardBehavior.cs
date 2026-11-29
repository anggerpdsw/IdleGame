using System;
using IdleDefenseSurvival.Card;
using IdleDefenseSurvival.Data;

namespace IdleDefenseSurvival.Card.Behavior.Implementations
{
    public sealed class WorldBreakerCardBehavior : CardBehaviorBase
    {
        public override CardEffectType EffectType => CardEffectType.WorldBreaker;
        public override CardEventType[] SubscribedEvents => new[] { CardEventType.OnEnemyKilled };

        private int _killProgress;
        private int _stacks;

        public override void OnEquip(CardRuntimeState state)
        {
            base.OnEquip(state);
            OwnedCardData ownedCard = CardInventory.Instance?.GetOwnedCard(state.CardId);
            _stacks = Math.Max(0, ownedCard?.WorldBreakerStacks ?? 0);
            _killProgress = Math.Max(0, ownedCard?.WorldBreakerKillProgress ?? 0);
        }

        public override void OnEnemyKilled(int count, string enemyType, string damageSource)
        {
            if (count <= 0 || !IsPlayerOwnedKill(damageSource)) return;

            int killsPerStack = (int)GetParameter("KillsPerStack");
            if (killsPerStack <= 0) return;

            long totalProgress = (long)_killProgress + count;
            long stacksGained = totalProgress / killsPerStack;
            _killProgress = (int)(totalProgress % killsPerStack);
            _stacks = (int)Math.Min(int.MaxValue, (long)_stacks + stacksGained);
            PersistProgress();
        }

        public float GetDamageMultiplier()
            => 1f + _stacks * GetCurrentValue() * 0.01f;

        public float GetDefenseIgnoreFraction()
        {
            int stacksPerMilestone = (int)GetParameter("StacksPerDefenseIgnoreMilestone");
            if (stacksPerMilestone <= 0) return 0f;

            float ignorePercent = _stacks / stacksPerMilestone
                * GetParameter("DefenseIgnorePercentPerMilestone");
            ignorePercent = UnityEngine.Mathf.Min(
                ignorePercent,
                GetParameter("MaximumDefenseIgnorePercent"));
            return UnityEngine.Mathf.Clamp01(ignorePercent * 0.01f);
        }

        public int GetStackCount() => _stacks;

        private void PersistProgress()
        {
            OwnedCardData ownedCard = CardInventory.Instance?.GetOwnedCard(CardId);
            if (ownedCard == null) return;

            ownedCard.WorldBreakerStacks = _stacks;
            ownedCard.WorldBreakerKillProgress = _killProgress;
            CardInventory.Instance.MarkDirty();
        }

    }
}
