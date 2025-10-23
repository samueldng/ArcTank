using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Challenge
{
    public string id;
    public string name;
    public string description;
    public ChallengeType type;
    public ChallengeRequirement requirement;
    public ChallengeReward reward;
    public System.DateTime startDate;
    public System.DateTime endDate;
    public int progress;
    public int targetProgress;
    public bool isCompleted;
    public bool isClaimed;
    
    public enum ChallengeType
    {
        Daily,
        Weekly,
        Event,
        Achievement
    }
    
    public enum ChallengeRequirement
    {
        MatchesPlayed,
        MatchesWon,
        TotalScore,
        Kills,
        DamageDealt,
        ItemsCollected,
        ConsecutiveWins
    }
}

[System.Serializable]
public class ChallengeReward
{
    public int goldReward;
    public int gemReward;
    public string itemId;
    public int itemQuantity;
    public int xpReward;
}

public class ChallengeManager : MonoBehaviour
{
    [Header("Challenge Settings")]
    public List<Challenge> activeChallenges;
    public List<Challenge> completedChallenges;
    public float refreshInterval = 3600f; // 1 hour
    
    [Header("UI References")]
    public GameObject challengesPanel;
    public Transform challengesContainer;
    public GameObject challengeItemPrefab;
    
    private float lastRefreshTime;
    
