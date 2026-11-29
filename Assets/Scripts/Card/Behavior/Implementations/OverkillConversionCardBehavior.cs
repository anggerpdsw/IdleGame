using UnityEngine;
using IdleDefenseSurvival.Data;
using IdleDefenseSurvival.Manager;
using IdleDefenseSurvival.Stats;
using IdleDefenseSurvival.Enemy;

namespace IdleDefenseSurvival.Card.Behavior.Implementations
{
    public sealed class OverkillConversionCardBehavior : CardBehaviorBase, ICardHUDProvider
    {
        public override CardEffectType EffectType => CardEffectType.OverkillConversion;
        // Listen for enemy-kill events to capture overkill damage.
        public override CardEventType[] SubscribedEvents => new[] { CardEventType.OnEnemyKilled };

        private const string RangeModifierId = "Card:OverkillConversion_Range";

        private float _conversionRatioPercent;
        private float _maximumRangeBonusPercent;
        private float _durationSeconds;

        private int _currentStacks;
        private float _currentRangeBonusPercent;
        private float _stackTimer;

        public override void OnEquip(CardRuntimeState state)
        {
            base.OnEquip(state);
            _conversionRatioPercent = GetParameter("ConversionRatioPercent", 3f);
            _maximumRangeBonusPercent = Mathf.Max(0f, GetParameter("MaximumRangeBonusPercent", 30f));
            _durationSeconds = GetParameter("DurationSeconds", 4f);
            _currentStacks = 0;
            _currentRangeBonusPercent = 0f;
            _stackTimer = 0f;
        }

        public override void OnEnemyKilled(int count, string enemyType, string damageSource)
        {
            // This is handled through the projectile's overkill damage tracking
            // The actual conversion happens when overkill damage is dealt
        }

        public override void OnEnemyKilled(EnemyAi enemy, string damageSource)
        {
            if (enemy == null || _currentRangeBonusPercent >= _maximumRangeBonusPercent)
                return;
            float rangeBonus = CalculateConvertedRangePercent(
                enemy.LastOverkillDamage,
                enemy.MaxHealth,
                _conversionRatioPercent,
                GetCurrentValue());
            if (rangeBonus <= 0f) return;

            _currentStacks++;
            _currentRangeBonusPercent = Mathf.Min(
                _currentRangeBonusPercent + rangeBonus,
                _maximumRangeBonusPercent);
            _stackTimer = _durationSeconds;
            ApplyModifier();
        }

        public static float CalculateConvertedRangePercent(
            float overkillDamage,
            float enemyMaxHealth,
            float conversionRatioPercent,
            float maximumPerKillPercent)
        {
            if (float.IsNaN(overkillDamage) || float.IsInfinity(overkillDamage)
                || float.IsNaN(enemyMaxHealth) || float.IsInfinity(enemyMaxHealth)
                || overkillDamage <= 0f || enemyMaxHealth <= 0f
                || conversionRatioPercent <= 0f || maximumPerKillPercent <= 0f)
                return 0f;

            float overkillFraction = overkillDamage / enemyMaxHealth;
            float convertedPercent = overkillFraction * conversionRatioPercent;
            if (float.IsNaN(convertedPercent) || float.IsInfinity(convertedPercent))
                return maximumPerKillPercent;
            return Mathf.Min(convertedPercent, maximumPerKillPercent);
        }

        public override void Update(float deltaTime)
        {
            if (_currentStacks > 0)
            {
                _stackTimer -= deltaTime;
                if (_stackTimer <= 0f)
                {
                    _currentStacks = 0;
                    _currentRangeBonusPercent = 0f;
                    ApplyModifier();
                }
            }
        }

        private void ApplyModifier()
        {
            ModifierManager.Instance.RemoveModifier(RangeModifierId);

            if (_currentStacks > 0)
            {
                var modifier = new StatModifier
                {
                    Id = RangeModifierId,
                    Source = ModifierSource.Card,
                    Stat = SkillType.AttackRange,
                    Mode = ModifierMode.Percent,
                    Value = _currentRangeBonusPercent,
                    Permanent = false
                };
                ModifierManager.Instance.AddModifier(modifier);
            }
        }

        public override void OnUnequip(CardRuntimeState state)
        {
            base.OnUnequip(state);
            ModifierManager.Instance.RemoveModifier(RangeModifierId);
            _currentStacks = 0;
            _currentRangeBonusPercent = 0f;
            _stackTimer = 0f;
        }

        public override void OnUpgrade(CardRuntimeState state, int oldLevel, int newLevel)
        {
            base.OnUpgrade(state, oldLevel, newLevel);
            ApplyModifier();
        }

        CardEffectType ICardHUDProvider.EffectType => CardEffectType.OverkillConversion;

        public CardHUDData GetHUDData()
        {
            if (_currentStacks <= 0) return new CardHUDData(null, string.Empty);
            return new CardHUDData(GetCardIcon(), $"s{_currentStacks}");
        }
    }
}