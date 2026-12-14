using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using IdleDefenseSurvival.Card;
using IdleDefenseSurvival.Core;
using IdleDefenseSurvival.Data;
using IdleDefenseSurvival.Economy;
using IdleDefenseSurvival.Inventory;
using IdleDefenseSurvival.Items;
using IdleDefenseSurvival.Manager;
using IdleDefenseSurvival.Stats;

namespace IdleDefenseSurvival.Laboratory
{
    public class LaboratoryUIController : MonoBehaviour
    {
        [SerializeField] private Button _backButton;

        [SerializeField] private Transform _leftSlotsSection;
        [SerializeField] private LabSlotUI _labSlotCardPrefab;
        [SerializeField] private RectTransform _catalogContent;
        [SerializeField] private LabCatalogItemUI _labItemCardPrefab;

        [SerializeField] private Button _filterAllButton;
        [SerializeField] private Button _filterSkillButton;
        [SerializeField] private Button _filterCardButton;
        [SerializeField] private Image _selectedSkillIcon;
        [SerializeField] private TextMeshProUGUI _selectedSkillNameText;
        [SerializeField] private TextMeshProUGUI _levelComparisonText;
        [SerializeField] private TextMeshProUGUI _effectBonusPreviewText;
        [SerializeField] private TextMeshProUGUI _durationInfoText;
        [SerializeField] private TextMeshProUGUI _coinCostText;
        [SerializeField] private TextMeshProUGUI _meatCostText;
        [SerializeField] private Transform _dynamicMaterialContainer;
        [SerializeField] private LabMaterialCostUI _materialCostSlotPrefab;
        [SerializeField] private Button _upgradeButton;
        [SerializeField] private TextMeshProUGUI _warningStatusText;

        private readonly List<LabSlotUI> _slotViews = new();
        private readonly List<LabCatalogItemUI> _catalogViews = new();
        private LaboratoryTargetType _filter = LaboratoryTargetType.Skill;
        private bool _showAllFilter;
        private bool _isRefreshingCatalog;
        private bool _isRefreshingAll;
        private bool _isActionPending;
        private string _catalogSignature;
        private LaboratoryTargetType _selectionType = LaboratoryTargetType.Skill;
        private string _selectedTargetId;
        private float _countdownTimer;

        private static void EnsureInputSystemEventSystem()
        {
            EventSystem[] eventSystems =
                FindObjectsByType<EventSystem>(FindObjectsSortMode.None);

            if (eventSystems.Length > 0)
            {
                EventSystem eventSystem = eventSystems[0];
                for (int i = 1; i < eventSystems.Length; i++)
                {
                    if (eventSystems[i] != null)
                        Destroy(eventSystems[i].gameObject);
                }

                if (                    eventSystem.TryGetComponent<StandaloneInputModule>(out var legacyModule))
                    Destroy(legacyModule);

                if (eventSystem.GetComponent<InputSystemUIInputModule>() == null)
                    eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
            }

            AudioListener[] listeners =
                FindObjectsByType<AudioListener>(FindObjectsSortMode.None);
            for (int i = 1; i < listeners.Length; i++)
            {
                if (listeners[i] != null)
                    listeners[i].enabled = false;
            }
        }

        private void Awake()
        {
            ResolveGeneratedReferences();
            if (!HasSceneHierarchy())
            {
                enabled = false;
                return;
            }
            EnsureInputSystemEventSystem();
            ApplyLaboratoryVisualTheme();
            EnsureSlotViews();
            if (_backButton != null) _backButton.onClick.AddListener(OnBackClicked);
            if (_filterAllButton != null)
                _filterAllButton.onClick.AddListener(() => RefreshCatalogAll());
            if (_filterSkillButton != null)
                _filterSkillButton.onClick.AddListener(() =>
                {
                    if (!_showAllFilter && _filter == LaboratoryTargetType.Skill)
                        return;
                    _showAllFilter = false;
                    RefreshCatalog(LaboratoryTargetType.Skill);
                });
            if (_filterCardButton != null)
                _filterCardButton.onClick.AddListener(() =>
                {
                    if (!_showAllFilter && _filter == LaboratoryTargetType.Card)
                        return;
                    _showAllFilter = false;
                    RefreshCatalog(LaboratoryTargetType.Card);
                });
            if (_upgradeButton != null)
                _upgradeButton.onClick.AddListener(OnUpgradeClicked);
        }

        private bool HasSceneHierarchy()
        {
            return _leftSlotsSection != null && _catalogContent != null;
        }

        public static bool ShouldOwnLaboratoryPanel(
            bool hasSlotsSection,
            bool hasCatalogContent)
        {
            return hasSlotsSection && hasCatalogContent;
        }