    public static ChallengeManager Instance;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        LoadChallenges();
        RefreshChallenges();
    }
    
    void Update()
    {
        if (Time.time - lastRefreshTime > refreshInterval)
        {
            RefreshChallenges();
            lastRefreshTime = Time.time;
        }
    }
    
    void LoadChallenges()
    {
        // In a real implementation, this would load from a server or configuration
        // For now, we'll create some sample challenges
        CreateSampleChallenges();
    }
    
    void CreateSampleChallenges()
    {
        System.DateTime now = System.DateTime.Now;
        
        // Daily challenge
        Challenge dailyChallenge = new Challenge
        {
            id = "daily_1",
            name = "Daily Match Player",
            description = "Play 3 matches today",
            type = Challenge.ChallengeType.Daily,
            requirement = Challenge.ChallengeRequirement.MatchesPlayed,
            targetProgress = 3,
            startDate = now.Date,
            endDate = now.Date.AddDays(1).AddSeconds(-1),
            reward = new ChallengeReward
            {
                goldReward = 100,
                gemReward = 10
            }
        };
        activeChallenges.Add(dailyChallenge);
        
        // Weekly challenge
        Challenge weeklyChallenge = new Challenge
        {
            id = "weekly_1",
            name = "Weekly Winner",
            description = "Win 5 matches this week",
            type = Challenge.ChallengeType.Weekly,
            requirement = Challenge.ChallengeRequirement.MatchesWon,
            targetProgress = 5,
            startDate = now.Date.AddDays(-(int)now.DayOfWeek),
            endDate = now.Date.AddDays(7 - (int)now.DayOfWeek).AddSeconds(-1),
            reward = new ChallengeReward
            {
                goldReward = 500,
                gemReward = 50,
                itemId = "weapon_fireblast",
                itemQuantity = 1
            }
        };
        activeChallenges.Add(weeklyChallenge);
        
        // Event challenge
        Challenge eventChallenge = new Challenge
        {
            id = "event_1",
            name = "High Scorer",
            description = "Score 1000 points in a single match",
            type = Challenge.ChallengeType.Event,
            requirement = Challenge.ChallengeRequirement.TotalScore,
            targetProgress = 1000,
            startDate = now.Date,
            endDate = now.Date.AddDays(7),
            reward = new ChallengeReward
            {
                goldReward = 1000,
                gemReward = 100,
                xpReward = 500
            }
        };
        activeChallenges.Add(eventChallenge);
    }
    
    void RefreshChallenges()
    {
        System.DateTime now = System.DateTime.Now;
        List<Challenge> challengesToRemove = new List<Challenge>();
        
        // Check for expired challenges
        foreach (Challenge challenge in activeChallenges)
        {
            if (now > challenge.endDate)
            {
                challengesToRemove.Add(challenge);
            }
        }
        
        // Remove expired challenges
        foreach (Challenge challenge in challengesToRemove)
        {
            activeChallenges.Remove(challenge);
            if (!challenge.isCompleted)
            {
                completedChallenges.Add(challenge);
            }
        }
        
        // Add new daily/weekly challenges if needed
        AddRecurringChallenges();
        
        // Update UI
        CreateChallengeUI();
    }
    
    void AddRecurringChallenges()
    {
        System.DateTime now = System.DateTime.Now;
        
        // Check if we need new daily challenges
        bool hasDailyChallenge = activeChallenges.Exists(c => c.type == Challenge.ChallengeType.Daily);
        if (!hasDailyChallenge)
        {
            // Add new daily challenge
            Challenge newDaily = new Challenge
            {
                id = "daily_" + System.DateTime.Now.ToString("yyyyMMdd"),
                name = "Daily Challenger",
                description = "Play 2 matches today",
                type = Challenge.ChallengeType.Daily,
                requirement = Challenge.ChallengeRequirement.MatchesPlayed,
                targetProgress = 2,
                startDate = now.Date,
                endDate = now.Date.AddDays(1).AddSeconds(-1),
                reward = new ChallengeReward
                {
                    goldReward = 150,
                    gemReward = 15
                }
            };
            activeChallenges.Add(newDaily);
        }
        
        // Check if we need new weekly challenges
        bool hasWeeklyChallenge = activeChallenges.Exists(c => c.type == Challenge.ChallengeType.Weekly);
        if (!hasWeeklyChallenge)
        {
            // Add new weekly challenge
            Challenge newWeekly = new Challenge
            {
                id = "weekly_" + System.DateTime.Now.ToString("yyyyMMww"),
                name = "Weekly Warrior",
                description = "Win 3 matches this week",
                type = Challenge.ChallengeType.Weekly,
                requirement = Challenge.ChallengeRequirement.MatchesWon,
                targetProgress = 3,
                startDate = now.Date.AddDays(-(int)now.DayOfWeek),
                endDate = now.Date.AddDays(7 - (int)now.DayOfWeek).AddSeconds(-1),
                reward = new ChallengeReward
                {
                    goldReward = 300,
                    gemReward = 30
                }
            };
            activeChallenges.Add(newWeekly);
        }
    }
    
    void CreateChallengeUI()
    {
        if (challengesContainer == null || challengeItemPrefab == null) return;
        
        // Clear existing items
        foreach (Transform child in challengesContainer)
        {
            Destroy(child.gameObject);
        }
        
        // Create UI for each challenge
        foreach (Challenge challenge in activeChallenges)
        {
            GameObject challengeObject = Instantiate(challengeItemPrefab, challengesContainer);
            ChallengeUI challengeUI = challengeObject.GetComponent<ChallengeUI>();
            
            if (challengeUI != null)
            {
                challengeUI.Initialize(challenge);
            }
        }
    }
    
    public void UpdateChallengeProgress(Challenge.ChallengeRequirement requirement, int amount = 1)
    {
        foreach (Challenge challenge in activeChallenges)
        {
            if (challenge.requirement == requirement && !challenge.isCompleted)
            {
                challenge.progress += amount;
                
                if (challenge.progress >= challenge.targetProgress)
                {
                    CompleteChallenge(challenge);
                }
                
                // Update UI
                CreateChallengeUI();
            }
        }
    }
    
    void CompleteChallenge(Challenge challenge)
    {
        challenge.isCompleted = true;
        challenge.progress = challenge.targetProgress;
        
        Debug.Log("Challenge completed: " + challenge.name);
        
        // Send notification
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Challenge Complete", 
                "You completed: " + challenge.name);
        }
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"challenge_id", challenge.id},
                {"challenge_name", challenge.name}
            };
            AnalyticsManager.Instance.SendEvent("challenge_completed", parameters);
        }
    }
    
    public void ClaimChallengeReward(Challenge challenge)
    {
        if (!challenge.isCompleted || challenge.isClaimed) return;
        
        // Grant rewards
        GrantChallengeReward(challenge.reward);
        
        // Mark as claimed
        challenge.isClaimed = true;
        
        // Move to completed list
        activeChallenges.Remove(challenge);
        completedChallenges.Add(challenge);
        
        // Update UI
        CreateChallengeUI();
        
        // Send notification
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Reward Claimed", 
                "Challenge reward received!");
        }
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"challenge_id", challenge.id},
                {"challenge_name", challenge.name}
            };
            AnalyticsManager.Instance.SendEvent("challenge_reward_claimed", parameters);
        }
    }
    
    void GrantChallengeReward(ChallengeReward reward)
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
        
        // Grant items
        if (!string.IsNullOrEmpty(reward.itemId) && ItemSystem.Instance != null)
        {
            ItemSystem.Instance.AddItem(reward.itemId, reward.itemQuantity);
        }
        
        // Grant XP
        if (reward.xpReward > 0)
        {
            // Add to player XP
            int currentXP = PlayerPrefs.GetInt(GameConstants.PP_PLAYER_XP, 0);
            PlayerPrefs.SetInt(GameConstants.PP_PLAYER_XP, currentXP + reward.xpReward);
            PlayerPrefs.Save();
        }
    }
    
    public List<Challenge> GetActiveChallenges()
    {
        return new List<Challenge>(activeChallenges);
    }
    
    public List<Challenge> GetCompletedChallenges()
    {
        return new List<Challenge>(completedChallenges);
    }
    
    public Challenge GetChallengeById(string id)
    {
        return activeChallenges.Find(c => c.id == id) ?? completedChallenges.Find(c => c.id == id);
    }
    
    public void ShowChallengesPanel()
    {
        if (challengesPanel != null)
        {
            challengesPanel.SetActive(true);
        }
    }
    
    public void HideChallengesPanel()
    {
        if (challengesPanel != null)
        {
            challengesPanel.SetActive(false);
        }
    }
    
    // Specific challenge update methods
    public void OnMatchPlayed()
    {
        UpdateChallengeProgress(Challenge.ChallengeRequirement.MatchesPlayed);
    }
    
    public void OnMatchWon()
    {
        UpdateChallengeProgress(Challenge.ChallengeRequirement.MatchesWon);
    }
    
    public void OnScoreAchieved(int score)
    {
        UpdateChallengeProgress(Challenge.ChallengeRequirement.TotalScore, score);
    }
    
    public void OnKill()
    {
        UpdateChallengeProgress(Challenge.ChallengeRequirement.Kills);
    }
    
    public void OnDamageDealt(int damage)
    {
        UpdateChallengeProgress(Challenge.ChallengeRequirement.DamageDealt, damage);
    }
    
    public void OnItemCollected()
    {
        UpdateChallengeProgress(Challenge.ChallengeRequirement.ItemsCollected);
    }
}