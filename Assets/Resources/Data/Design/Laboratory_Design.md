# Laboratory System

## Owner

- Runtime owner: `Assets/Scripts/Laboratory/LaboratoryManager.cs`
- Runtime UI controller: `Assets/Scripts/Laboratory/LaboratoryUIController.cs`
- Save DTO: `Assets/Scripts/Laboratory/LaboratoryData.cs`
- Recipe data: `Assets/Resources/Data/Laboratory/dataLaboratoryRecipes.json`
- Save field: `SaveData.laboratoryData`

## Slot Rules

- The first Laboratory slot is unlocked by default.
- Maximum slots: 5.
- Gem unlock costs: slot 2 = 50, slot 3 = 150, slot 4 = 300, slot 5 = 500.
- Slots unlock in order; no later slot can be unlocked before the previous one.
- Each slot holds at most one research task.

## Upgrade Targets

Laboratory supports:

- `Skill`: permanent player `SkillType` modifier via `ModifierSource.Laboratory`.
- `Card`: effective Card level added to the normal duplicate-based Card level.

Skill cards and player skills are selected from the Laboratory detail UI. Only owned cards can be selected for Card Laboratory research.

## Costs and Scaling

Costs come from `dataLaboratoryRecipes.json`.

For a Skill target level `n`, scaling is linear:

- Gold: `coinBase * n`
- Meat: `meatBase * n`
- Duration: `durationBaseSeconds * n`
- Material quantity: `round(baseQuantity * (1 + (growth - 1) * (n - requiredFromLevel)))`

Every current non-`None` `SkillType` has a maximum Laboratory level of 250 and its
own starting Gold, Meat, and duration bases. Higher-impact Skills start with higher
bases. Skill materials also scale linearly from their unlock level so requirements
remain representable and usable at level 250.

The per-level stat bonuses are reduced in proportion to the increased cap, preserving
each Skill's previous maximum total bonus. For example, Attack Damage remains capped
at +25%, Health Point at +20%, and Attack Range at +1. This increases the number of
incremental upgrades without making a max-level Skill stronger than before.

Each current Skill's `skillOverrides` entry defines its Gold, Meat, and duration base
according to gameplay impact. Direct combat and survival stats have higher starting
bases than situational or utility stats. Skill cost and duration do not use exponential
growth or an income-based minimum; changing wave income or game speed cannot change a
Skill's displayed or charged price.

Card material quantities retain exponential recipe growth.

Card targets retain their existing progression formula:

- Gold: `max(round(coinBase * coinGrowth^(n-1)), Gold income earned over targetUpgradeIncomeHours)`
- Meat: `max(round(meatBase * meatGrowth^(n-1)), Meat income earned over targetUpgradeIncomeHours)`
- Duration: `round(durationBaseSeconds * durationGrowth^(n-1))`
- Material quantity: `round(baseQuantity * growth^(n-requiredFromLevel))`

Materials start at `requiredFromLevel`; a material is not required or displayed before that target level.

The `targetUpgradeIncomeHours` setting in `dataLaboratoryRecipes.json` is currently 2.51
and applies to Card costs only.
The income estimate uses the greater of (a) the highest saved average same-currency income per wave
multiplied by the number of wave cycles expected in that many real-time hours at normal 1x game
speed, and (b) the matching daily reward prorated by `targetUpgradeIncomeHours / 24`. A run's total
income is divided by the number of waves in that run; the game-speed button does not change the
price. Wave duration comes from the active `WaveManager`; if none exists, the estimate uses
`dataWave.json`. The run average is a progression-aware estimate, not a guaranteed 2.51-hour earnings
forecast. For Card research, recipe growth remains a minimum cost when it exceeds this estimate.

`LaboratoryManager.TryGetUpgradeCosts` is the authoritative price calculation used by the preview,
affordability validation, and atomic research transaction. Invalid or missing wave timing blocks
Card research rather than silently falling back to an unscaled recipe price. The default recipe
supports future Skill/Card targets without an override; explicit `skillOverrides` and `cardOverrides`
may replace the default for a target ID. All currently defined SkillTypes have explicit Skill
recipes so their initial price and time reflect their impact.

Material requirements are cumulative and progressive: recipes start with their base Herb/Mineral
materials, then unlock additional themed materials at higher Laboratory levels. The current
schedule adds materials at levels 5, 10, 15, and 20; Attack Damage adds one final material at
level 25. Added material quantities begin at their base amount on the unlock level and scale from
that level, rather than inheriting quantity growth from level 1. Ingredient IDs use the existing
registered material catalogs and their available drop sources.

## Persistence and Offline Completion

The save stores:

- `unlockedSlots`
- `skillLevels`
- `cardLevels`
- active research with `slotIndex`, target type/ID, target level, and UTC ticks `endTimeTicks`

Research completion compares UTC ticks after game restart or scene reload. Closing the game does not pause research.

## Transactions

Slot unlock spends Gem through `EconomyManager`.
Research start spends Gold and Meat through `EconomyManager` and removes Herb/Mineral stacks through `InventoryService` by stable `ItemId`.

