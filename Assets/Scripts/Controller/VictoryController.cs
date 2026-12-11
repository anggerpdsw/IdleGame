
using System.Collections;
using IdleDefenseSurvival.Core;
using IdleDefenseSurvival.Data;
using IdleDefenseSurvival.Economy;
using IdleDefenseSurvival.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDefenseSurvival.Controller
{
    public class VictoryController : MonoBehaviour
    {
        private VictoryData _result;
        [SerializeField] private GameObject _panelnya;
        [SerializeField] private GameObject _defeat;
        [SerializeField] private RectTransform _totalReward;
        [SerializeField] private TextMeshProUGUI _tier;
        [SerializeField] private TextMeshProUGUI _wave;
        [SerializeField] private TextMeshProUGUI _goldEarned;
        [SerializeField] private TextMeshProUGUI _meatEarned;
        [SerializeField] private TextMeshProUGUI _bonusGold;
        [SerializeField] private TextMeshProUGUI _bonusMeat;
        [SerializeField] private TextMeshProUGUI _totalGold;
        [SerializeField] private TextMeshProUGUI _totalMeat;
        [SerializeField] private Button _close;
        [SerializeField] private Button _retry;
        [SerializeField] private TextMeshProUGUI _retryCountdown;

        [SerializeField] private Image _iconEnemy;
        [SerializeField] private TextMeshProUGUI _killedBy;

        private float _posBG;
        private float _speedBeforeCompletion = 1f;
        private Coroutine _retryCountdownRoutine;
        private bool _isRetrying;

        private const int VipRetryCountdownSeconds = 10;

        private void OnEnable()
        {
            WaveManager.OnRunCompleted += ShowPopup;
            if (_close != null) _close.onClick.AddListener(OnClaim);
            if (_retry != null) _retry.onClick.AddListener(OnRetry);
        }

        private void OnDisable()
        {
            WaveManager.OnRunCompleted -= ShowPopup;
            if (_close != null) _close.onClick.RemoveListener(OnClaim);
            if (_retry != null) _retry.onClick.RemoveListener(OnRetry);
            StopRetryCountdown();
        }

        private void ShowPopup(VictoryData result)
        {
            StopRetryCountdown();
            _isRetrying = false;
            if (_retry != null) _retry.interactable = true;
            _speedBeforeCompletion = GameSpeedController.GetCurrentSpeed();
            _result = result;
            Screen.sleepTimeout = SleepTimeout.SystemSetting;
            if (result.State == WaveState.Defeat) {
                _posBG = -271f;
                _defeat.SetActive(true);
                _iconEnemy.sprite = EnemyResources.GetEnemySprite(result.KilledBy);
                _killedBy.text = $"Killed by: {result.KilledBy}";
            }
            else
            {
                _posBG = -370f;
                _defeat.SetActive(false);
                _iconEnemy.gameObject.SetActive(false);
                _killedBy.gameObject.SetActive(false);
            }

            _totalReward.anchoredPosition = new Vector2(_totalReward.anchoredPosition.x, _posBG);
            _panelnya.SetActive(true);

            _tier.text = $"T {result.Tier}";
            _wave.text = $"W {result.HighestWave}";
            _goldEarned.text = result.GoldEarned.ToString();
            _meatEarned.text = result.MeatEarned.ToString();
            _bonusGold.text  = result.BonusGold.ToString();
            _bonusMeat.text  = result.BonusMeat.ToString();
            _totalGold.text  = result.TotalGold.ToString();
            _totalMeat.text  = result.TotalMeat.ToString();

            if (SaveManager.Instance == null)
            {
                Debug.LogError("[VictoryController] Cannot check VIP status because SaveManager is unavailable.");
                return;
            }

            if (!SaveManager.Instance.IsMaxSpeedEnabled()) return;
            if (_retryCountdown == null)
            {
                Debug.LogError("[VictoryController] VIP auto-retry requires a countdown text reference.");
                return;
            }

            _retryCountdownRoutine = StartCoroutine(AutoRetryCountdown());
        }
        
        public void OnClaim()
        {
            if (_isRetrying) return;
            StopRetryCountdown();
            EconomyManager.Instance.AddCurrency(CurrencyType.Gold, _result.BonusGold);
            EconomyManager.Instance.AddCurrency(CurrencyType.Meat, _result.BonusMeat);
            
            // SceneManager.LoadScene("MainMenu");
            SceneLoader.Instance.ReturnToMainMenuFromGame();
        }

        public void OnRetry()
        {
            if (_isRetrying) return;
            if (_result == null)
            {
                Debug.LogError("[VictoryController] Cannot retry before a run has completed.");
                return;
            }
            if (GameManager.Instance == null)
            {
                Debug.LogError("[VictoryController] Cannot retry because GameManager is unavailable.");
                return;
            }
            if (SceneLoader.Instance == null)
            {
                Debug.LogError("[VictoryController] Cannot retry because SceneLoader is unavailable.");
                return;
            }

            StopRetryCountdown();
            _isRetrying = true;
            if (_retry != null) _retry.interactable = false;
            GameSpeedController.ScheduleSpeedRestoreAfterRetry(_speedBeforeCompletion);
            GameManager.Instance.RestartGame(_result.Tier);
        }

        private IEnumerator AutoRetryCountdown()
        {
            for (int secondsRemaining = VipRetryCountdownSeconds; secondsRemaining > 0; secondsRemaining--)
            {
                _retryCountdown.text = $"{secondsRemaining}s";
                yield return new WaitForSecondsRealtime(1f);
            }

            _retryCountdownRoutine = null;
            OnRetry();
        }

        private void StopRetryCountdown()
        {
            if (_retryCountdownRoutine != null)
            {
                StopCoroutine(_retryCountdownRoutine);
                _retryCountdownRoutine = null;
            }

            if (_retryCountdown != null) _retryCountdown.text = string.Empty;
        }
    }
    
}