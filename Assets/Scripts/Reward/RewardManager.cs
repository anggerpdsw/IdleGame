using System.Collections.Generic;
using UnityEngine;
using IdleDefenseSurvival.Economy;
using IdleDefenseSurvival.Data;
using IdleDefenseSurvival.Reward;
using System;

namespace IdleDefenseSurvival.Manager
{
    public class RewardManager : MonoBehaviour
    {
        public static RewardManager Instance { get; private set; }

        [SerializeField] private RewardPopup _popupPrefab;
        private RewardPopup _popupInstance;
        private Action _onClaim;
        private Func<bool> _applyMissionReward;
        private Action _rollbackMissionReward;
        private bool _pendingMissionTransaction;
        private readonly List<RewardData> _pendingRewards = new();
        private const string PopupPath = "Reward/PanelReward";

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            _popupPrefab = Resources.Load<RewardPopup>(PopupPath);
        }

        private void OnDestroy()
        {
            if (_popupInstance != null) Destroy(_popupInstance.gameObject);
            _popupInstance = null;
            ClearPendingClaim();
        }
        
        /// <summary>
        /// Show standard rewards (gold, gems, items, etc.)
        /// </summary>
        public void Show(List<RewardData> rewards, Action onClaimFinished = null)
        {
            if (!SetPendingClaim(rewards, onClaimFinished, null, null)) return;

            GetOrCreatePopup();
            _popupInstance.Show(rewards, ClaimRewards, CompleteClaim);
        }

        public void ShowMissionRewards(
            List<RewardData> rewards,
            Func<bool> applyMissionReward,
            Action rollbackMissionReward,
            Action onClaimFinished)
        {
            if (applyMissionReward == null)
            {
                Debug.LogError("[RewardManager] Mission reward display requires an apply callback.");
                return;
            }

            if (!SetPendingClaim(rewards, onClaimFinished, applyMissionReward, rollbackMissionReward))
                return;

            GetOrCreatePopup();
            _popupInstance.Show(rewards, ClaimRewards, CompleteClaim);
        }

        private RewardPopup GetOrCreatePopup()
        {
            // Destroy stale instance (parent changed across scene)
            if (_popupInstance != null)
            {
                if (_popupInstance.transform.parent != UIManager.Instance.PopupRoot)
                    Destroy(_popupInstance.gameObject);
                else
                    return _popupInstance;
            }

            _popupInstance = Instantiate(_popupPrefab, UIManager.Instance.PopupRoot, false);
            _popupInstance.transform.localScale = Vector3.one;
            _popupInstance.transform.localPosition = Vector3.zero;
            _popupInstance.transform.localRotation = Quaternion.identity;
            return _popupInstance;
        }

        /// <summary>
        /// Show card roll results with special animations for duplicates, upgrades, and pity cards
        /// </summary>
        public void Show(CardRollResult result, Action onClaimFinished = null)
        {
            // Convert CardRollResult to RewardData list for the popup
            var rewards = new List<RewardData>();

            foreach (var cardReward in result.Cards)
            {
                var cardData = CardDatabase.Instance.GetCard(cardReward.CardId);
                if (cardData == null) continue;

                var reward = new RewardData
                {
                    Type = RewardType.Item,
                    Id = cardReward.CardId,
                    Amount = cardReward.Quantity
                };

                rewards.Add(reward);
            }

            if (!SetPendingClaim(rewards, onClaimFinished, null, null)) return;
            GetOrCreatePopup();
            _popupInstance.ShowCardRollResult(result, rewards, ClaimRewards, CompleteClaim);
        }

        private bool SetPendingClaim(
            IEnumerable<RewardData> rewards,
            Action onClaimFinished,
            Func<bool> applyMissionReward,
            Action rollbackMissionReward)
        {
            if (rewards == null)
            {
                Debug.LogError("[RewardManager] Cannot show a null reward collection.");
                ClearPendingClaim();
                return false;
            }

            _pendingRewards.Clear();
            _pendingRewards.AddRange(rewards);
            _onClaim = onClaimFinished;
            _applyMissionReward = applyMissionReward;
            _rollbackMissionReward = rollbackMissionReward;
            _pendingMissionTransaction = applyMissionReward != null;
            return true;
        }

        private bool ClaimRewards()
        {
            if (_pendingMissionTransaction)
            {
                bool persisted = TryGrantRewardsAtomically(
                    _pendingRewards,
                    _applyMissionReward,
                    _rollbackMissionReward,
                    out bool applied);

                if (!applied)
                {
                    Debug.LogError("[RewardManager] Mission rewards were not applied; the mission remains claimable.");
                    ClearPendingClaim();
                    return false;
                }

                if (!persisted)
                {
                    Debug.LogError("[RewardManager] Mission rewards were applied in memory but the atomic save failed.");
                    SaveManager.Instance?.SaveAll();
                }
            }
            else if (!GrantCurrencyRewards(_pendingRewards))
            {
                Debug.LogError("[RewardManager] Currency reward claim did not complete.");
                ClearPendingClaim();
                return false;
            }

            _pendingRewards.Clear();
            return true;
        }