        private void ResolveGeneratedReferences()
        {
            if (_leftSlotsSection == null) _leftSlotsSection = transform.Find("MainContentContainer/Left_SlotsSection");
            if (_catalogContent == null)
                _catalogContent = transform.Find("MainContentContainer/Right_CatalogAndDetailSection/CatalogSection/CatalogScrollView/Viewport/Content") as RectTransform;
            if (_filterAllButton == null) _filterAllButton = transform.Find("MainContentContainer/Right_CatalogAndDetailSection/CatalogSection/FilterTabGroup/Semua")?.GetComponent<Button>();
            if (_filterSkillButton == null) _filterSkillButton = transform.Find("MainContentContainer/Right_CatalogAndDetailSection/CatalogSection/FilterTabGroup/Skill")?.GetComponent<Button>();
            if (_filterCardButton == null) _filterCardButton = transform.Find("MainContentContainer/Right_CatalogAndDetailSection/CatalogSection/FilterTabGroup/Kartu")?.GetComponent<Button>();
            if (_selectedSkillIcon == null) _selectedSkillIcon = transform.Find("MainContentContainer/Right_CatalogAndDetailSection/UpgradeDetailPanel/HeaderInfo/SelectedSkillIcon")?.GetComponent<Image>();
            if (_selectedSkillNameText == null) _selectedSkillNameText = transform.Find("MainContentContainer/Right_CatalogAndDetailSection/UpgradeDetailPanel/HeaderInfo/SelectedSkillNameText")?.GetComponent<TextMeshProUGUI>();
            if (_levelComparisonText == null) _levelComparisonText = transform.Find("MainContentContainer/Right_CatalogAndDetailSection/UpgradeDetailPanel/HeaderInfo/LevelComparisonText")?.GetComponent<TextMeshProUGUI>();
            if (_effectBonusPreviewText == null) _effectBonusPreviewText = transform.Find("MainContentContainer/Right_CatalogAndDetailSection/UpgradeDetailPanel/HeaderInfo/EffectBonusPreviewText")?.GetComponent<TextMeshProUGUI>();
            if (_durationInfoText == null) _durationInfoText = transform.Find("MainContentContainer/Right_CatalogAndDetailSection/UpgradeDetailPanel/RequirementsContainer/DurationInfoText")?.GetComponent<TextMeshProUGUI>();
            if (_coinCostText == null) _coinCostText = transform.Find("MainContentContainer/Right_CatalogAndDetailSection/UpgradeDetailPanel/RequirementsContainer/CostListHorizontalGroup/CoinCostSlot/QuantityText")?.GetComponent<TextMeshProUGUI>();
            if (_meatCostText == null) _meatCostText = transform.Find("MainContentContainer/Right_CatalogAndDetailSection/UpgradeDetailPanel/RequirementsContainer/CostListHorizontalGroup/MeatCostSlot/QuantityText")?.GetComponent<TextMeshProUGUI>();
            if (_dynamicMaterialContainer == null) _dynamicMaterialContainer = transform.Find("MainContentContainer/Right_CatalogAndDetailSection/UpgradeDetailPanel/RequirementsContainer/CostListHorizontalGroup/DynamicMaterialContainer");
            if (_upgradeButton == null) _upgradeButton = transform.Find("MainContentContainer/Right_CatalogAndDetailSection/UpgradeDetailPanel/ActionFooter/UpgradeButton")?.GetComponent<Button>();
            if (_warningStatusText == null) _warningStatusText = transform.Find("MainContentContainer/Right_CatalogAndDetailSection/UpgradeDetailPanel/ActionFooter/WarningStatusText")?.GetComponent<TextMeshProUGUI>();
        }

        private void OnEnable()
        {
            LaboratoryManager manager = LaboratoryManager.Instance;
            if (manager != null)
            {
                manager.OnLaboratoryUpdated -= RefreshAll;
                manager.OnLaboratoryUpdated += RefreshAll;
            }
            EconomyManager economy = EconomyManager.Instance;
            if (economy != null)
            {
                economy.OnCurrencyChanged.RemoveListener(OnCurrencyChanged);
                economy.OnCurrencyChanged.AddListener(OnCurrencyChanged);
            }
            if (InventoryService.Instance != null)
            {
                InventoryService.Instance.OnInventoryChanged -= OnInventoryChanged;
                InventoryService.Instance.OnInventoryChanged += OnInventoryChanged;
            }
            RefreshAll();
        }

        private void OnDisable()
        {
            LaboratoryManager manager = LaboratoryManager.Instance;
            if (manager != null)
                manager.OnLaboratoryUpdated -= RefreshAll;
            EconomyManager.Instance?.OnCurrencyChanged.RemoveListener(OnCurrencyChanged);
            if (InventoryService.Instance != null)
                InventoryService.Instance.OnInventoryChanged -= OnInventoryChanged;
        }

        private void OnDestroy()
        {
            if (_backButton != null) _backButton.onClick.RemoveListener(OnBackClicked);
        }

        private void Update()
        {
            _countdownTimer -= Time.unscaledDeltaTime;
            if (_countdownTimer > 0f) return;
            _countdownTimer = 1f;
            UpdateActiveSlotCountdowns();
        }

        private void EnsureSlotViews()
        {
            if (_leftSlotsSection == null || _labSlotCardPrefab == null) return;
            for (int i = _slotViews.Count; i < LaboratoryManager.MaxSlots; i++)
            {
                LabSlotUI slot = Instantiate(_labSlotCardPrefab, _leftSlotsSection);
                slot.gameObject.SetActive(true);
                slot.name = $"LabSlotCard_{i + 1}";
                slot.ApplyVisualTheme();
                slot.UnlockRequested += OnUnlockSlot;
                slot.ClaimRequested += OnClaimSlot;
                _slotViews.Add(slot);
            }
        }

