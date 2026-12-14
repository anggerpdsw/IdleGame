
2 Core Craft
├── Water
└── 1x Decomposed Herb From Lv Below

35 HERB
│
├── Medicinal Herb
│   ├── Ageratum
│   ├── Black Henbane
│   ├── Butterfly Herb
│   ├── Crane Herb
│   ├── Elecampane
│   ├── Fleece Flower
│   ├── Ginger
│   ├── Longen Herb
│   ├── Salvia Root
│   ├── Serpentine Herb
│   ├── Tiery Herb
│   ├── Tiger Ear Herb
│   └── Turmeric Root
│
├── Flower / Floral
│   ├── Calathea
│   ├── Golden Herb
│   ├── Hibiscus
│   └── Tulip
│
├── Berry / Fruit
│   ├── Red Berry
│   └── White Berry
│
├── Culinary
│   ├── Chocolate Additive
│   ├── Chocolate Syrup
│   └── Edible Pigment
│
├── Wood / Bark
│   ├── Devilwood
│   ├── Elderwood
│   ├── Ligumaloes Wood
│   └── Palo Herb
│
├── Fungus
│   └── Scented Fungus
│
├── Sap / Nectar
│   └── Nectar
│
├── Root / Organic
│   └── Worm Sprouts
│
└── Alchemical / Rare
    ├── Ox Bezoar
    ├── Perfumedew Herb
    └── Realgar

POTION CATEGORY
│
TIER 1
├── Health Potion
├── Attack Potion
├── Defense Potion
├── Haste Potion
├── Stamina Potion
│
TIER 2
├── Greater Health Potion
├── Greater Attack Potion
├── Iron Skin Potion
├── Antidote Potion
├── Regeneration Potion
│
TIER 3
├── Superior Health Potion
├── Critical Potion
├── Luck Potion
├── Experience Potion
└── Berserker Potion

## Enemy Drop Sources

The five Laboratory/potion herbs added after the initial herb catalog have two
Tier 1 monster sources each:

| Herb | Enemy sources | Rationale |
|---|---|---|
| Ginseng | Swamp Brute, Mushroom Beast | Forest/root herb sources |
| Nightshade | Dark Sage, Venom Lizard | Poisonous/dark alchemy sources |
| Wolfsbane | Steel Wolf, Ice Wolf | Wolf-specific source |
| Mandrake Root | Burrower, Corrupted Drake | Underground/root-themed sources |
| Poison Ivy | Moss Slime, Venom Lizard | Swamp/poison plant sources |

Each entry uses `MinCount: 1`, `MaxCount: 2`, `Weight: 0.25`, and
`MinTier: 1`. No combat stats or spawn weights were changed.