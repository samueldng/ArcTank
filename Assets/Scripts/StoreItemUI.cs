using UnityEngine;
using UnityEngine.UI;

public class StoreItemUI : MonoBehaviour
{
    [Header("UI Elements")]
    public Image itemIcon;
    public Text itemNameText;
    public Text itemPriceText;
    public Text itemRarityText;
    public Button purchaseButton;
    public Image currencyIcon;
    
    private StoreManager.StoreItem storeItem;
    private StoreManager storeManager;
    
    public void Initialize(StoreManager.StoreItem storeItem, Item itemData, StoreManager storeManager)
    {
        this.storeItem = storeItem;
        this.storeManager = storeManager;
        
        // Update UI with item data
        if (itemIcon != null && storeItem.icon != null)
        {
            itemIcon.sprite = storeItem.icon;
        }
        
        if (itemNameText != null)
        {
            itemNameText.text = itemData.name;
        }
        
        if (itemPriceText != null)
        {
            itemPriceText.text = storeItem.price.ToString();
        }
        
        if (itemRarityText != null)
        {
            itemRarityText.text = itemData.rarity.ToString();
            // Set color based on rarity
            itemRarityText.color = GetRarityColor(itemData.rarity);
        }
        
        if (currencyIcon != null)
        {
            // Update currency icon based on currency type
            // This would typically use different sprites for gold/gems
        }
        
        // Set up button listener
        if (purchaseButton != null)
        {
            purchaseButton.onClick.AddListener(OnPurchaseClicked);
        }
    }
    
    void OnPurchaseClicked()
    {
        if (storeManager != null && storeItem != null)
        {
            storeManager.PurchaseItem(storeItem);
        }
    }
    
    Color GetRarityColor(Item.ItemRarity rarity)
    {
        switch (rarity)
        {
            case Item.ItemRarity.Common:
                return Color.white;
            case Item.ItemRarity.Rare:
                return Color.blue;
            case Item.ItemRarity.Epic:
                return new Color(0.6f, 0.2f, 1f); // Purple
            case Item.ItemRarity.Legendary:
                return new Color(1f, 0.2f, 0f); // Orange
            case Item.ItemRarity.Artifact:
                return Color.yellow;
            default:
                return Color.white;
        }
    }
}