        private void RefreshAll()
        {
            if (_isRefreshingAll)
                return;
            _isRefreshingAll = true;
            try
            {
            RefreshSlots();
            RefreshCatalog(_filter);
            RefreshDetail();
            }
            finally
            {
                _isRefreshingAll = false;
            }
        }

        private void RefreshSlots()
        {
            LaboratoryManager manager = LaboratoryManager.Instance;
            if (manager == null) return;
            EnsureSlotViews();
            for (int i = 0; i < _slotViews.Count; i++)
            {
                LabSlotUI view = _slotViews[i];
                LaboratoryResearchSaveData research = manager.GetResearch(i);
                bool unlocked = manager.IsSlotUnlocked(i);
                bool researching = research != null;
                bool ready = researching
                    && research.endTimeTicks <= DateTime.UtcNow.Ticks;
                TimeSpan remaining = TimeSpan.Zero;
                if (researching)
                {
                    long ticks = research.endTimeTicks - DateTime.UtcNow.Ticks;
                    remaining = ticks > 0 ? TimeSpan.FromTicks(ticks) : TimeSpan.Zero;
                }

                string targetName = research?.targetId ?? "";
                Sprite icon = null;
                int current = 0;
                int target = 0;
                if (researching)
                {
                    if (research.targetType == LaboratoryTargetType.Card)
                    {
                        CardData card = CardDatabase.Instance?.GetCard(research.targetId);
                        targetName = card?.Name ?? research.targetId;
                        icon = CardResources.GetIcon(research.targetId);
                    }
                    else if (Enum.TryParse(research.targetId, true, out SkillType skill))
                    {
                        targetName = skill.GetSkillDisplayName();
                    }
                    current = Math.Max(0, research.targetLevel - 1);
                    target = research.targetLevel;
                }

                float progress = 0f;
                if (researching)
                {
                    long duration = Math.Max(1, research.endTimeTicks - research.startTimeTicks);
                    long elapsed = Math.Max(0, DateTime.UtcNow.Ticks - research.startTimeTicks);
                    progress = Mathf.Clamp01((float)elapsed / duration);
                }

                view.Bind(new LabSlotViewData
                {
                    SlotIndex = i,
                    IsUnlocked = unlocked,
                    IsResearching = researching,
                    IsReady = ready,
                    GemCost = manager.GetSlotUnlockCost(i),
                    SkillIcon = icon,
                    SkillName = targetName,
                    CurrentLevel = current,
                    TargetLevel = target,
                    Progress = progress,
                    Remaining = remaining
                });
                view.SetUnlockInteractable(EconomyManager.Instance?.Gem >= manager.GetSlotUnlockCost(i));
            }
        }

        private void UpdateActiveSlotCountdowns()
        {
            LaboratoryManager manager = LaboratoryManager.Instance;
            if (manager == null) return;
            for (int i = 0; i < _slotViews.Count; i++)
            {
                LabSlotUI view = _slotViews[i];
                if (!view.IsResearching) continue;
                LaboratoryResearchSaveData research = manager.GetResearch(i);
                if (research == null) continue;
                bool ready = research.endTimeTicks <= DateTime.UtcNow.Ticks;
                long ticks = research.endTimeTicks - DateTime.UtcNow.Ticks;
                TimeSpan remaining = ticks > 0 ? TimeSpan.FromTicks(ticks) : TimeSpan.Zero;
                view.SetCountdown(remaining, ready);

                long duration = Math.Max(1, research.endTimeTicks - research.startTimeTicks);
                long elapsed = Math.Max(0, DateTime.UtcNow.Ticks - research.startTimeTicks);
                Slider slider = view.GetComponentInChildren<Slider>(true);
                if (slider != null)
                {
                    float progress = Mathf.Clamp01((float)elapsed / duration);
                    slider.value = progress;
                    view.SetProgress(progress);
                }
            }
        }

        private string BuildCatalogSignature(
            LaboratoryManager manager,
            LaboratoryTargetType filter)
        {
            System.Text.StringBuilder signature =
                new System.Text.StringBuilder(2048);
            signature.Append(_showAllFilter ? "A|" : $"{filter}|");

            if (ShouldIncludeCatalogType(_showAllFilter, filter, LaboratoryTargetType.Skill))
            {
                foreach (SkillType skill in Enum.GetValues(typeof(SkillType)))
                {
                    if (skill == SkillType.None) continue;
                    string id = skill.ToString();
                    signature.Append(id)
                        .Append(':')
                        .Append(manager.GetSkillLevel(id))
                        .Append(':')
                        .Append(manager.IsTargetInProgress(LaboratoryTargetType.Skill, id)
                            ? "1;"
                            : "0;");
                }
            }

            if (ShouldIncludeCatalogType(_showAllFilter, filter, LaboratoryTargetType.Card)
                && CardInventory.Instance != null)
            {
                foreach (var owned in CardInventory.Instance.AllOwned)
                {
                    signature.Append(owned.Key)
                        .Append(':')
                        .Append(owned.Value.Level)
                        .Append(':')
                        .Append(manager.GetCardLevel(owned.Key))
                        .Append(':')
                        .Append(manager.IsTargetInProgress(LaboratoryTargetType.Card, owned.Key)
                            ? "1;"
                            : "0;");
                }
            }

            return signature.ToString();
        }

