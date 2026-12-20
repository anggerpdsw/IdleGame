using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDefenseSurvival.Laboratory
{
    public class LabCatalogItemUI : MonoBehaviour
    {
        [SerializeField] private Image _iconImage;
        [SerializeField] private TextMeshProUGUI _levelBadgeText;
        [SerializeField] private GameObject _inProgressOverlay;
        [SerializeField] private GameObject _selectedHighlight;
        [SerializeField] private Button _button;

        public LaboratoryTargetType TargetType { get; private set; }
        public string TargetId { get; private set; }

        private void Awake()
        {
            if (_iconImage == null) _iconImage = transform.Find("IconImage")?.GetComponent<Image>();
            if (_levelBadgeText == null) _levelBadgeText = transform.Find("LevelBadgeText")?.GetComponent<TextMeshProUGUI>();
            if (_inProgressOverlay == null) _inProgressOverlay = transform.Find("InProgressOverlay")?.gameObject;
            if (_selectedHighlight == null) _selectedHighlight = transform.Find("SelectedHighlight")?.gameObject;
            if (_button == null) _button = GetComponent<Button>();
            ApplyVisualTheme();
        }

        public void ApplyVisualTheme()
        {
            if (TryGetComponent<Image>(out var root))
            {
                root.color = GameColors.laboratoryCatalogBackground;
                root.raycastTarget = true;
            }
            if (_iconImage != null)
                _iconImage.preserveAspect = true;
            if (_levelBadgeText != null)
            {
                _levelBadgeText.color = GameColors.laboratoryLevelBadge;
                _levelBadgeText.fontSize = 18f;
            }
            if (_selectedHighlight != null)
            {
                if (_selectedHighlight.TryGetComponent<Image>(out var highlight))
                    highlight.color = GameColors.laboratorySelectionHighlight;
            }
        }

        public void Bind(LaboratoryTargetType type, string targetId, string levelText,
            Sprite icon, bool inProgress, bool selected, Action onSelected)
        {
            TargetType = type;
            TargetId = targetId;
            if (_iconImage != null)
            {
                _iconImage.sprite = icon;
                _iconImage.gameObject.SetActive(icon != null);
            }
            if (_levelBadgeText != null)
                _levelBadgeText.text = levelText;
            if (_inProgressOverlay != null)
                _inProgressOverlay.SetActive(inProgress);
            if (_selectedHighlight != null)
                _selectedHighlight.SetActive(selected);
            if (_button != null)
            {
                _button.onClick.RemoveAllListeners();
                if (onSelected != null)
                    _button.onClick.AddListener(() => onSelected());
            }
        }

        public void SetSelected(bool selected)
        {
            if (_selectedHighlight != null)
                _selectedHighlight.SetActive(selected);
        }
    }
}