The operation is represented through `SaveManager.TryExecuteAtomicSaveTransaction`. Failed validation or inventory removal leaves the pending costs and research unchanged.

## Actual Gameplay Effect

- Skill levels add a permanent flat or percent `StatModifier` and refresh `PlayerStatsManager`.
- Claiming a Skill updates only that Skill's Laboratory modifier; it does not remove and rebuild
  every Laboratory modifier. Claiming a Card updates only that equipped Card's runtime state and
  sends Card UI/stat notifications without reinitializing every equipped Card.
- Recipe mineral/herb IDs must reference registered data definitions. The Attack Damage
  research recipe uses `pig_iron`; `iron` is not a valid item ID.
- Every explicit skill override must define at least two `requiredItems`. Recipes use themed
  herb/mineral combinations (combat, survival, elemental, economy, and utility), with varied
  base quantities and growth curves. Default recipes remain fallbacks for future skill IDs.
- Skill bonus scaling comes from each recipe's `flatBonusPerLevel` or `percentBonusPerLevel`.
- The default Skill recipe uses `percentBonusPerLevel = 0.08`, so an ordinary skill gains 0.08%
  relative scaling per Laboratory level and remains capped at +20% at level 250. It does not add
  a generic `+1` flat value to every skill.
- Explicit overrides are required for skills where a flat unit, count, or chance is the safe scale:
  Attack Range `+0.004` per level; Defense Break/Life Steal/Death Defy/Evasion/Penetration
  `+0.02`; element and Boss/Elite damage `+0.04`; Pierce/Multi-Shot count `+0.004`; Hit Rate
  `+0.04` percentage points per level. Attack Damage uses `+0.1%` and Health Point `+0.08%`
  per level. Each configured per-level bonus is scaled so its maximum total matches the previous
  level cap.
- Card Laboratory levels add to the normal duplicate-based Card level only at runtime.
  They increase `CardRuntimeState.CurrentValue` through `CardData.CalculateValue(effectiveLevel)`;
  the normal Card duplicate level remains unchanged.
- Card runtime is refreshed after research completion and save load.

## UI

The Laboratory canvas, panel hierarchy, filter buttons, detail controls, TMP presentation, and layout/theme values are authored in `Laboratory.unity`. All panel-control references are assigned on the scene component; the controller does not search for those scene objects or apply their static theme/layout at runtime. The controller uses the assigned slot, catalog-item, and material-cost prefabs only to display collections whose contents vary at runtime. It shows:

- five slot states: locked, empty, or in research;
- Gem unlock button;
- remaining time;
- Skill/Card selection;
- level header;
- duration;
- research duration text shows non-zero units only and uses total elapsed days
  for durations of one day or more (for example `1 hari 02j 15m`);
- maximum level;
- Coin, Meat, Herb, and Mineral requirements with owned/required quantities;
- material costs use a compact, scene-authored vertical list; each cost prefab declares a
  40-pixel preferred row height so the layout group does not collapse its text and icon;
- red requirement styling when the player lacks the cost.
- Blue sci-fi panel styling matched to the Laboratory visual theme;
- Research slots use a dedicated 154-pixel-tall card area with a visible progress slider,
  rounded percentage text, countdown, and claim/unlock action.
- The level and bonus comparisons use ASCII-safe arrows so TMP does not require unsupported glyphs.
- Skill catalog filters are split into `Attack`, `Defense`, and `Economy`; the Card filter remains
  separate. Each `SkillType` belongs to exactly one category so a skill cannot disappear from the
  Laboratory catalog.
- Each non-`None` `SkillType` has its own icon in `Resources/Art/Laboratory/Skills/`, named exactly
  for its enum value and loaded through `LaboratoryResources`/`ResourceCache`. The same Skill icon is
  used on catalog cards, selected Skill detail, and active research slots. Category icons remain for
  the Attack/Defense/Economy filters; Card catalog entries continue using their Card icon.
- Filter buttons use fixed 48-pixel layout height with aspect-preserved icons; source sprite dimensions
  must not dictate the tab layout.
- The scene-authored Laboratory EventSystem uses the project's UI Input Actions. The controller
  does not create missing filter controls or other fallback UI; required controls must be wired
  in the scene.
- Scene layout, component sizes, icon aspect preservation, and panel/button colors are serialized
  in the scene rather than applied by `LaboratoryUIController.Awake`.
- Currency and inventory updates refresh costs and slot states without rebuilding the catalog
  unnecessarily.
- Card catalog/detail text uses effective Card effect level and effect value; it must not present
  the Laboratory bonus as a duplicate Card level or as a change to the player's normal Card roll.
- Catalog rebuilding is cached by a target-level/progress signature. Currency, inventory, and countdown
  refreshes update slots/detail without destroying and recreating the full catalog.
- A successful claim refreshes the UI through `OnLaboratoryUpdated`; the click handler must not
  perform a second full refresh. Failed/stale claims refresh slot state only.
- A scene may contain legacy/duplicate controller components. Only the controller whose own
  hierarchy contains both the slot section and catalog content remains enabled, preventing duplicate
  slot/catalog instances, event subscriptions, and UI refresh work.
