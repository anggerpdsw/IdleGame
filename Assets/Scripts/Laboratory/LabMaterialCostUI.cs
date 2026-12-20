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
                    ? GameColors.laboratoryCostAffordable
                    : GameColors.laboratoryCostUnaffordable;
            }
        }
    }
}
