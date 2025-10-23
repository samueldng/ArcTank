using UnityEngine;
using System.Collections.Generic;

public class EconomyManager : MonoBehaviour
{
    [Header("Currency Settings")]
    public int startingGold = 1000;
    public int startingGems = 50;
    
    [Header("Reward Settings")]
    public int winRewardGold = 200;
    public int winRewardGems = 10;
    public int participationRewardGold = 50;
    
    [Header("Shop Settings")]
    public List<ShopItem> shopItems;
    
    private int currentGold;
    private int currentGems;
    
    [System.Serializable]
    public class ShopItem
    {
        public string itemId;
        public int price;
        public CurrencyType currency;
        public int quantity;
    }
    
    public enum CurrencyType
    {
        Gold,
        Gems
    }
    
    void Start()
    {
        InitializeEconomy();
        LoadShopItems();
    }
    
    void InitializeEconomy()
    {
        // Load player currency from PlayerPrefs or backend
        currentGold = PlayerPrefs.GetInt("PlayerGold", startingGold);
        currentGems = PlayerPrefs.GetInt("PlayerGems", startingGems);
        
        Debug.Log("Economy initialized: Gold=" + currentGold + ", Gems=" + currentGems);
    }
    
    void LoadShopItems()
    {
        // In a real implementation, this would load from a configuration file or backend
        shopItems = new List<ShopItem>
        {
            new ShopItem
            {
                itemId = "weapon_fireblast",
                price = 500,
                currency = CurrencyType.Gold,
                quantity = 1
            },
            
            new ShopItem
            {
                itemId = "skin_neon",
                price = 1000,
                currency = CurrencyType.Gold,
                quantity = 1
            },
            
            new ShopItem
            {
                itemId = "premium_skin",
                price = 50,
                currency = CurrencyType.Gems,
                quantity = 1
            }
        };
    }
    
    public int GetCurrency(CurrencyType currency)
    {
        switch (currency)
        {
            case CurrencyType.Gold:
                return currentGold;
            case CurrencyType.Gems:
                return currentGems;
            default:
                return 0;
        }
    }
    
    public bool HasCurrency(CurrencyType currency, int amount)
    {
        return GetCurrency(currency) >= amount;
    }
    
    public void AddCurrency(CurrencyType currency, int amount)
    {
        switch (currency)
        {
            case CurrencyType.Gold:
                currentGold += amount;
                PlayerPrefs.SetInt("PlayerGold", currentGold);
                break;
            case CurrencyType.Gems:
                currentGems += amount;
                PlayerPrefs.SetInt("PlayerGems", currentGems);
                break;
        }
        
        // Notify UI to update
        NotifyCurrencyChanged(currency);
    }
    
    public bool SpendCurrency(CurrencyType currency, int amount)
    {
        if (!HasCurrency(currency, amount))
            return false;
        
        switch (currency)
        {
            case CurrencyType.Gold:
                currentGold -= amount;
                PlayerPrefs.SetInt("PlayerGold", currentGold);
                break;
            case CurrencyType.Gems:
                currentGems -= amount;
                PlayerPrefs.SetInt("PlayerGems", currentGems);
                break;
        }
        
        // Notify UI to update
        NotifyCurrencyChanged(currency);
        return true;
    }
    
    void NotifyCurrencyChanged(CurrencyType currency)
    {
        // This would typically send an event that UI elements can listen to
        Debug.Log("Currency updated: " + currency.ToString() + " = " + GetCurrency(currency));
    }
    
    public void GrantMatchRewards(bool isWinner)
    {
        if (isWinner)
        {
            AddCurrency(CurrencyType.Gold, winRewardGold);
            AddCurrency(CurrencyType.Gems, winRewardGems);
            Debug.Log("Victory rewards granted!");
        }
        else
        {
            AddCurrency(CurrencyType.Gold, participationRewardGold);
            Debug.Log("Participation reward granted!");
        }
    }
    
    public bool PurchaseShopItem(int shopItemIndex)
    {
        if (shopItemIndex < 0 || shopItemIndex >= shopItems.Count)
            return false;
        
        ShopItem item = shopItems[shopItemIndex];
        
        if (!HasCurrency(item.currency, item.price))
        {
            Debug.Log("Not enough " + item.currency.ToString() + " to purchase item!");
            return false;
        }
        
        // Spend currency
        if (SpendCurrency(item.currency, item.price))
        {
            // In a real implementation, we would add the item to the player's inventory
            // ItemSystem.AddItem(item.itemId, item.quantity);
            
            Debug.Log("Purchased item: " + item.itemId);
            return true;
        }
        
        return false;
    }
    
    public void SaveEconomyData()
    {
        PlayerPrefs.SetInt("PlayerGold", currentGold);
        PlayerPrefs.SetInt("PlayerGems", currentGems);
        PlayerPrefs.Save();
    }
    
    void OnApplicationQuit()
    {
        SaveEconomyData();
    }
    
    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            SaveEconomyData();
        }
    }
}