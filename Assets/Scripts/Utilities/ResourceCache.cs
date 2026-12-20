using System.Collections.Generic;
using System.Linq;
using IdleDefenseSurvival.Data;
using IdleDefenseSurvival.Pet;
using IdleDefenseSurvival.Laboratory;
using IdleDefenseSurvival.Stats;
using Newtonsoft.Json;
using UnityEngine;
using static IdleDefenseSurvival.Events.EventService;

namespace IdleDefenseSurvival.Core
{
    /// <summary>
    /// Global cache for Resources assets.
    /// Loads each asset only once.
    /// </summary>
    public static class ResourceCache
    {
        private static readonly Dictionary<string, Object> Cache = new();
        private static readonly Dictionary<string, Sprite> SpriteCache = new();

        public static T Load<T>(string path) where T : Object
        {
            string key = $"{typeof(T).FullName}:{path}";
            if (Cache.TryGetValue(key, out var asset))
                return asset as T;
            T loaded = Resources.Load<T>(path);
            if (loaded != null) Cache[key] = loaded;
            return loaded;
        }

        public static Sprite LoadSpriteFromSheet(string sheetPath, string spriteName)
        {
            string key = $"{sheetPath}:{spriteName}";
            if (SpriteCache.TryGetValue(key, out var sprite)) return sprite;
            Sprite[] sprites = Resources.LoadAll<Sprite>(sheetPath);
            foreach (var s in sprites)
                SpriteCache[$"{sheetPath}:{s.name}"] = s;
            SpriteCache.TryGetValue(key, out sprite);
            return sprite;
        }

        public static void Clear()
        {
            Cache.Clear();
            SpriteCache.Clear();
        }
    }

    public static class EffectResources
    {
        public static GameObject GetEffect(string name)
            => ResourceCache.Load<GameObject>($"Effects/{name}");
    }

    public static class ItemResources
    {
        public static Sprite GetItemSource(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            string[] parts = key.Split('/');
            // Single sprite → Art/Item/UltimateStone
            if (parts.Length == 1)
                return ResourceCache.Load<Sprite>($"Art/Item/{parts[0]}");

            // Sprite sheet:
            // Potion/hp
            // Potion/Potion/hp
            // Equipment/Hat/leather_hat
            // Last part = sprite name
            // Everything before it = sheet path
            string spriteName = parts[^1];
            string sheetPath = string.Join("/", parts[..^1]);
            return ResourceCache.LoadSpriteFromSheet($"Art/Item/{sheetPath}", spriteName);
        }
    }
    
    public static class ButtonResources
    {
        public static Sprite GetColor(string color)
            => ResourceCache.LoadSpriteFromSheet($"Art/Button/Color", color);
    }

    public static class CardResources
    {
        public static Sprite GetFrame(string rarity)
            => ResourceCache.LoadSpriteFromSheet($"Art/Card/Frame/CardFrame", rarity);

        public static Sprite GetIcon(string id)
            => ResourceCache.Load<Sprite>($"Art/Card/Icon/{id}");
    }
    
    public static class PetResources
    {
        public static Sprite GetPetIcon(string petID)
            => ResourceCache.Load<Sprite>($"Art/Pet/{petID}");
    }

    public static class LaboratoryResources
    {
        public static Sprite GetSkillIcon(SkillType skill)
            => skill == SkillType.None
                ? null
                : ResourceCache.Load<Sprite>($"Art/Laboratory/Skills/{skill}");
    }
    
    public static class PlayerResources
    {
        public static Sprite GetUltimateSource(string ultimateID)
            => ResourceCache.Load<Sprite>($"Art/Player/{ultimateID}");
    }
    
    public static class RewardResources
    {
        public static Sprite GetRewardType(string type)
            => ResourceCache.Load<Sprite>($"Art/Item/{type}");
    }

    public static class EnemyResources
    {
        public static Sprite GetEnemySprite(string id)
        {
            // First: individual enemy sprites
            Sprite sprite = ResourceCache.Load<Sprite>($"Art/Enemy/{id}");
            if (sprite != null) return sprite;
            // Fallback: Monsterpack spritesheet
            return ResourceCache.LoadSpriteFromSheet("Art/Enemy/Monsterpack", id);
        }