        private void RefreshCatalog(LaboratoryTargetType filter)
        {
            if (_isRefreshingCatalog)
                return;

            LaboratoryManager manager = LaboratoryManager.Instance;
            if (manager == null || _catalogContent == null || _labItemCardPrefab == null)
                return;

            string signature = BuildCatalogSignature(manager, filter);
            if (string.Equals(_catalogSignature, signature, StringComparison.Ordinal))
                return;
            _catalogSignature = signature;

            _isRefreshingCatalog = true;
            try
            {
                _filter = filter;

                foreach (Transform child in _catalogContent)
                    Destroy(child.gameObject);
                _catalogViews.Clear();

                if (ShouldIncludeCatalogType(_showAllFilter, filter, LaboratoryTargetType.Skill))
                {
                    foreach (SkillType skill in Enum.GetValues(typeof(SkillType)))
                    {
                        if (skill == SkillType.None) continue;
                        string id = skill.ToString();
                        LaboratoryRecipe recipe = manager.GetRecipe(LaboratoryTargetType.Skill, id);
                        int level = manager.GetSkillLevel(id);
                        bool max = level >= recipe.maxLabLevel;
                        LabCatalogItemUI item = Instantiate(_labItemCardPrefab, _catalogContent);
                        item.gameObject.SetActive(true);
                        item.name = $"LabItem_Skill_{id}";
                        item.Bind(LaboratoryTargetType.Skill, id,
                            max ? "MAX" : $"Lv. {level}/{recipe.maxLabLevel}",
                            null,
                            manager.IsTargetInProgress(LaboratoryTargetType.Skill, id),
                            _selectionType == LaboratoryTargetType.Skill
                                && string.Equals(_selectedTargetId, id, StringComparison.OrdinalIgnoreCase),
                            () => SelectItem(LaboratoryTargetType.Skill, id));
                        _catalogViews.Add(item);
                    }
                }

                if (ShouldIncludeCatalogType(_showAllFilter, filter, LaboratoryTargetType.Card))
                {
                    if (CardInventory.Instance == null) return;
                    foreach (var owned in CardInventory.Instance.AllOwned)
                    {
                        CardData card = CardDatabase.Instance?.GetCard(owned.Key);
                        if (card == null) continue;
                        LaboratoryRecipe recipe = manager.GetRecipe(LaboratoryTargetType.Card, owned.Key);
                        int level = manager.GetCardLevel(owned.Key);
                        int baseCardLevel = owned.Value.Level;
                        int effectiveLevel = Math.Max(1, baseCardLevel) + level;
                        int effectiveMaxLevel = Math.Max(1, baseCardLevel)
                            + recipe.maxLabLevel;
                        LabCatalogItemUI item = Instantiate(_labItemCardPrefab, _catalogContent);
                        item.gameObject.SetActive(true);
                        item.name = $"LabItem_Card_{owned.Key}";
                        item.Bind(LaboratoryTargetType.Card, owned.Key,
                            level >= recipe.maxLabLevel
                                ? "Efek Lv. MAX"
                                : $"Efek Lv. {effectiveLevel}/{effectiveMaxLevel}",
                            CardResources.GetIcon(owned.Key),
                            manager.IsTargetInProgress(LaboratoryTargetType.Card, owned.Key),
                            _selectionType == LaboratoryTargetType.Card
                                && string.Equals(_selectedTargetId, owned.Key, StringComparison.OrdinalIgnoreCase),
                            () => SelectItem(LaboratoryTargetType.Card, owned.Key));
                        _catalogViews.Add(item);
                    }
                }
            }
            finally
            {
                _isRefreshingCatalog = false;
            }
        }

        private void RefreshCatalogAll()
        {
            if (_showAllFilter)
                return;
            _showAllFilter = true;
            _filter = LaboratoryTargetType.Skill;
            RefreshCatalog(LaboratoryTargetType.Skill);
        }

        public static bool ShouldIncludeCatalogType(
            bool showAll,
            LaboratoryTargetType filter,
            LaboratoryTargetType itemType)
        {
            return showAll || filter == itemType;
        }

        private void SelectItem(LaboratoryTargetType type, string targetId)
        {
            _selectionType = type;
            _selectedTargetId = targetId;
            foreach (LabCatalogItemUI item in _catalogViews)
                item.SetSelected(item.TargetType == type
                    && string.Equals(item.TargetId, targetId, StringComparison.OrdinalIgnoreCase));
            RefreshDetail();
        }

