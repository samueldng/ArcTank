using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Item
{
    public string id;
    public string name;
    public ItemType type;
    public ItemRarity rarity;
    public float power;
    public bool isCosmetic;
    public int buyPrice;
    public int sellPrice;
    
    public enum ItemType
    {
        Weapon,
        Cosmetic,
        Consumable
    }
    
    public enum ItemRarity
    {
        Common,
        Rare,
        Epic,
        Legendary,
        Artifact
    }
}

public class ItemSystem : MonoBehaviour
{
    [Header("Items Database")]
    public List<Item> itemsDatabase;
    
    [Header("Player Inventory")]
    public List<InventoryItem> playerInventory;
    
    [Header("Currencies")]
    public int gold = 1200;
    public int gems = 40;
    
    [System.Serializable]
    public class InventoryItem
    {
        public string itemId;
        public int quantity;
        
        public InventoryItem(string id, int qty)
        {
            itemId = id;
            quantity = qty;
        }
    }
    
    void Start()
    {
        LoadItemsDatabase();
        LoadPlayerInventory();
    }
    
    void LoadItemsDatabase()
    {
        // In a real implementation, this would load from a JSON file or database
        // For now, we'll create some sample items
        
        itemsDatabase = new List<Item>
        {
            new Item
            {
                id = "weapon_basic",
                name = "Basic Cannon",
                type = Item.ItemType.Weapon,
                rarity = Item.ItemRarity.Common,
                power = 10f,
                isCosmetic = false,
                buyPrice = 100,
                sellPrice = 25
            },
            
            new Item
            {
                id = "weapon_fireblast",
                name = "Fire Blast",
                type = Item.ItemType.Weapon,
                rarity = Item.ItemRarity.Epic,
                power = 25f,
                isCosmetic = false,
                buyPrice = 500,
                sellPrice = 125
            },
            
            new Item
            {
                id = "skin_neon",
                name = "Neon Skin",
                type = Item.ItemType.Cosmetic,
                rarity = Item.ItemRarity.Legendary,
                power = 0f,
                isCosmetic = true,
                buyPrice = 1000,
                sellPrice = 250
            }
        };
    }
    
    void LoadPlayerInventory()
    {
        // In a real implementation, this would load from PlayerPrefs or a database
        // For now, we'll create a sample inventory
        
        playerInventory = new List<InventoryItem>
        {
            new InventoryItem("weapon_basic", 1),
            new InventoryItem("skin_neon", 1)
        };
    }
    
    public Item GetItemById(string id)
    {
        foreach (Item item in itemsDatabase)
        {
            if (item.id == id)
                return item;
        }
        return null;
    }
    
    public bool HasItem(string itemId)
    {
        foreach (InventoryItem invItem in playerInventory)
        {
            if (invItem.itemId == itemId && invItem.quantity > 0)
                return true;
        }
        return false;
    }
    
    public void AddItem(string itemId, int quantity)
    {
        // Check if item already exists in inventory
        foreach (InventoryItem invItem in playerInventory)
        {
            if (invItem.itemId == itemId)
            {
                invItem.quantity += quantity;
                return;
            }
        }
        
        // If not found, add new item to inventory
        playerInventory.Add(new InventoryItem(itemId, quantity));
    }
    
    public bool RemoveItem(string itemId, int quantity)
    {
        for (int i = 0; i < playerInventory.Count; i++)
        {
            if (playerInventory[i].itemId == itemId)
            {
                if (playerInventory[i].quantity >= quantity)
                {
                    playerInventory[i].quantity -= quantity;
                    
                    // Remove item from inventory if quantity is 0
                    if (playerInventory[i].quantity <= 0)
                    {
                        playerInventory.RemoveAt(i);
                    }
                    
                    return true;
                }
                else
                {
                    return false; // Not enough items
                }
            }
        }
        
        return false; // Item not found
    }
    
    public bool CanAfford(Item item, CurrencyType currency)
    {
        switch (currency)
        {
            case CurrencyType.Gold:
                return gold >= item.buyPrice;
            case CurrencyType.Gems:
                return gems >= item.buyPrice;
            default:
                return false;
        }
    }
    
    public bool PurchaseItem(Item item, CurrencyType currency)
    {
        if (!CanAfford(item, currency))
            return false;
        
        switch (currency)
        {
            case CurrencyType.Gold:
                gold -= item.buyPrice;
                break;
            case CurrencyType.Gems:
                gems -= item.buyPrice;
                break;
        }
        
        AddItem(item.id, 1);
        return true;
    }
    
    public void SellItem(string itemId, int quantity)
    {
        Item item = GetItemById(itemId);
        if (item == null) return;
        
        if (RemoveItem(itemId, quantity))
        {
            gold += item.sellPrice * quantity;
        }
    }
    
    public enum CurrencyType
    {
        Gold,
        Gems
    }
}