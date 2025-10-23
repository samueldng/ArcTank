using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class DailyReward
{
    public string dayName;
    public int goldReward;
    public int gemReward;
    public string itemId;
    public int itemQuantity;
    public Sprite icon;
}

public class DailyRewardsManager : MonoBehaviour
{
    [Header("Daily Rewards Settings")]
    public List<DailyReward> dailyRewards;
    public float resetTimeHours = 0f; // Reset at midnight by default
    
    [Header("UI References")]
    public GameObject rewardsPanel;
    public Transform rewardsContainer;
    public GameObject rewardItemPrefab;
    
    private int currentStreak = 0;
    private System.DateTime lastClaimDate;
    private bool rewardsReady = false;
    
    public static DailyRewardsManager Instance;
    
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
        CheckRewardsAvailability();
        CreateRewardUI();
    }
    
    void LoadPlayerData()
    {
        currentStreak = PlayerPrefs.GetInt("DailyRewardStreak", 0);
        string lastClaimString = PlayerPrefs.GetString("DailyRewardLastClaim", "");
        
        if (!string.IsNullOrEmpty(lastClaimString))
        {
            if (System.DateTime.TryParse(lastClaimString, out System.DateTime parsedDate))
            {
                lastClaimDate = parsedDate;
            }
        }
    }
    
    void SavePlayerData()
    {
        PlayerPrefs.SetInt("DailyRewardStreak", currentStreak);
        PlayerPrefs.SetString("DailyRewardLastClaim", lastClaimDate.ToString());
        PlayerPrefs.Save();
    }
    
    void CheckRewardsAvailability()
    {
        System.DateTime now = System.DateTime.Now;
        System.DateTime today = now.Date;
        System.DateTime lastClaimDay = lastClaimDate.Date;
        
        System.TimeSpan difference = today - lastClaimDay;
        
        if (difference.TotalDays > 1)
        {
            // Reset streak if missed a day
            currentStreak = 0;
        }
        else if (difference.TotalDays == 1)
        {
            // Continue streak
            currentStreak = Mathf.Min(currentStreak + 1, dailyRewards.Count - 1);
        }
        else if (difference.TotalDays == 0)
        {
            // Already claimed today
            rewardsReady = false;
            return;
        }
        
        rewardsReady = true;
    }
    
    void CreateRewardUI()
    {
        if (rewardsContainer == null || rewardItemPrefab == null) return;
        
        // Clear existing items
        foreach (Transform child in rewardsContainer)
        {
            Destroy(child.gameObject);
        }
        
        // Create UI for each reward
        for (int i = 0; i < dailyRewards.Count; i++)
        {
            GameObject rewardObject = Instantiate(rewardItemPrefab, rewardsContainer);
            DailyRewardUI rewardUI = rewardObject.GetComponent<DailyRewardUI>();
            
            if (rewardUI != null)
            {
                bool isCurrentDay = (i == currentStreak);
                bool isClaimed = !rewardsReady && i <= currentStreak;
                bool isUpcoming = i > currentStreak;
                
                rewardUI.Initialize(dailyRewards[i], i + 1, isCurrentDay, isClaimed, isUpcoming);
            }
        }
    }
    
    public void ClaimDailyReward()
    {
        if (!rewardsReady) return;
        
        int rewardIndex = Mathf.Min(currentStreak, dailyRewards.Count - 1);
        DailyReward reward = dailyRewards[rewardIndex];
        
        // Grant rewards
        GrantReward(reward);
        
        // Update player data
        lastClaimDate = System.DateTime.Now;
        rewardsReady = false;
        SavePlayerData();
        
        // Update UI
        CreateRewardUI();
        
        // Show notification
        if (NotificationManager.Instance != null)
        {
            string message = $"You received {reward.goldReward} gold";
            if (reward.gemReward > 0) message += $", {reward.gemReward} gems";
            if (!string.IsNullOrEmpty(reward.itemId)) message += $" and {reward.itemQuantity}x {reward.itemId}";
            
            NotificationManager.Instance.ShowSuccess("Daily Reward", message);
        }
        
        Debug.Log("Daily reward claimed: Day " + (rewardIndex + 1));
    }
    
    void GrantReward(DailyReward reward)
    {
        // Grant gold
        if (reward.goldReward > 0 && EconomyManager.Instance != null)
        {
            EconomyManager.Instance.AddCurrency(EconomyManager.CurrencyType.Gold, reward.goldReward);
        }
        
        // Grant gems
        if (reward.gemReward > 0 && EconomyManager.Instance != null)
        {
            EconomyManager.Instance.AddCurrency(EconomyManager.CurrencyType.Gems, reward.gemReward);
        }
        
        // Grant item
        if (!string.IsNullOrEmpty(reward.itemId) && ItemSystem.Instance != null)
        {
            ItemSystem.Instance.AddItem(reward.itemId, reward.itemQuantity);
        }
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"day", currentStreak + 1},
                {"gold", reward.goldReward},
                {"gems", reward.gemReward},
                {"item", reward.itemId},
                {"quantity", reward.itemQuantity}
            };
            AnalyticsManager.Instance.SendEvent("daily_reward_claimed", parameters);
        }
    }
    
    public bool AreRewardsReady()
    {
        return rewardsReady;
    }
    
    public int GetCurrentStreak()
    {
        return currentStreak + 1; // 1-based for display
    }
    
    public int GetMaxStreak()
    {
        return dailyRewards.Count;
    }
    
    public System.DateTime GetNextRewardTime()
    {
        System.DateTime now = System.DateTime.Now;
        System.DateTime nextReset = now.Date.AddDays(1).AddHours(resetTimeHours);
        
        if (now.Hour >= resetTimeHours)
        {
            nextReset = nextReset.AddDays(1);
        }
        
        return nextReset;
    }
    
    public System.TimeSpan GetTimeUntilNextReward()
    {
        return GetNextRewardTime() - System.DateTime.Now;
    }
    
    public void ShowRewardsPanel()
    {
        if (rewardsPanel != null)
        {
            rewardsPanel.SetActive(true);
        }
    }
    
    public void HideRewardsPanel()
    {
        if (rewardsPanel != null)
        {
            rewardsPanel.SetActive(false);
        }
    }
    
    // Initialize with default rewards if none exist
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void InitializeDefaultRewards()
    {
        // This would be called to set up default rewards if needed
    }
}