        private void RefreshDetail()
        {
            LaboratoryManager manager = LaboratoryManager.Instance;
            if (manager == null || string.IsNullOrEmpty(_selectedTargetId))
            {
                if (_upgradeButton != null) _upgradeButton.interactable = false;
                if (_warningStatusText != null) _warningStatusText.text = "Pilih Skill atau Kartu";
                return;
            }

            LaboratoryRecipe recipe = manager.GetRecipe(_selectionType, _selectedTargetId);
            int current = _selectionType == LaboratoryTargetType.Skill
                ? manager.GetSkillLevel(_selectedTargetId)
                : manager.GetCardLevel(_selectedTargetId);
            int targetLevel = current + 1;
            bool max = current >= recipe.maxLabLevel;

            string name = _selectedTargetId;
            Sprite icon = null;
            if (_selectionType == LaboratoryTargetType.Skill
                && Enum.TryParse(_selectedTargetId, true, out SkillType skill))
                name = skill.GetSkillDisplayName();
            if (_selectionType == LaboratoryTargetType.Card)
            {
                CardData card = CardDatabase.Instance?.GetCard(_selectedTargetId);
                name = card?.Name ?? _selectedTargetId;
                icon = CardResources.GetIcon(_selectedTargetId);
            }

            if (_selectedSkillNameText != null)
                _selectedSkillNameText.text = name;
            if (_selectedSkillIcon != null)
            {
                _selectedSkillIcon.sprite = icon;
                _selectedSkillIcon.gameObject.SetActive(icon != null);
            }
            if (_levelComparisonText != null)
            {
                if (_selectionType == LaboratoryTargetType.Card)
                {
                    CardData card = CardDatabase.Instance?.GetCard(_selectedTargetId);
                    OwnedCardData owned = CardInventory.Instance?.GetOwnedCard(_selectedTargetId);
                    int baseCardLevel = owned?.Level ?? 1;
                    int currentEffectiveLevel = Math.Max(1, baseCardLevel) + current;
                    int targetEffectiveLevel = Math.Max(1, baseCardLevel) + targetLevel;
                    _levelComparisonText.text = max
                        ? "EFEK LEVEL MAKSIMAL"
                        : $"Efek Lv. {currentEffectiveLevel} -> Efek Lv. {targetEffectiveLevel}";
                }
                else
                {
                    _levelComparisonText.text = max
                        ? "LEVEL MAKSIMAL"
                        : $"Riset Lv. {current} -> Riset Lv. {targetLevel}";
                }
            }
            if (_effectBonusPreviewText != null)
            {
                if (_selectionType == LaboratoryTargetType.Card)
                {
                    CardData card = CardDatabase.Instance?.GetCard(_selectedTargetId);
                    OwnedCardData owned = CardInventory.Instance?.GetOwnedCard(_selectedTargetId);
                    int baseCardLevel = owned?.Level ?? 1;
                    int currentEffectiveLevel = Math.Max(1, baseCardLevel) + current;
                    int targetEffectiveLevel = Math.Max(1, baseCardLevel) + targetLevel;
                    float currentEffect = card?.CalculateValue(currentEffectiveLevel) ?? 0f;
                    float nextEffect = card?.CalculateValue(targetEffectiveLevel) ?? 0f;
                    _effectBonusPreviewText.text = max
                        ? "Efek: Maksimal"
                        : $"Efek: {currentEffect:0.##} -> {nextEffect:0.##}";
                }
                else if (recipe.percentBonusPerLevel != 0)
                {
                    float currentBonus = recipe.percentBonusPerLevel * current;
                    float nextBonus = recipe.percentBonusPerLevel * targetLevel;
                    _effectBonusPreviewText.text = max
                        ? "Bonus: Maksimal"
                        : $"Bonus: +{currentBonus:0.##}% -> +{nextBonus:0.##}%";
                }
                else
                {
                    float currentBonus = recipe.flatBonusPerLevel * current;
                    float nextBonus = recipe.flatBonusPerLevel * targetLevel;
                    _effectBonusPreviewText.text = max
                        ? "Bonus: Maksimal"
                        : $"Bonus: +{currentBonus:0.##} -> +{nextBonus:0.##}";
                }
            }
            if (_durationInfoText != null)
                _durationInfoText.text = max
                    ? "Waktu Riset: -"
                    : $"Waktu Riset: {FormatDuration(recipe.GetDurationSeconds(targetLevel))}";

            RefreshCosts(recipe, targetLevel);
            string warning = GetUpgradeWarning(manager, recipe, targetLevel);
            if (_upgradeButton != null)
                _upgradeButton.interactable = string.IsNullOrEmpty(warning);
            if (_warningStatusText != null)
                _warningStatusText.text = warning;
        }

        private void RefreshCosts(LaboratoryRecipe recipe, int targetLevel)
        {
            EconomyManager economy = EconomyManager.Instance;
            InventoryService inventory = InventoryService.Instance;
            long coinOwned = economy?.GetCurrency(CurrencyType.Gold) ?? 0;
            long meatOwned = economy?.GetCurrency(CurrencyType.Meat) ?? 0;
            long coinNeeded = recipe.GetCoinCost(targetLevel);
            long meatNeeded = recipe.GetMeatCost(targetLevel);

            SetCostText(_coinCostText, coinOwned, coinNeeded);
            SetCostText(_meatCostText, meatOwned, meatNeeded);

            if (_dynamicMaterialContainer == null) return;
            foreach (Transform child in _dynamicMaterialContainer)
                Destroy(child.gameObject);
            if (_materialCostSlotPrefab == null) return;

            foreach (LaboratoryItemRequirement requirement in recipe.requiredItems ?? new List<LaboratoryItemRequirement>())
            {
                if (requirement == null || string.IsNullOrWhiteSpace(requirement.itemId)) continue;
                int owned = inventory?.GetTotalQuantity(requirement.itemId) ?? 0;
                int needed = recipe.GetItemQuantity(requirement, targetLevel);
                ItemData item = ItemDatabase.Instance?.GetItem(requirement.itemId);
                LabMaterialCostUI view = Instantiate(_materialCostSlotPrefab, _dynamicMaterialContainer);
                view.gameObject.SetActive(true);
                view.Bind(item?.Name ?? requirement.itemId, owned, needed,
                    item != null ? ItemResources.GetItemSource(item.IconKey) : null);
            }
        }

