// Updated EnemyData to include EXP reward
using System;
using UnityEngine;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using IdleDefenseSurvival.Items;

namespace IdleDefenseSurvival.Data
{
    /// <summary>
    /// Data definition for a single enemy type.
    /// Loaded from dataEnemy.json.
    /// Jika menambahkan field baru, tambahkan juga pada EnemySpawner ketika SpawnEnemy
    /// </summary>
    [Serializable]
    public class EnemyData
    {
        [Tooltip("Unique identifier for this enemy type.")]
        public string id;
        [JsonConverter(typeof(StringEnumConverter))]
        public EnemyType enemyType = EnemyType.IsBasic;
        [JsonConverter(typeof(StringEnumConverter))]
        public Role role;

        [Tooltip("Prefab name in Resources/Enemies/ folder.")]
        public string prefabName;

        [Tooltip("Distance from player at which enemy stops to attack.")]
        public float attackRange = 2f;

        [Tooltip("Jeda waktu antar serangan pertama dan selanjutnya.")]
        public float attackSpeed = 1f;

        [Tooltip("Damage dealt per attack.")]
        public float damage = 10f;

        [Tooltip("Total hit points.")]
        public float health = 100f;

        [Tooltip("Amount of damage reduced by defense. Count in EnemyAi→Initialize")]
        public float defense = 0f;

        [Tooltip("Movement speed in units per second.")]
        public float moveSpeed = 0.3f;

        [Tooltip("Spawn weight for random selection (higher = more common).")]
        public float spawnWeight = 1f;

        [Tooltip("Minimum tier required for this enemy to spawn. Default 1 (no restriction).")]
        public int minTier = 1;

        [Tooltip("Duration of knockback effect in seconds. Default stunt duration in EnemyAi→_knockbackDuration")]
        public float knockback = 0.2f;

        public float evasion;
        [JsonConverter(typeof(StringEnumConverter))]
        public Element element;

        // -------------------------------------------------------------------
        // New field: Permanent Account EXP reward given when this enemy dies.
        // -------------------------------------------------------------------
        [Tooltip("Permanent Account EXP granted on enemy death.")]
        public int exp = 0;

        [Tooltip("Drop table ID for loot generation. If empty, uses default drops.")]
        public string DropTableId;

        [Tooltip("Per-enemy drop entries (materials/items). Each entry rolls independently; Weight is a percent (0-100).")]
        public DropEntry[] dropItems;

        // ------------------------------------------------------------
        // Enemy Effects
        // ------------------------------------------------------------
        [Tooltip("Special effects owned by this enemy.")]
        public EnemyEffect[] effects;

        // ------------------------------------------------------------
        // Spawn flags (runtime only, not serialized from JSON)
        // ------------------------------------------------------------
        [NonSerialized]
        public bool IsSummonedByNecromancer = false;

        // ------------------------------------------------------------
        // Charge behavior (for Ravager)
        // ------------------------------------------------------------
        [Tooltip("Wind-up duration before the charge begins. 0 = no wind-up.")]
        public float chargeWindupDuration = 1f;

        [Tooltip("Duration of charge in seconds. 0 = no charge behavior.")]
        public float chargeDuration = 0f;

        [Tooltip("Speed multiplier during charge (e.g., 3.0 = 3x base moveSpeed).")]
        public float chargeSpeedMultiplier = 1f;

        // ------------------------------------------------------------
        // Charge cooldown (seconds) – wait time between successive charges.
        // ------------------------------------------------------------
        [Tooltip("Cooldown between charges in seconds. 0 = no cooldown (charge repeats immediately).")]
        public float chargeCooldown = 0f;

        // ------------------------------------------------------------
        // Derived properties (data-driven from JSON type field)
        // ------------------------------------------------------------
        public bool IsElite => enemyType == EnemyType.IsElite;
        public bool IsBoss => enemyType == EnemyType.IsBoss;
        public bool IsSpecial => enemyType == EnemyType.IsSpecial;
        public bool HasCharge => chargeDuration > 0f && chargeSpeedMultiplier > 1f;
    }

    /// <summary>
    /// Root container for the enemy database JSON.
    /// </summary>
    [Serializable]
    public class EnemyDatabase
    {
        public EnemyData[] enemies;
    }

    [Serializable]
    public class SlowEffect
    {
        public SlowSource Source;
        public SlowType Type;
        public float Percent;
        public float ExpireTime;
    }
}
