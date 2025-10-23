using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class SeasonPassTier
{
    public int tierNumber;
    public int requiredXP;
    public List<SeasonReward> freeRewards;
    public List<SeasonReward> premiumRewards;
    public bool isPremiumRequired;
}

[System.Serializable]
public class SeasonReward
{
    public string rewardName;
    public RewardType type;
    public string itemId;
    public int quantity;
    public int goldAmount;
    public int gemAmount;
    public Sprite icon;
    
    public enum RewardType
    {
        Item,
        Currency,
        Cosmetic
    }
}

public class SeasonPassManager : MonoBehaviour
{
    [Header("Season Settings")]
    public string seasonName = "Season 1";
    public int seasonNumber = 1;
    public System.DateTime seasonStartDate;
    public System.DateTime seasonEndDate;
    public int totalTiers = 100;
    
    [Header("Rewards")]
    public List<SeasonPassTier> seasonTiers;
    public SeasonPassTier premiumTrack;
    
    [Header("Player Data")]
    public int playerSeasonXP = 0;
    public int playerTier = 0;
    public bool hasPremiumPass = false;
    public List<int> claimedTiers = new List<int>();
    
    [Header("UI References")]
    public GameObject seasonPassPanel;
    public Transform tiersContainer;
    public GameObject tierItemPrefab;
    
    private const string SEASON_PASS_KEY = "SeasonPass_";
    