        private void SetCostText(TextMeshProUGUI text, long owned, long needed)
        {
            if (text == null) return;
            text.text = $"{owned:N0} / {needed:N0}";
            text.color = owned >= needed ? new Color32(80, 220, 120, 255) : new Color32(240, 90, 90, 255);
        }

        private string GetUpgradeWarning(LaboratoryManager manager, LaboratoryRecipe recipe, int targetLevel)
        {
            int current = _selectionType == LaboratoryTargetType.Skill
                ? manager.GetSkillLevel(_selectedTargetId)
                : manager.GetCardLevel(_selectedTargetId);
            if (current >= recipe.maxLabLevel) return "LEVEL MAKSIMAL";
            if (manager.IsTargetInProgress(_selectionType, _selectedTargetId)) return "Skill sedang diriset";
            bool hasEmptySlot = false;
            for (int i = 0; i < LaboratoryManager.MaxSlots; i++)
                if (manager.IsSlotUnlocked(i) && manager.GetResearch(i) == null)
                {
                    hasEmptySlot = true;
                    break;
                }
            if (!hasEmptySlot) return "Slot penuh";

            EconomyManager economy = EconomyManager.Instance;
            InventoryService inventory = InventoryService.Instance;
            if (economy == null || inventory == null) return "Sistem belum siap";
            if (!economy.HasEnoughCurrency(CurrencyType.Gold, recipe.GetCoinCost(targetLevel))) return "Coin tidak cukup";
            if (!economy.HasEnoughCurrency(CurrencyType.Meat, recipe.GetMeatCost(targetLevel))) return "Meat tidak cukup";
            foreach (LaboratoryItemRequirement requirement in recipe.requiredItems ?? new List<LaboratoryItemRequirement>())
                if (requirement != null
                    && !inventory.HasItem(requirement.itemId, recipe.GetItemQuantity(requirement, targetLevel)))
                    return "Bahan tidak cukup";
            return "";
        }

        private void OnUpgradeClicked()
        {
            if (_isActionPending) return;
            LaboratoryManager manager = LaboratoryManager.Instance;
            if (manager == null || string.IsNullOrEmpty(_selectedTargetId)) return;
            _isActionPending = true;
            if (_upgradeButton != null)
                _upgradeButton.interactable = false;
            for (int i = 0; i < LaboratoryManager.MaxSlots; i++)
            {
                if (manager.IsSlotUnlocked(i) && manager.GetResearch(i) == null)
                {
                    manager.TryStartResearch(i, _selectionType, _selectedTargetId);
                    _isActionPending = false;
                    RefreshDetail();
                    return;
                }
            }
            _isActionPending = false;
            RefreshDetail();
        }

        private void OnUnlockSlot(int slotIndex)
        {
            if (_isActionPending) return;
            _isActionPending = true;
            LaboratoryManager.Instance?.TryUnlockSlot(slotIndex);
            _isActionPending = false;
            RefreshAll();
        }

        private void OnClaimSlot(int slotIndex)
        {
            if (_isActionPending) return;
            _isActionPending = true;
            LaboratoryManager.Instance?.ClaimResearch(slotIndex);
            _isActionPending = false;
            RefreshAll();
        }

        private void OnBackClicked()
        {
            SceneLoader.Instance?.ReturnToMainMenuFromLaboratory();
        }

        private void OnCurrencyChanged(CurrencyType type, long oldAmount, long newAmount)
        {
            RefreshSlots();
            RefreshDetail();
        }

        private void OnInventoryChanged(InventoryChangedEventArgs args)
        {
            RefreshSlots();
            RefreshDetail();
        }

