using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDefenseSurvival.Laboratory
{
    [Serializable]
    public struct LabSlotViewData
    {
        public int SlotIndex;
        public bool IsUnlocked;
        public bool IsResearching;
        public bool IsReady;
        public long GemCost;
        public Sprite SkillIcon;
        public string SkillName;
        public int CurrentLevel;
        public int TargetLevel;
        public float Progress;
        public TimeSpan Remaining;
    }

    public class LabSlotUI : MonoBehaviour
    {
        [SerializeField] private GameObject _lockedStateGroup;
        [SerializeField] private Image _lockIcon;
        [SerializeField] private TextMeshProUGUI _slotTitleText;
        [SerializeField] private Button _unlockButton;
        [SerializeField] private TextMeshProUGUI _gemCostText;

        [SerializeField] private GameObject _emptyStateGroup;
        [SerializeField] private TextMeshProUGUI _emptyText;

        [SerializeField] private GameObject _activeStateGroup;
        [SerializeField] private Image _skillIcon;
        [SerializeField] private TextMeshProUGUI _skillNameAndLevelText;
        [SerializeField] private Slider _progressSlider;
        [SerializeField] private TextMeshProUGUI _countdownText;
        [SerializeField] private Button _claimButton;
        [SerializeField] private TextMeshProUGUI _progressPercentText;

        public int SlotIndex { get; private set; }
        public bool IsResearching { get; private set; }
        public bool IsReady { get; private set; }

        public event Action<int> UnlockRequested;
        public event Action<int> ClaimRequested;

        private void Awake()
        {
            ResolveReferences();
            EnsureProgressPercentText();
            ApplyVisualTheme();
            if (_unlockButton != null)
                _unlockButton.onClick.AddListener(OnUnlockClicked);
            if (_claimButton != null)
                _claimButton.onClick.AddListener(OnClaimClicked);
        }

        private void OnDestroy()
        {
            if (_unlockButton != null)
                _unlockButton.onClick.RemoveListener(OnUnlockClicked);
            if (_claimButton != null)
                _claimButton.onClick.RemoveListener(OnClaimClicked);
        }

        private void ResolveReferences()
        {
            if (_lockedStateGroup == null) _lockedStateGroup = transform.Find("LockedStateGroup")?.gameObject;
            if (_lockIcon == null) _lockIcon = transform.Find("LockedStateGroup/LockIcon")?.GetComponent<Image>();
            if (_slotTitleText == null) _slotTitleText = transform.Find("LockedStateGroup/SlotTitleText")?.GetComponent<TextMeshProUGUI>();
            if (_unlockButton == null) _unlockButton = transform.Find("LockedStateGroup/UnlockButton")?.GetComponent<Button>();
            if (_gemCostText == null) _gemCostText = transform.Find("LockedStateGroup/UnlockButton/GemCostText")?.GetComponent<TextMeshProUGUI>();
            if (_emptyStateGroup == null) _emptyStateGroup = transform.Find("EmptyStateGroup")?.gameObject;
            if (_emptyText == null) _emptyText = transform.Find("EmptyStateGroup/EmptyText")?.GetComponent<TextMeshProUGUI>();
            if (_activeStateGroup == null) _activeStateGroup = transform.Find("ActiveStateGroup")?.gameObject;
            if (_skillIcon == null) _skillIcon = transform.Find("ActiveStateGroup/SkillIcon")?.GetComponent<Image>();
            if (_skillNameAndLevelText == null) _skillNameAndLevelText = transform.Find("ActiveStateGroup/SkillNameAndLevelText")?.GetComponent<TextMeshProUGUI>();
            if (_progressSlider == null) _progressSlider = transform.Find("ActiveStateGroup/ProgressSlider")?.GetComponent<Slider>();
            if (_countdownText == null) _countdownText = transform.Find("ActiveStateGroup/CountdownText")?.GetComponent<TextMeshProUGUI>();
            if (_claimButton == null) _claimButton = transform.Find("ActiveStateGroup/ClaimButton")?.GetComponent<Button>();
            if (_progressPercentText == null) _progressPercentText = transform.Find("ActiveStateGroup/ProgressSlider/ProgressPercentText")?.GetComponent<TextMeshProUGUI>();
        }

        public void Bind(LabSlotViewData data)
        {
            SlotIndex = data.SlotIndex;
            IsResearching = data.IsResearching;
            IsReady = data.IsReady;

            if (_lockedStateGroup != null)
                _lockedStateGroup.SetActive(!data.IsUnlocked);
            if (_emptyStateGroup != null)
                _emptyStateGroup.SetActive(data.IsUnlocked && !data.IsResearching);
            if (_activeStateGroup != null)
                _activeStateGroup.SetActive(data.IsUnlocked && data.IsResearching);

            if (_slotTitleText != null)
                _slotTitleText.text = $"SLOT {data.SlotIndex + 1}";
            if (_gemCostText != null)
                _gemCostText.text = $"{data.GemCost} Gem";

            if (_emptyText != null)
                _emptyText.text = "Slot Kosong - Pilih Skill/Kartu untuk Ditingkatkan";

            if (_skillIcon != null)
            {
                _skillIcon.sprite = data.SkillIcon;
                _skillIcon.gameObject.SetActive(data.SkillIcon != null);
            }
            if (_skillNameAndLevelText != null)
                _skillNameAndLevelText.text = $"{data.SkillName} (Lv. {data.CurrentLevel} -> Lv. {data.TargetLevel})";
            if (_progressSlider != null)
            {
                _progressSlider.interactable = false;
                _progressSlider.minValue = 0f;
                _progressSlider.maxValue = 1f;
                _progressSlider.value = Mathf.Clamp01(data.Progress);
                SetProgress(data.Progress);
            }
            if (_claimButton != null)
                _claimButton.gameObject.SetActive(data.IsReady);
            if (_countdownText != null)
                SetCountdown(data.Remaining, data.IsReady);
        }

        public void SetCountdown(TimeSpan remaining, bool ready)
        {
            if (_countdownText == null) return;
            if (ready || remaining <= TimeSpan.Zero)
            {
                _countdownText.text = "Selesai!";
                if (_claimButton != null)
                    _claimButton.gameObject.SetActive(true);
                return;
            }

            long totalSeconds = (long)Math.Max(0, remaining.TotalSeconds);
            long hours = totalSeconds / 3600;
            long minutes = totalSeconds % 3600 / 60;
            long seconds = totalSeconds % 60;
            _countdownText.text = $"{hours:00}j {minutes:00}m {seconds:00}d";
        }

        public void SetProgress(float progress)
        {
            float normalized = Mathf.Clamp01(progress);
            if (_progressSlider != null)
                _progressSlider.value = normalized;
            if (_progressPercentText != null)
                _progressPercentText.text = FormatProgressPercent(normalized);
        }

        public static string FormatProgressPercent(float progress)
        {
            return $"{Mathf.RoundToInt(Mathf.Clamp01(progress) * 100f)}%";
        }

        public void ApplyVisualTheme()
        {
            if (TryGetComponent<Image>(out var root))
                root.color = new Color32(34, 48, 75, 255);

            if (TryGetComponent<RectTransform>(out var rootRect))
                rootRect.sizeDelta = new Vector2(600f, 154f);

            if (_lockedStateGroup != null)
                StyleStateImage(_lockedStateGroup, new Color32(50, 55, 74, 255));
            if (_emptyStateGroup != null)
                StyleStateImage(_emptyStateGroup, new Color32(25, 48, 76, 255));
            if (_activeStateGroup != null)
                StyleStateImage(_activeStateGroup, new Color32(29, 62, 96, 255));

            if (_skillIcon != null)
            {
                _skillIcon.preserveAspect = true;
                _skillIcon.color = Color.white;
            }
            if (_progressSlider != null)
            {
                if (_progressSlider.TryGetComponent<Image>(out var sliderImage))
                    sliderImage.color = new Color32(10, 24, 42, 255);
                Image fillImage = _progressSlider.fillRect != null
                    ? _progressSlider.fillRect.GetComponent<Image>()
                    : null;
                if (fillImage != null)
                    fillImage.color = new Color32(69, 190, 255, 255);
            }
            if (_claimButton != null)
                _claimButton.GetComponent<Image>().color = new Color32(80, 210, 120, 255);
            if (_unlockButton != null)
                _unlockButton.GetComponent<Image>().color = new Color32(54, 112, 180, 255);
        }

        private static void StyleStateImage(GameObject state, Color color)
        {
            if (state.TryGetComponent<Image>(out var image))
                image.color = color;
        }

        private void EnsureProgressPercentText()
        {
            if (_progressPercentText != null || _progressSlider == null) return;

            var go = new GameObject("ProgressPercentText", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(_progressSlider.transform, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            _progressPercentText = go.GetComponent<TextMeshProUGUI>();
            _progressPercentText.text = "0%";
            _progressPercentText.fontSize = 14f;
            _progressPercentText.alignment = TextAlignmentOptions.Center;
            _progressPercentText.color = Color.white;
        }

        public void SetUnlockInteractable(bool interactable)
        {
            if (_unlockButton != null)
                _unlockButton.interactable = interactable;
        }

        private void OnUnlockClicked() => UnlockRequested?.Invoke(SlotIndex);
        private void OnClaimClicked() => ClaimRequested?.Invoke(SlotIndex);
    }
}
