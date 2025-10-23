using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Achievement
{
    public string id;
    public string name;
    public string description;
    public bool isUnlocked;
    public int progress;
    public int targetProgress;
    public string rewardType; // "gold", "gems", "item"
    public string rewardId; // item id if rewardType is "item"
    public int rewardAmount;
    
    public Achievement(string id, string name, string description, int targetProgress)
    {
        this.id = id;
        this.name = name;
        this.description = description;
        this.targetProgress = targetProgress;
        this.progress = 0;
        this.isUnlocked = false;
    }
    
    public float GetProgressPercentage()
    {
        if (targetProgress <= 0) return 100f;
        return (float)progress / targetProgress * 100f;
    }
    
    public bool IsCompleted()
    {
        return progress >= targetProgress;
    }
}

public class AchievementSystem : MonoBehaviour
{
    [Header("Achievements")]
    public List<Achievement> achievements;
    
    [Header("References")]
    public EconomyManager economyManager;
    public ItemSystem itemSystem;
    
    public static AchievementSystem Instance;
    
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
        InitializeAchievements();
    }
    
    void InitializeAchievements()
    {
        // Create sample achievements
        achievements = new List<Achievement>
        {
            new Achievement("first_win", "First Victory", "Win your first match", 1),
            new Achievement("ten_matches", "Battle Ready", "Play 10 matches", 10),
            new Achievement("hundred_kills", "Sharpshooter", "Eliminate 100 enemies", 100),
            new Achievement("no_damage", "Untouchable", "Win a match without taking damage", 1),
            new Achievement("quick_win", "Speed Demon", "Win a match in under 2 minutes", 1),
            new Achievement("collector", "Collector", "Collect 50 items", 50),
            new Achievement("rich", "Rich Player", "Accumulate 5000 gold", 5000),
            new Achievement("generous", "Generous", "Give away 10 items", 10)
        };
        
        // Load saved achievement progress
        LoadAchievements();
    }
    
    void LoadAchievements()
    {
        foreach (Achievement achievement in achievements)
        {
            achievement.progress = PlayerPrefs.GetInt("Achievement_" + achievement.id + "_Progress", 0);
            achievement.isUnlocked = PlayerPrefs.GetInt("Achievement_" + achievement.id + "_Unlocked", 0) == 1;
        }
    }
    
    void SaveAchievements()
    {
        foreach (Achievement achievement in achievements)
        {
            PlayerPrefs.SetInt("Achievement_" + achievement.id + "_Progress", achievement.progress);
            PlayerPrefs.SetInt("Achievement_" + achievement.id + "_Unlocked", achievement.isUnlocked ? 1 : 0);
        }
        PlayerPrefs.Save();
    }
    
    public void IncrementProgress(string achievementId, int amount = 1)
    {
        Achievement achievement = achievements.Find(a => a.id == achievementId);
        if (achievement != null && !achievement.isUnlocked)
        {
            achievement.progress += amount;
            
            // Check if achievement is completed
            if (achievement.IsCompleted())
            {
                UnlockAchievement(achievement);
            }
            
            // Save progress
            SaveAchievements();
        }
    }
    
    void UnlockAchievement(Achievement achievement)
    {
        achievement.isUnlocked = true;
        Debug.Log("Achievement unlocked: " + achievement.name);
        
        // Grant reward
        GrantAchievementReward(achievement);
        
        // Notify UI
        // OnAchievementUnlocked?.Invoke(achievement);
    }
    
    void GrantAchievementReward(Achievement achievement)
    {
        switch (achievement.rewardType)
        {
            case "gold":
                if (economyManager != null)
                    economyManager.AddCurrency(EconomyManager.CurrencyType.Gold, achievement.rewardAmount);
                break;
            case "gems":
                if (economyManager != null)
                    economyManager.AddCurrency(EconomyManager.CurrencyType.Gems, achievement.rewardAmount);
                break;
            case "item":
                if (itemSystem != null)
                    itemSystem.AddItem(achievement.rewardId, achievement.rewardAmount);
                break;
        }
        
        Debug.Log("Reward granted for achievement: " + achievement.name);
    }
    
    public Achievement GetAchievement(string id)
    {
        return achievements.Find(a => a.id == id);
    }
    
    public List<Achievement> GetLockedAchievements()
    {
        return achievements.FindAll(a => !a.isUnlocked);
    }
    
    public List<Achievement> GetUnlockedAchievements()
    {
        return achievements.FindAll(a => a.isUnlocked);
    }
    
    public float GetOverallProgress()
    {
        if (achievements.Count == 0) return 0f;
        
        int unlockedCount = achievements.FindAll(a => a.isUnlocked).Count;
        return (float)unlockedCount / achievements.Count * 100f;
    }
    
    void OnApplicationQuit()
    {
        SaveAchievements();
    }
    
    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            SaveAchievements();
        }
    }
}