using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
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
    public enum LaboratorySkillCategory
    {
        None,
        Attack,
        Defense,
        Economy
    }

    public class LaboratoryUIController : MonoBehaviour
    {
        [SerializeField] private Button _backButton;

        [SerializeField] private Transform _leftSlotsSection;
        [SerializeField] private LabSlotUI _labSlotCardPrefab;
        [SerializeField] private RectTransform _catalogContent;
        [SerializeField] private LabCatalogItemUI _labItemCardPrefab;

        [SerializeField] private Button _filterAttackButton;
        [SerializeField] private Button _filterDefenseButton;
        [SerializeField] private Button _filterEconomyButton;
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
        private readonly Dictionary<SkillType, Sprite> _skillIcons = new();
        private LaboratoryTargetType _filter = LaboratoryTargetType.Skill;
        private LaboratorySkillCategory _skillCategory = LaboratorySkillCategory.Attack;
        private bool _isRefreshingCatalog;
        private bool _isRefreshingAll;
        private bool _isActionPending;
        private string _catalogSignature;
        private LaboratoryTargetType _selectionType = LaboratoryTargetType.Skill;
        private string _selectedTargetId;
        private float _countdownTimer;

        private static void DisableDuplicateAudioListeners()
        {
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
            if (!HasSceneHierarchy())
            {
                enabled = false;
                return;
            }
            DisableDuplicateAudioListeners();
            EnsureSlotViews();
            if (_filterAttackButton == null
                || _filterDefenseButton == null
                || _filterEconomyButton == null
                || _filterCardButton == null)
            {
                Debug.LogError("[LaboratoryUI] One or more Laboratory filter buttons are missing from the scene.", this);
            }
            if (_backButton != null) _backButton.onClick.AddListener(OnBackClicked);
            if (_filterAttackButton != null)
                _filterAttackButton.onClick.AddListener(OnAttackFilterClicked);
            if (_filterDefenseButton != null)
                _filterDefenseButton.onClick.AddListener(OnDefenseFilterClicked);
            if (_filterEconomyButton != null)
                _filterEconomyButton.onClick.AddListener(OnEconomyFilterClicked);
            if (_filterCardButton != null)
                _filterCardButton.onClick.AddListener(OnCardFilterClicked);
            if (_upgradeButton != null)
                _upgradeButton.onClick.AddListener(OnUpgradeClicked);
        }

        private bool HasSceneHierarchy()
        {
            return ShouldOwnLaboratoryPanel(transform, _leftSlotsSection, _catalogContent);
        }

        public static bool ShouldOwnLaboratoryPanel(
            Transform controller,
            Transform slotsSection,
            Transform catalogContent)
        {
            return controller != null
                && slotsSection != null
                && catalogContent != null
                && slotsSection.IsChildOf(controller)
                && catalogContent.IsChildOf(controller);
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
            if (_filterAttackButton != null) _filterAttackButton.onClick.RemoveListener(OnAttackFilterClicked);
            if (_filterDefenseButton != null) _filterDefenseButton.onClick.RemoveListener(OnDefenseFilterClicked);
            if (_filterEconomyButton != null) _filterEconomyButton.onClick.RemoveListener(OnEconomyFilterClicked);
            if (_filterCardButton != null) _filterCardButton.onClick.RemoveListener(OnCardFilterClicked);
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
                        icon = GetSkillIcon(skill);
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
                new(2048);
            signature.Append(filter == LaboratoryTargetType.Skill
                ? $"Skill:{_skillCategory}|"
                : "Card|");

            if (filter == LaboratoryTargetType.Skill)
            {
                foreach (SkillType skill in Enum.GetValues(typeof(SkillType)))
                {
                    if (GetSkillCategory(skill) != _skillCategory) continue;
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

            if (filter == LaboratoryTargetType.Card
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

                if (filter == LaboratoryTargetType.Skill)
                {
                    foreach (SkillType skill in Enum.GetValues(typeof(SkillType)))
                    {
                        if (GetSkillCategory(skill) != _skillCategory) continue;
                        string id = skill.ToString();
                        LaboratoryRecipe recipe = manager.GetRecipe(LaboratoryTargetType.Skill, id);
                        int level = manager.GetSkillLevel(id);
                        bool max = level >= recipe.maxLabLevel;
                        LabCatalogItemUI item = Instantiate(_labItemCardPrefab, _catalogContent);
                        item.gameObject.SetActive(true);
                        item.name = $"LabItem_Skill_{id}";
                        item.Bind(LaboratoryTargetType.Skill, id,
                            max ? "MAX" : $"Lv. {level}/{recipe.maxLabLevel}",
                            GetSkillIcon(skill),
                            manager.IsTargetInProgress(LaboratoryTargetType.Skill, id),
                            _selectionType == LaboratoryTargetType.Skill
                                && string.Equals(_selectedTargetId, id, StringComparison.OrdinalIgnoreCase),
                            () => SelectItem(LaboratoryTargetType.Skill, id));
                        _catalogViews.Add(item);
                    }
                }

                if (filter == LaboratoryTargetType.Card)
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

        private void OnAttackFilterClicked()
        {
            SetSkillCategory(LaboratorySkillCategory.Attack);
        }

        private void OnDefenseFilterClicked()
        {
            SetSkillCategory(LaboratorySkillCategory.Defense);
        }

        private void OnEconomyFilterClicked()
        {
            SetSkillCategory(LaboratorySkillCategory.Economy);
        }

        private void OnCardFilterClicked()
        {
            if (_filter == LaboratoryTargetType.Card)
                return;

            _filter = LaboratoryTargetType.Card;
            if (_selectionType != LaboratoryTargetType.Card)
            {
                _selectionType = LaboratoryTargetType.Card;
                _selectedTargetId = GetFirstOwnedCardId();
            }
            RefreshCatalog(LaboratoryTargetType.Card);
            RefreshDetail();
        }

        private void SetSkillCategory(LaboratorySkillCategory category)
        {
            if (_filter == LaboratoryTargetType.Skill && _skillCategory == category)
                return;

            _filter = LaboratoryTargetType.Skill;
            _skillCategory = category;
            if (_selectionType != LaboratoryTargetType.Skill
                || !IsSkillIdInCategory(_selectedTargetId, category))
            {
                _selectionType = LaboratoryTargetType.Skill;
                _selectedTargetId = GetFirstSkillId(category);
            }
            RefreshCatalog(LaboratoryTargetType.Skill);
            RefreshDetail();
        }

        public static LaboratorySkillCategory GetSkillCategory(SkillType skill)
        {
            return skill switch
            {
                SkillType.AttackDamage or SkillType.AttackSpeed or SkillType.AttackRange or SkillType.CriticalChance or SkillType.CriticalDamage or SkillType.DamagePerRange or SkillType.BounceChance or SkillType.BounceCount or SkillType.DefenseBreak or SkillType.MultiShootChance or SkillType.MultiShootCount or SkillType.PierceCount or SkillType.KnockbackChance or SkillType.KnockbackForce or SkillType.StuntChance or SkillType.StuntDuration or SkillType.LifeSteal or SkillType.ElementMastery or SkillType.UltimateAttack or SkillType.ManaPoint or SkillType.ManaRegen or SkillType.MetalDamageBonus or SkillType.WoodDamageBonus or SkillType.FireDamageBonus or SkillType.WaterDamageBonus or SkillType.EarthDamageBonus or SkillType.LightningDamageBonus or SkillType.WindDamageBonus or SkillType.MoveSpeed or SkillType.CooldownReduction or SkillType.BossDamage or SkillType.EliteDamage or SkillType.HitRate or SkillType.Penetration => LaboratorySkillCategory.Attack,
                SkillType.HealthPoint or SkillType.HealthRegen or SkillType.DefenseAmount or SkillType.DeathDefy or SkillType.Evasion => LaboratorySkillCategory.Defense,
                SkillType.InterestWave or SkillType.GoldGain or SkillType.DropRate => LaboratorySkillCategory.Economy,
                _ => LaboratorySkillCategory.None,
            };
        }

        private string GetFirstSkillId(LaboratorySkillCategory category)
        {
            foreach (SkillType skill in Enum.GetValues(typeof(SkillType)))
                if (GetSkillCategory(skill) == category)
                    return skill.ToString();
            return null;
        }

        private static bool IsSkillIdInCategory(string skillId, LaboratorySkillCategory category)
        {
            return Enum.TryParse(skillId, true, out SkillType skill)
                && GetSkillCategory(skill) == category;
        }

        private string GetFirstOwnedCardId()
        {
            if (CardInventory.Instance == null)
                return null;
            foreach (var owned in CardInventory.Instance.AllOwned)
                return owned.Key;
            return null;
        }

        private Sprite GetSkillIcon(SkillType skill)
        {
            if (skill == SkillType.None)
                return null;
            if (_skillIcons.TryGetValue(skill, out Sprite icon))
                return icon;

            icon = LaboratoryResources.GetSkillIcon(skill);
            _skillIcons.Add(skill, icon);
            if (icon == null)
            {
                Debug.LogError(
                    $"[LaboratoryUI] Missing icon for SkillType.{skill} under Resources/Art/Laboratory/Skills.",
                    this);
            }
            return icon;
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
            {
                name = skill.GetSkillDisplayName();
                icon = GetSkillIcon(skill);
            }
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

            bool hasUpgradeCosts = manager.TryGetUpgradeCosts(
                recipe, targetLevel, out long coinNeeded, out long meatNeeded);
            RefreshCosts(recipe, targetLevel, hasUpgradeCosts, coinNeeded, meatNeeded);
            string warning = GetUpgradeWarning(
                manager, recipe, targetLevel, hasUpgradeCosts, coinNeeded, meatNeeded);
            if (_upgradeButton != null)
                _upgradeButton.interactable = string.IsNullOrEmpty(warning);
            if (_warningStatusText != null)
                _warningStatusText.text = warning;
        }

        private void RefreshCosts(
            LaboratoryRecipe recipe,
            int targetLevel,
            bool hasUpgradeCosts,
            long coinNeeded,
            long meatNeeded)
        {
            EconomyManager economy = EconomyManager.Instance;
            InventoryService inventory = InventoryService.Instance;
            long coinOwned = economy?.GetCurrency(CurrencyType.Gold) ?? 0;
            long meatOwned = economy?.GetCurrency(CurrencyType.Meat) ?? 0;

            if (hasUpgradeCosts)
            {
                SetCostText(_coinCostText, coinOwned, coinNeeded);
                SetCostText(_meatCostText, meatOwned, meatNeeded);
            }
            else
            {
                SetCostUnavailable(_coinCostText);
                SetCostUnavailable(_meatCostText);
            }

            if (_dynamicMaterialContainer == null) return;
            foreach (Transform child in _dynamicMaterialContainer)
                Destroy(child.gameObject);
            if (_materialCostSlotPrefab == null) return;

            foreach (LaboratoryItemRequirement requirement in recipe.requiredItems ?? new List<LaboratoryItemRequirement>())
            {
                if (requirement == null || string.IsNullOrWhiteSpace(requirement.itemId)) continue;
                int needed = recipe.GetItemQuantity(requirement, targetLevel);
                if (needed <= 0) continue;
                int owned = inventory?.GetTotalQuantity(requirement.itemId) ?? 0;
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
            text.color = owned >= needed
                ? GameColors.laboratoryCostAffordable
                : GameColors.laboratoryCostUnaffordable;
        }

        private void SetCostUnavailable(TextMeshProUGUI text)
        {
            if (text == null) return;
            text.text = "N/A";
            text.color = GameColors.laboratoryCostUnaffordable;
        }

        private string GetUpgradeWarning(
            LaboratoryManager manager,
            LaboratoryRecipe recipe,
            int targetLevel,
            bool hasUpgradeCosts,
            long coinNeeded,
            long meatNeeded)
        {
            int current = _selectionType == LaboratoryTargetType.Skill
                ? manager.GetSkillLevel(_selectedTargetId)
                : manager.GetCardLevel(_selectedTargetId);
            if (current >= recipe.maxLabLevel) return "LEVEL MAKSIMAL";
            if (!hasUpgradeCosts) return "Biaya upgrade belum tersedia";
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
            if (!economy.HasEnoughCurrency(CurrencyType.Gold, coinNeeded)) return "Coin tidak cukup";
            if (!economy.HasEnoughCurrency(CurrencyType.Meat, meatNeeded)) return "Meat tidak cukup";
            foreach (LaboratoryItemRequirement requirement in recipe.requiredItems ?? new List<LaboratoryItemRequirement>())
            {
                if (requirement == null || string.IsNullOrWhiteSpace(requirement.itemId)) continue;
                int needed = recipe.GetItemQuantity(requirement, targetLevel);
                if (needed > 0 && !inventory.HasItem(requirement.itemId, needed))
                    return "Bahan tidak cukup";
            }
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
            try
            {
                LaboratoryManager manager = LaboratoryManager.Instance;
                if (manager == null || !manager.ClaimResearch(slotIndex))
                    RefreshSlots();
            }
            finally
            {
                _isActionPending = false;
            }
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

        public static string FormatDuration(long seconds)
        {
            if (seconds <= 0)
                return "0d";

            long totalDays = seconds / 86400;
            long remainingSeconds = seconds % 86400;
            int hours = (int)(remainingSeconds / 3600);
            int minutes = (int)(remainingSeconds % 3600 / 60);
            int secs = (int)(remainingSeconds % 60);
            List<string> parts = new(4);

            if (totalDays > 0) parts.Add($"{totalDays}d");
            if (hours > 0) parts.Add($"{hours:00}h");
            if (minutes > 0) parts.Add($"{minutes:00}m");
            if (secs > 0) parts.Add($"{secs:00}s");

            return string.Join(" ", parts);
        }

    }
}
