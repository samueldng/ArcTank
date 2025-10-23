using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class StoreManager : MonoBehaviour
{
    [Header("Store Settings")]
    public List<StoreItem> storeItems;
    
    [Header("UI References")]
    public Transform itemsContainer;
    public GameObject storeItemPrefab;
    public Text goldText;
    public Text gemsText;
    
    [Header("References")]
    public EconomyManager economyManager;
    public ItemSystem itemSystem;
    
    [System.Serializable]
    public class StoreItem
    {
        public string itemId;
        public int price;
        public EconomyManager.CurrencyType currency;
        public Sprite icon;
    }
    
    void Start()
    {
        LoadStoreItems();
        UpdateCurrencyDisplay();
    }
    
    void LoadStoreItems()
    {
        // Clear existing items
        foreach (Transform child in itemsContainer)
        {
            Destroy(child.gameObject);
        }
        
        // Create UI for each store item
        foreach (StoreItem storeItem in storeItems)
        {
            CreateStoreItemUI(storeItem);
        }
    }
    
    void CreateStoreItemUI(StoreItem storeItem)
    {
        // Instantiate store item prefab
        GameObject itemObject = Instantiate(storeItemPrefab, itemsContainer);
        
        // Get Item data
        Item itemData = itemSystem.GetItemById(storeItem.itemId);
        if (itemData == null) return;
        
        // Update UI elements
        StoreItemUI itemUI = itemObject.GetComponent<StoreItemUI>();
        if (itemUI != null)
        {
            itemUI.Initialize(storeItem, itemData, this);
        }
    }
    
    public void PurchaseItem(StoreItem storeItem)
    {
        // Check if player can afford the item
        if (!economyManager.HasCurrency(storeItem.currency, storeItem.price))
        {
            Debug.Log("Not enough " + storeItem.currency.ToString() + " to purchase this item!");
            return;
        }
        
        // Spend currency
        if (economyManager.SpendCurrency(storeItem.currency, storeItem.price))
        {
            // Add item to player inventory
            itemSystem.AddItem(storeItem.itemId, 1);
            
            Debug.Log("Purchased: " + storeItem.itemId);
            
            // Update currency display
            UpdateCurrencyDisplay();
        }
    }
    
    public void UpdateCurrencyDisplay()
    {
        if (goldText != null)
        {
            goldText.text = economyManager.GetCurrency(EconomyManager.CurrencyType.Gold).ToString();
        }
        
        if (gemsText != null)
        {
            gemsText.text = economyManager.GetCurrency(EconomyManager.CurrencyType.Gems).ToString();
        }
    }
}