        private void ApplyLaboratoryVisualTheme()
        {
            Image background = transform.Find("BackgroundPanel")?.GetComponent<Image>();
            if (background != null) {
                background.color = new Color32(12, 31, 70, 255);
            }
            Transform mainContent = transform.Find("MainContentContainer");
            if (mainContent != null)
            {
                if (mainContent.TryGetComponent<Image>(out var mainImage))
                    mainImage.color = new Color32(8, 22, 48, 255);
            }

            Transform leftSection = transform.Find("MainContentContainer/Left_SlotsSection");
            if (leftSection != null)
            {
                if (leftSection.TryGetComponent<Image>(out var leftImage))
                    leftImage.color = new Color32(20, 48, 84, 255);
                if (leftSection.TryGetComponent<VerticalLayoutGroup>(out var leftLayout))
                {
                    leftLayout.padding = new RectOffset(14, 14, 12, 12);
                    leftLayout.spacing = 10f;
                }
            }

            Transform rightSection = transform.Find("MainContentContainer/Right_CatalogAndDetailSection");
            if (rightSection != null)
            {
                if (rightSection.TryGetComponent<VerticalLayoutGroup>(out var rightLayout))
                {
                    rightLayout.spacing = 12f;
                    rightLayout.padding = new RectOffset(0, 0, 0, 0);
                }
            }

            Transform catalog = transform.Find("MainContentContainer/Right_CatalogAndDetailSection/CatalogSection");
            if (catalog != null)
            {
                if (catalog.TryGetComponent<Image>(out var catalogImage))
                    catalogImage.color = new Color32(18, 43, 82, 255);
                if (catalog.TryGetComponent<VerticalLayoutGroup>(out var catalogLayout))
                    catalogLayout.spacing = 8f;
            }

            Transform catalogContent = transform.Find("MainContentContainer/Right_CatalogAndDetailSection/CatalogSection/CatalogScrollView/Viewport/Content");
            if (catalogContent != null)
            {
                if (catalogContent.TryGetComponent<GridLayoutGroup>(out var grid))
                {
                    grid.cellSize = new Vector2(118f, 138f);
                    grid.spacing = new Vector2(10f, 10f);
                    grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                    grid.constraintCount = 5;
                    grid.padding = new RectOffset(8, 8, 8, 8);
                }
            }

            Transform filterTabs = transform.Find("MainContentContainer/Right_CatalogAndDetailSection/CatalogSection/FilterTabGroup");
            if (filterTabs != null)
            {
                if (filterTabs.TryGetComponent<Image>(out var filterImage))
                    filterImage.color = new Color32(22, 54, 92, 255);
            }

            Transform detail = transform.Find("MainContentContainer/Right_CatalogAndDetailSection/UpgradeDetailPanel");
            if (detail != null)
            {
                if (detail.TryGetComponent<Image>(out var detailImage))
                    detailImage.color = new Color32(20, 45, 82, 255);
            }

            Transform upgradeButton = transform.Find("MainContentContainer/Right_CatalogAndDetailSection/UpgradeDetailPanel/ActionFooter/UpgradeButton");
            if (upgradeButton != null)
            {
                if (upgradeButton.TryGetComponent<Image>(out var buttonImage))
                    buttonImage.color = new Color32(66, 139, 214, 255);
            }

            Transform backButton = transform.Find("Back");
            if (backButton != null)
            {
                if (backButton.TryGetComponent<Image>(out var backImage))
                    backImage.color = new Color32(34, 78, 145, 255);
            }

            Transform title = transform.Find("Title");
            if (title != null)
            {
                if (title.TryGetComponent<TextMeshProUGUI>(out var titleText))
                {
                    titleText.color = Color.white;
                    titleText.fontSize = Mathf.Max(titleText.fontSize, 34f);
                }
            }
        }

        private static string FormatDuration(long seconds)
        {
            if (seconds < 0) seconds = 0;
            TimeSpan time = TimeSpan.FromSeconds(seconds);
            return $"{(int)time.TotalHours:00}j {time.Minutes:00}m {time.Seconds:00}d";
        }

        private static RectTransform CreateFallbackPanel(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            return go.GetComponent<RectTransform>();
        }

        private static TextMeshProUGUI CreateFallbackText(Transform parent, string name, string text,
            Vector2 size, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, float fontSize)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            TextMeshProUGUI label = go.GetComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = fontSize;
            label.alignment = TextAlignmentOptions.Center;
            label.color = Color.white;
            label.textWrappingMode = TextWrappingModes.Normal;
            return label;
        }