        public static GameObject GetEnemyPrefab(string prefabName)
        {
            return ResourceCache.Load<GameObject>($"Enemies/{prefabName}");
        }

    }

    public static class DatabaseJSONCache
    {
        private const string DATA_LABORATORY = "Data/Laboratory/dataLaboratoryRecipes";
        private static LaboratoryRecipeContainer _databaseLaboratory;
        public static LaboratoryRecipeContainer DatabaseLaboratory
        { get { if (_databaseLaboratory == null) LoadLaboratory(); return _databaseLaboratory; } }
        private static void LoadLaboratory()
        {
            TextAsset jsonFile = ResourceCache.Load<TextAsset>(DATA_LABORATORY);
            if (jsonFile == null)
            {
                Debug.LogError($"Failed to load Resources/{DATA_LABORATORY}.json");
                return;
            }
            try
            {
                LaboratoryRecipeContainer database =
                    JsonConvert.DeserializeObject<LaboratoryRecipeContainer>(jsonFile.text);
                if (database == null)
                {
                    Debug.LogError($"Laboratory database in {DATA_LABORATORY}.json is empty or invalid.");
                    return;
                }
                _databaseLaboratory = database;
            }
            catch (JsonException exception)
            {
                Debug.LogError($"Failed to deserialize Laboratory data from Resources/{DATA_LABORATORY}.json: {exception.Message}");
            }
        }

        private const string DATA_ENEMY = "Data/dataEnemy";
        private static EnemyDatabase _databaseEnemy;
        public static EnemyDatabase DatabaseEnemy
        { get { if (_databaseEnemy == null) LoadEnemy(); return _databaseEnemy; }}
        private static EnemyData[] _undeathSummonableEnemies;
        public static EnemyData[] UndeathSummonableEnemies
        { get { if (_databaseEnemy == null) LoadEnemy(); return _undeathSummonableEnemies; }}
        private static void LoadEnemy()
        {
            TextAsset jsonFile = ResourceCache.Load<TextAsset>(DATA_ENEMY);
            if (jsonFile == null)
            {
                Debug.LogError($"Failed to load Resources/{DATA_ENEMY}.json");
                return;
            }
            var database = JsonConvert.DeserializeObject<EnemyDatabase>(jsonFile.text);
            if (database == null || database.enemies == null || database.enemies.Length == 0)
            {
                Debug.LogError($"Enemy database in {DATA_ENEMY} is empty or invalid.");
                return;
            }
            // Cache sekali saat database diload
            _databaseEnemy = database;
            _undeathSummonableEnemies = database.enemies
                .Where(enemy =>
                    enemy != null &&
                    enemy.role == Role.Undeath &&
                    enemy.id != Behavior.Necromancer.ToString())
                .ToArray();
        }

        private const string DATA_MAIN_ATTRIBUTE = "Data/Player/dataMainAttribute";
        private static AttributeConfig _databaseMainAttributeConfig;
        public static AttributeConfig DatabaseMainAttributeConfig
        { get { if (_databaseMainAttributeConfig == null) LoadMainAttribute(); return _databaseMainAttributeConfig; }}
        private static Dictionary<string, List<AttributeBonusEntry>> _databaseSecondaryStatAttribute;
        public static Dictionary<string, List<AttributeBonusEntry>> DatabaseSecondaryStatAttribute
        { get { if (_databaseSecondaryStatAttribute == null) LoadMainAttribute(); return _databaseSecondaryStatAttribute; }}
        private static void LoadMainAttribute()
        {
            TextAsset jsonFile = ResourceCache.Load<TextAsset>(DATA_MAIN_ATTRIBUTE);
            if (jsonFile == null)
            {
                Debug.LogError($"Failed to load Resources/{DATA_MAIN_ATTRIBUTE}.json");
                return;
            }
            try
            {
                var dataMain = JsonConvert.DeserializeObject<AttributeConfig>(jsonFile.text);
                if (dataMain == null)
                {
                    Debug.LogError($"Attribute database in {DATA_MAIN_ATTRIBUTE}.json is empty or invalid.");
                    return;
                }
                var dataSecondary = JsonConvert.DeserializeObject<Dictionary<string, List<AttributeBonusEntry>>>(jsonFile.text);
                if (dataSecondary == null)
                {
                    Debug.LogError($"Attribute bonus database in {DATA_MAIN_ATTRIBUTE}.json is empty or invalid.");
                    return;
                }
                _databaseMainAttributeConfig = dataMain;
                _databaseSecondaryStatAttribute = dataSecondary;
            }
            catch (JsonException ex)
            {
                Debug.LogError($"Failed to deserialize attribute data from " +
                    $"Resources/{DATA_MAIN_ATTRIBUTE}.json: {ex.Message}");
            }
        }