    public static SeasonPassManager Instance;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        LoadPlayerData();
        CheckSeasonStatus();
        CreateTierUI();
    }
    
    void LoadPlayerData()
    {
        string keyPrefix = SEASON_PASS_KEY + seasonNumber + "_";
        
        playerSeasonXP = PlayerPrefs.GetInt(keyPrefix + "XP", 0);
        playerTier = PlayerPrefs.GetInt(keyPrefix + "Tier", 0);
        hasPremiumPass = PlayerPrefs.GetInt(keyPrefix + "Premium", 0) == 1;
        
        // Load claimed tiers
        string claimedTiersString = PlayerPrefs.GetString(keyPrefix + "ClaimedTiers", "");
        if (!string.IsNullOrEmpty(claimedTiersString))
        {
            string[] tierStrings = claimedTiersString.Split(',');
            claimedTiers.Clear();
            foreach (string tierString in tierStrings)
            {
                if (int.TryParse(tierString, out int tier))
                {
                    claimedTiers.Add(tier);
                }
            }
        }
    }
    
    void SavePlayerData()
    {
        string keyPrefix = SEASON_PASS_KEY + seasonNumber + "_";
        
        PlayerPrefs.SetInt(keyPrefix + "XP", playerSeasonXP);
        PlayerPrefs.SetInt(keyPrefix + "Tier", playerTier);
        PlayerPrefs.SetInt(keyPrefix + "Premium", hasPremiumPass ? 1 : 0);
        
        // Save claimed tiers
        string claimedTiersString = string.Join(",", claimedTiers);
        PlayerPrefs.SetString(keyPrefix + "ClaimedTiers", claimedTiersString);
        
        PlayerPrefs.Save();
    }
    
    void CheckSeasonStatus()
    {
        System.DateTime now = System.DateTime.Now;
        
        if (now < seasonStartDate)
        {
            Debug.Log("Season has not started yet");
        }
        else if (now > seasonEndDate)
        {
            Debug.Log("Season has ended");
            // Could trigger season end logic here
        }
        else
        {
            Debug.Log("Season is active");
        }
    }
    
    void CreateTierUI()
    {
        if (tiersContainer == null || tierItemPrefab == null) return;
        
        // Clear existing items
        foreach (Transform child in tiersContainer)
        {
            Destroy(child.gameObject);
        }
        
        // Create UI for each tier
        for (int i = 0; i < seasonTiers.Count; i++)
        {
            GameObject tierObject = Instantiate(tierItemPrefab, tiersContainer);
            SeasonTierUI tierUI = tierObject.GetComponent<SeasonTierUI>();
            
            if (tierUI != null)
            {
                SeasonPassTier tier = seasonTiers[i];
                bool isUnlocked = playerTier >= tier.tierNumber;
                bool isClaimed = claimedTiers.Contains(tier.tierNumber);
                bool canClaim = isUnlocked && !isClaimed;
                
                tierUI.Initialize(tier, isUnlocked, isClaimed, canClaim, hasPremiumPass);
            }
        }
    }
    
    public void AddSeasonXP(int xp)
    {
        if (IsSeasonActive())
        {
            playerSeasonXP += xp;
            UpdateTier();
            SavePlayerData();
            CreateTierUI(); // Refresh UI
            
            // Send analytics
            if (AnalyticsManager.Instance != null)
            {
                Dictionary<string, object> parameters = new Dictionary<string, object>
                {
                    {"xp_gained", xp},
                    {"total_xp", playerSeasonXP},
                    {"current_tier", playerTier}
                };
                AnalyticsManager.Instance.SendEvent("season_xp_gained", parameters);
            }
        }
    }
    
    void UpdateTier()
    {
        int newTier = 0;
        foreach (SeasonPassTier tier in seasonTiers)
        {
            if (playerSeasonXP >= tier.requiredXP)
            {
                newTier = tier.tierNumber;
            }
            else
            {
                break;
            }
        }
        
        if (newTier > playerTier)
        {
            playerTier = newTier;
            Debug.Log("Player reached tier " + playerTier);
            
            // Send analytics
            if (AnalyticsManager.Instance != null)
            {
                Dictionary<string, object> parameters = new Dictionary<string, object>
                {
                    {"new_tier", playerTier}
                };
                AnalyticsManager.Instance.SendEvent("season_tier_reached", parameters);
            }
        }
    }
    
    public void ClaimTierRewards(int tierNumber)
    {
        SeasonPassTier tier = seasonTiers.Find(t => t.tierNumber == tierNumber);
        if (tier == null) return;
        
        // Check if player can claim this tier
        if (playerTier < tierNumber || claimedTiers.Contains(tierNumber))
        {
            Debug.LogWarning("Cannot claim tier " + tierNumber);
            return;
        }
        
        // Grant free rewards
        GrantRewards(tier.freeRewards);
        
        // Grant premium rewards if player has premium pass
        if (hasPremiumPass && tier.premiumRewards != null)
        {
            GrantRewards(tier.premiumRewards);
        }
        
        // Mark as claimed
        claimedTiers.Add(tierNumber);
        SavePlayerData();
        CreateTierUI(); // Refresh UI
        
        // Show notification
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Season Rewards", 
                "Tier " + tierNumber + " rewards claimed!");
        }
    }
    
    void GrantRewards(List<SeasonReward> rewards)
    {
        foreach (SeasonReward reward in rewards)
        {
            switch (reward.type)
            {
                case SeasonReward.RewardType.Currency:
                    if (reward.goldAmount > 0 && EconomyManager.Instance != null)
                    {
                        EconomyManager.Instance.AddCurrency(EconomyManager.CurrencyType.Gold, reward.goldAmount);
                    }
                    if (reward.gemAmount > 0 && EconomyManager.Instance != null)
                    {
                        EconomyManager.Instance.AddCurrency(EconomyManager.CurrencyType.Gems, reward.gemAmount);
                    }
                    break;
                    
                case SeasonReward.RewardType.Item:
                    if (ItemSystem.Instance != null)
                    {
                        ItemSystem.Instance.AddItem(reward.itemId, reward.quantity);
                    }
                    break;
                    
                case SeasonReward.RewardType.Cosmetic:
                    // Handle cosmetic rewards
                    if (ItemSystem.Instance != null)
                    {
                        ItemSystem.Instance.AddItem(reward.itemId, reward.quantity);
                    }
                    break;
            }
        }
    }
    
    public void PurchasePremiumPass()
    {
        // In a real implementation, this would connect to a payment system
        // For now, we'll simulate the purchase
        
        if (EconomyManager.Instance != null && 
            EconomyManager.Instance.HasCurrency(EconomyManager.CurrencyType.Gems, 1000))
        {
            if (EconomyManager.Instance.SpendCurrency(EconomyManager.CurrencyType.Gems, 1000))
            {
                hasPremiumPass = true;
                SavePlayerData();
                CreateTierUI(); // Refresh UI
                
                // Show notification
                if (NotificationManager.Instance != null)
                {
                    NotificationManager.Instance.ShowSuccess("Premium Pass", 
                        "Season Pass Premium purchased!");
                }
                
                // Send analytics
                if (AnalyticsManager.Instance != null)
                {
                    AnalyticsManager.Instance.SendEvent("season_pass_purchased");
                }
            }
        }
        else
        {
            // Not enough gems
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowError("Purchase Failed", 
                    "Not enough gems to purchase Premium Pass");
            }
        }
    }
    
    public bool IsSeasonActive()
    {
        System.DateTime now = System.DateTime.Now;
        return now >= seasonStartDate && now <= seasonEndDate;
    }
    
    public int GetPlayerSeasonXP()
    {
        return playerSeasonXP;
    }
    
    public int GetPlayerTier()
    {
        return playerTier;
    }
    
    public bool HasPremiumPass()
    {
        return hasPremiumPass;
    }
    
    public System.DateTime GetSeasonEndDate()
    {
        return seasonEndDate;
    }
    
    public System.TimeSpan GetTimeRemaining()
    {
        return seasonEndDate - System.DateTime.Now;
    }
    
    public void ShowSeasonPassPanel()
    {
        if (seasonPassPanel != null)
        {
            seasonPassPanel.SetActive(true);
        }
    }
    
    public void HideSeasonPassPanel()
    {
        if (seasonPassPanel != null)
        {
            seasonPassPanel.SetActive(false);
        }
    }
}