        private static Button CreateFallbackButton(Transform parent, string name, string text,
            Vector2 size, Vector2 anchorMin, Vector2 anchorMax, Vector2 position)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            go.GetComponent<Image>().color = new Color32(65, 110, 155, 255);
            CreateFallbackText(go.transform, "Text", text,
                size, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 22);
            return go.GetComponent<Button>();
        }

        private static void StretchFallback(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private LabSlotUI CreateFallbackSlotPrefab()
        {
            var root = new GameObject("LabSlotCardPrefab",
                typeof(RectTransform), typeof(Image), typeof(LabSlotUI));
            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.sizeDelta = new Vector2(600, 140);
            root.GetComponent<Image>().color = new Color32(42, 58, 82, 255);
            root.transform.SetParent(transform, false);
            root.SetActive(false);

            RectTransform locked = CreateFallbackPanel(root.transform, "LockedStateGroup", new Color32(55, 55, 68, 255));
            StretchFallback(locked);
            var lockIcon = new GameObject("LockIcon", typeof(RectTransform), typeof(Image));
            lockIcon.transform.SetParent(locked, false);
            lockIcon.GetComponent<RectTransform>().sizeDelta = new Vector2(50, 50);
            CreateFallbackText(locked, "SlotTitleText", "SLOT",
                new Vector2(160, 45), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(170, 25), 24);
            Button unlock = CreateFallbackButton(locked, "UnlockButton", "BUKA",
                new Vector2(160, 50), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-100, 0));
            CreateFallbackText(unlock.transform, "GemCostText", "0 Gem",
                new Vector2(140, 35), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 22);

            RectTransform empty = CreateFallbackPanel(root.transform, "EmptyStateGroup", new Color32(42, 58, 82, 255));
            empty.gameObject.SetActive(false);
            StretchFallback(empty);
            CreateFallbackText(empty, "EmptyText", "Slot Kosong - Pilih Skill/Kartu untuk Ditingkatkan",
                new Vector2(560, 70), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 24);

            RectTransform active = CreateFallbackPanel(root.transform, "ActiveStateGroup", new Color32(38, 68, 82, 255));
            active.gameObject.SetActive(false);
            StretchFallback(active);
            var skillIcon = new GameObject("SkillIcon", typeof(RectTransform), typeof(Image));
            skillIcon.transform.SetParent(active, false);
            RectTransform skillRect = skillIcon.GetComponent<RectTransform>();
            skillRect.anchorMin = new Vector2(0f, 0.5f);
            skillRect.anchorMax = new Vector2(0f, 0.5f);
            skillRect.anchoredPosition = new Vector2(70, 0);
            skillRect.sizeDelta = new Vector2(90, 90);
            CreateFallbackText(active, "SkillNameAndLevelText", "",
                new Vector2(360, 45), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(300, 35), 22);

            var sliderObject = new GameObject("ProgressSlider", typeof(RectTransform), typeof(Image), typeof(Slider));
            sliderObject.transform.SetParent(active, false);
            RectTransform sliderRect = sliderObject.GetComponent<RectTransform>();
            sliderRect.anchorMin = new Vector2(0f, 0.5f);
            sliderRect.anchorMax = new Vector2(1f, 0.5f);
            sliderRect.offsetMin = new Vector2(150, -12);
            sliderRect.offsetMax = new Vector2(-260, 12);
            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(sliderObject.transform, false);
            StretchFallback(fillArea.GetComponent<RectTransform>());
            var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(fillArea.transform, false);
            StretchFallback(fill.GetComponent<RectTransform>());
            fill.GetComponent<Image>().color = new Color32(70, 180, 120, 255);
            Slider slider = sliderObject.GetComponent<Slider>();
            slider.fillRect = fill.GetComponent<RectTransform>();
            slider.interactable = false;

            CreateFallbackText(active, "CountdownText", "",
                new Vector2(220, 40), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-130, -35), 20);
            Button claim = CreateFallbackButton(active, "ClaimButton", "KLAIM",
                new Vector2(160, 45), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-100, 35));
            claim.GetComponent<Image>().color = new Color32(70, 170, 100, 255);
            claim.gameObject.SetActive(false);

            return root.GetComponent<LabSlotUI>();
        }

        private LabCatalogItemUI CreateFallbackCatalogPrefab()
        {
            var root = new GameObject("LabItemCardPrefab",
                typeof(RectTransform), typeof(Image), typeof(Button), typeof(LabCatalogItemUI));
            root.transform.SetParent(transform, false);
            root.SetActive(false);
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(130, 150);
            root.GetComponent<Image>().color = new Color32(44, 58, 78, 255);
            var icon = new GameObject("IconImage", typeof(RectTransform), typeof(Image));
            icon.transform.SetParent(root.transform, false);
            RectTransform iconRect = icon.GetComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.5f, 1f);
            iconRect.anchorMax = new Vector2(0.5f, 1f);
            iconRect.pivot = new Vector2(0.5f, 1f);
            iconRect.anchoredPosition = new Vector2(0, -8);
            iconRect.sizeDelta = new Vector2(84, 84);
            CreateFallbackText(root.transform, "LevelBadgeText", "",
                new Vector2(120, 35), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 42), 20);
            RectTransform overlay = CreateFallbackPanel(root.transform, "InProgressOverlay", new Color32(0, 0, 0, 180));
            StretchFallback(overlay);
            overlay.gameObject.SetActive(false);
            RectTransform highlight = CreateFallbackPanel(root.transform, "SelectedHighlight", new Color32(90, 180, 255, 60));
            StretchFallback(highlight);
            highlight.gameObject.SetActive(false);
            return root.GetComponent<LabCatalogItemUI>();
        }

        private LabMaterialCostUI CreateFallbackMaterialPrefab()
        {
            var root = new GameObject("MaterialCostSlotPrefab",
                typeof(RectTransform), typeof(Image), typeof(LabMaterialCostUI));
            root.transform.SetParent(transform, false);
            root.SetActive(false);
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(150, 120);
            root.GetComponent<Image>().color = new Color32(48, 58, 78, 255);
            var icon = new GameObject("IconImage", typeof(RectTransform), typeof(Image));
            icon.transform.SetParent(root.transform, false);
            RectTransform iconRect = icon.GetComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.5f, 1f);
            iconRect.anchorMax = new Vector2(0.5f, 1f);
            iconRect.pivot = new Vector2(0.5f, 1f);
            iconRect.anchoredPosition = new Vector2(0, -8);
            iconRect.sizeDelta = new Vector2(60, 60);
            CreateFallbackText(root.transform, "NameText", "",
                new Vector2(140, 30), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 34), 18);
            CreateFallbackText(root.transform, "QuantityText", "",
                new Vector2(140, 35), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 5), 20);
            return root.GetComponent<LabMaterialCostUI>();
        }
    }
}