        private void CompleteClaim()
        {
            Action callback = _onClaim;
            ClearPendingClaim();
            callback?.Invoke();
        }

        private void ClearPendingClaim()
        {
            _onClaim = null;
            _applyMissionReward = null;
            _rollbackMissionReward = null;
            _pendingMissionTransaction = false;
            _pendingRewards.Clear();
        }

        /// <summary>
        /// Applies currency rewards as a single balance mutation.
        /// </summary>
        public static bool GrantCurrencyRewards(IEnumerable<RewardData> rewards)
        {
            if (!TryBuildCurrencyTotals(rewards, out Dictionary<CurrencyType, long> currencyTotals))
                return false;
            if (currencyTotals.Count == 0) return true;
            if (!CanGrantCurrencyTotals(currencyTotals, out EconomyManager economy))
                return false;

            foreach (var entry in currencyTotals)
                economy.AddCurrency(entry.Key, entry.Value, "Reward");

            return true;
        }

        /// <summary>
        /// Applies a non-currency mission mutation and its currency rewards, then saves
        /// one complete snapshot. The callback must leave no changes when it returns false.
        /// </summary>
        public static bool TryGrantRewardsAtomically(
            IEnumerable<RewardData> rewards,
            Func<bool> applyNonCurrencyReward,
            Action rollbackNonCurrencyReward,
            out bool applied)
        {
            applied = false;
            if (!TryBuildCurrencyTotals(rewards, out Dictionary<CurrencyType, long> currencyTotals))
                return false;

            var saveManager = SaveManager.Instance;
            if (saveManager == null)
            {
                Debug.LogError("[RewardManager] Cannot commit mission rewards: SaveManager is unavailable.");
                return false;
            }

            return saveManager.TryExecuteAtomicSaveTransaction(() =>
            {
                if (!CanGrantCurrencyTotals(currencyTotals, out EconomyManager economy))
                    return false;

                bool applyAttempted = false;
                bool rollbackAttempted = false;
                try
                {
                    if (applyNonCurrencyReward != null)
                    {
                        applyAttempted = true;
                        if (!applyNonCurrencyReward()) return false;
                    }

                    if (currencyTotals.Count > 0 &&
                        !economy.TryAddCurrencyBatch(currencyTotals, "MissionReward"))
                    {
                        if (applyAttempted)
                        {
                            rollbackAttempted = true;
                            rollbackNonCurrencyReward?.Invoke();
                        }
                        return false;
                    }

                    return true;
                }
                catch
                {
                    if (applyAttempted && !rollbackAttempted)
                        rollbackNonCurrencyReward?.Invoke();
                    throw;
                }
            }, out applied);
        }

        private static bool TryBuildCurrencyTotals(
            IEnumerable<RewardData> rewards,
            out Dictionary<CurrencyType, long> currencyTotals)
        {
            currencyTotals = new Dictionary<CurrencyType, long>();
            if (rewards == null)
            {
                Debug.LogError("[RewardManager] Cannot grant a null reward collection.");
                return false;
            }

            foreach (var reward in rewards)
            {
                if (reward == null || reward.Amount <= 0) continue;

                CurrencyType currencyType;
                switch (reward.Type)
                {
                    case RewardType.Gold:
                        currencyType = CurrencyType.Gold;
                        break;
                    case RewardType.Gem:
                        currencyType = CurrencyType.Gem;
                        break;
                    case RewardType.Meat:
                        currencyType = CurrencyType.Meat;
                        break;
                    default:
                        continue;
                }

                currencyTotals.TryGetValue(currencyType, out long total);
                if (reward.Amount > long.MaxValue - total)
                {
                    Debug.LogError($"[RewardManager] Currency reward total overflow for {currencyType}.");
                    return false;
                }

                currencyTotals[currencyType] = total + reward.Amount;
            }

            return true;
        }

        private static bool CanGrantCurrencyTotals(
            IReadOnlyDictionary<CurrencyType, long> currencyTotals,
            out EconomyManager economy)
        {
            economy = EconomyManager.Instance;
            if (currencyTotals.Count == 0) return true;
            if (economy == null)
            {
                Debug.LogError("[RewardManager] Cannot grant currency rewards: EconomyManager is unavailable.");
                return false;
            }

            foreach (var entry in currencyTotals)
            {
                long current = economy.GetCurrency(entry.Key);
                if (entry.Value < 0 || current < 0 || entry.Value > long.MaxValue - current)
                {
                    Debug.LogError($"[RewardManager] Currency reward would overflow {entry.Key}.");
                    return false;
                }
            }

            return true;
        }

        public void GiveEnemyReward(long goldReward, int expReward, string enemy)
        {
            if (goldReward > 0) {
                WaveManager.Instance.RecordGold(goldReward);
                EconomyManager.Instance.AddCurrency(CurrencyType.Gold, goldReward, $"From kill {enemy}");
            }

            // Add permanent account EXP reward
            if (expReward > 0) WaveManager.Instance.RecordExp(expReward);
            AccountManager.Instance.AddExp(expReward, LevelType.Level, $"From kill {enemy}");
        }


    }
}