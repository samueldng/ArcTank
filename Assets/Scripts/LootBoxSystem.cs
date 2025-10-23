using UnityEngine;
using System.Collections.Generic;

public class LootBoxSystem : MonoBehaviour
{
    [Header("Loot Box Settings")]
    public List<LootTable> lootTables;
    
    [System.Serializable]
    public class LootTable
    {
        public string tableName;
        public List<LootEntry> entries;
    }
    
    [System.Serializable]
    public class LootEntry
    {
        public string itemId;
        public float weight;
        public int minQuantity = 1;
        public int maxQuantity = 1;
    }
    
    [System.Serializable]
    public class LootResult
    {
        public string itemId;
        public int quantity;
        
        public LootResult(string id, int qty)
        {
            itemId = id;
            quantity = qty;
        }
    }
    
    void Start()
    {
        // Initialize with sample loot tables if none exist
        if (lootTables.Count == 0)
        {
            CreateSampleLootTables();
        }
    }
    
    void CreateSampleLootTables()
    {
        // Basic loot table
        LootTable basicLoot = new LootTable();
        basicLoot.tableName = "BasicLoot";
        basicLoot.entries = new List<LootEntry>
        {
            new LootEntry { itemId = "weapon_basic", weight = 50f, minQuantity = 1, maxQuantity = 1 },
            new LootEntry { itemId = "weapon_sniper", weight = 25f, minQuantity = 1, maxQuantity = 1 },
            new LootEntry { itemId = "gold", weight = 100f, minQuantity = 50, maxQuantity = 100 }
        };
        
        // Premium loot table
        LootTable premiumLoot = new LootTable();
        premiumLoot.tableName = "PremiumLoot";
        premiumLoot.entries = new List<LootEntry>
        {
            new LootEntry { itemId = "weapon_fireblast", weight = 30f, minQuantity = 1, maxQuantity = 1 },
            new LootEntry { itemId = "skin_neon", weight = 10f, minQuantity = 1, maxQuantity = 1 },
            new LootEntry { itemId = "gold", weight = 50f, minQuantity = 200, maxQuantity = 500 },
            new LootEntry { itemId = "gems", weight = 20f, minQuantity = 5, maxQuantity = 15 }
        };
        
        lootTables.Add(basicLoot);
        lootTables.Add(premiumLoot);
    }
    
    public List<LootResult> OpenLootBox(string lootTableName, int rolls = 1)
    {
        List<LootResult> results = new List<LootResult>();
        
        // Find the loot table
        LootTable table = lootTables.Find(t => t.tableName == lootTableName);
        if (table == null)
        {
            Debug.LogError("Loot table not found: " + lootTableName);
            return results;
        }
        
        // Perform rolls
        for (int i = 0; i < rolls; i++)
        {
            LootResult result = RollLoot(table);
            if (result != null)
            {
                results.Add(result);
            }
        }
        
        return results;
    }
    
    LootResult RollLoot(LootTable table)
    {
        // Calculate total weight
        float totalWeight = 0f;
        foreach (LootEntry entry in table.entries)
        {
            totalWeight += entry.weight;
        }
        
        // Select random value
        float randomValue = Random.Range(0f, totalWeight);
        
        // Find the winning entry
        float currentWeight = 0f;
        foreach (LootEntry entry in table.entries)
        {
            currentWeight += entry.weight;
            if (randomValue <= currentWeight)
            {
                // Determine quantity
                int quantity = Random.Range(entry.minQuantity, entry.maxQuantity + 1);
                return new LootResult(entry.itemId, quantity);
            }
        }
        
        return null;
    }
    
    public void GrantLootResults(List<LootResult> results, ItemSystem itemSystem, EconomyManager economyManager)
    {
        foreach (LootResult result in results)
        {
            // Check if it's a currency or item
            if (result.itemId == "gold" || result.itemId == "gems")
            {
                // Grant currency
                EconomyManager.CurrencyType currency = result.itemId == "gold" ? 
                    EconomyManager.CurrencyType.Gold : EconomyManager.CurrencyType.Gems;
                economyManager.AddCurrency(currency, result.quantity);
                Debug.Log("Granted " + result.quantity + " " + result.itemId);
            }
            else
            {
                // Grant item
                itemSystem.AddItem(result.itemId, result.quantity);
                Debug.Log("Granted " + result.quantity + "x " + result.itemId);
            }
        }
    }
}