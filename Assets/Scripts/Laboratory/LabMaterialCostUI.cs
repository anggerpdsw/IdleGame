using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDefenseSurvival.Laboratory
{
    public class LabMaterialCostUI : MonoBehaviour
    {
        [SerializeField] private Image _iconImage;
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _quantityText;

        private void Awake()
        {
            if (_iconImage == null) _iconImage = transform.Find("IconImage")?.GetComponent<Image>();
            if (_nameText == null) _nameText = transform.Find("NameText")?.GetComponent<TextMeshProUGUI>();
            if (_quantityText == null) _quantityText = transform.Find("QuantityText")?.GetComponent<TextMeshProUGUI>();
            ApplyVisualTheme();
        }

        public void ApplyVisualTheme()
        {
            if (TryGetComponent<Image>(out var root))
                root.color = new Color32(30, 50, 78, 255);
            if (_iconImage != null)
                _iconImage.preserveAspect = true;
            if (_nameText != null)
            {
                _nameText.fontSize = 16f;
                _nameText.color = new Color32(210, 230, 255, 255);
            }
            if (_quantityText != null)
                _quantityText.fontSize = 18f;
        }

        public void Bind(string itemName, int owned, int needed, Sprite icon)
        {
            if (_iconImage != null)
            {
                _iconImage.sprite = icon;
                _iconImage.gameObject.SetActive(icon != null);
            }
            if (_nameText != null)
                _nameText.text = itemName;
            if (_quantityText != null)
            {
                _quantityText.text = $"{owned:N0} / {needed:N0}";
                _quantityText.color = owned >= needed
                    ? new Color32(80, 220, 120, 255)
                    : new Color32(240, 90, 90, 255);
            }
        }
    }
}