        private const string DATA_ULTIMATE = "Data/Player/dataUltimate";
        private static UltimateDatabase _databaseUltimate;
        public static UltimateDatabase DatabaseUltimate
        { get { if (_databaseUltimate == null) LoadUltimate(); return _databaseUltimate; }}
        private static void LoadUltimate()
        {
            TextAsset jsonFile = ResourceCache.Load<TextAsset>(DATA_ULTIMATE);
            if (jsonFile == null)
            {
                Debug.LogError($"Failed to load Resources/{DATA_ULTIMATE}.json");
                return;
            }
            var database = JsonConvert.DeserializeObject<UltimateDatabase>(jsonFile.text);
            if (database == null || database.ultimate == null || database.ultimate.Count == 0)
            {
                Debug.LogError($"Ultimate database in {DATA_ULTIMATE} is empty or invalid.");
                return;
            }
            _databaseUltimate = database;
        }
        
        private const string DATA_PET = "Data/Pet/dataPet";
        private static PetDataWrapper _databasePet;
        public static PetDataWrapper DatabasePet
        { get { if (_databasePet == null) LoadPet(); return _databasePet; }}
        private static void LoadPet()
        {
            TextAsset jsonFile = ResourceCache.Load<TextAsset>(DATA_PET);
            if (jsonFile == null)
            {
                Debug.LogError($"Failed to load Resources/{DATA_PET}.json");
                return;
            }
            var database = JsonConvert.DeserializeObject<PetDataWrapper>(jsonFile.text);
            if (database == null || database.pets == null || database.pets.Count == 0)
            {
                Debug.LogError($"Pet database in {DATA_PET} is empty or invalid.");
                return;
            }
            _databasePet = database;
        }
        
        private const string DATA_CARD = "Data/Card/dataCard";
        private static CardDataContainer _databaseCard;
        public static CardDataContainer DatabaseCard
        { get { if (_databaseCard == null) LoadCard(); return _databaseCard; }}
        private static void LoadCard()
        {
            TextAsset jsonFile = ResourceCache.Load<TextAsset>(DATA_CARD);
            if (jsonFile == null)
            {
                Debug.LogError($"Failed to load Resources/{DATA_CARD}.json");
                return;
            }
            var database = JsonConvert.DeserializeObject<CardDataContainer>(jsonFile.text);
            if (database == null || database.Cards == null)
            {
                Debug.LogError($"Card database in {DATA_CARD} is empty or invalid.");
                return;
            }
            _databaseCard = database;
        }
        
        private const string DATA_EVENT = "Data/Event/dataEvent";
        private static EventDefinitionWrapper _databaseEvent;
        public static EventDefinitionWrapper DatabaseEvent
        { get { if (_databaseEvent == null) LoadEvent(); return _databaseEvent; }}
        private static void LoadEvent()
        {
            TextAsset jsonFile = ResourceCache.Load<TextAsset>(DATA_EVENT);
            if (jsonFile == null)
            {
                Debug.LogError($"Failed to load Resources/{DATA_EVENT}.json");
                return;
            }
            var database = JsonConvert.DeserializeObject<EventDefinitionWrapper>(jsonFile.text);
            if (database == null || database.events == null)
            {
                Debug.LogError($"Event database in {DATA_EVENT} is empty or invalid.");
                return;
            }
            _databaseEvent = database;
        }
        
        public static void ClearAll()
        {
            _databaseLaboratory = null;
            _databaseEnemy = null;
            _databaseMainAttributeConfig = null;
            _databaseSecondaryStatAttribute = null;
            _databaseUltimate = null;
            _databasePet = null;
            _databaseCard = null;
            _databaseEvent = null;
        }
    }
    

    
}