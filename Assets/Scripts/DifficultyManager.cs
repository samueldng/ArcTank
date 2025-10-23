using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class DifficultyLevel
{
    public string name;
    public float playerHealthMultiplier = 1f;
    public float playerDamageMultiplier = 1f;
    public float enemyHealthMultiplier = 1f;
    public float enemyDamageMultiplier = 1f;
    public float aimAssist = 0f; // 0 = no assist, 1 = full assist
    public float windEffect = 1f; // 0 = no wind, 1 = normal wind
    public float turnTimeMultiplier = 1f;
    public int aiSkillLevel = 1; // 1-5 scale
}

public class DifficultyManager : MonoBehaviour
{
    [Header("Difficulty Settings")]
    public List<DifficultyLevel> difficultyLevels;
    public int currentDifficultyIndex = 1; // Default to medium
    
    [Header("Adaptive Difficulty")]
    public bool enableAdaptiveDifficulty = false;
    public float adaptationRate = 0.1f;
    public int gamesForAdaptation = 3;
    
    private int gamesPlayed = 0;
    private float performanceRating = 0.5f; // 0-1 scale
    
    public static DifficultyManager Instance;
    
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
        LoadDifficultySettings();
        
        // Initialize with default levels if none exist
        if (difficultyLevels.Count == 0)
        {
            CreateDefaultDifficultyLevels();
        }
    }
    
    void CreateDefaultDifficultyLevels()
    {
        // Easy
        DifficultyLevel easy = new DifficultyLevel
        {
            name = "Easy",
            playerHealthMultiplier = 1.2f,
            playerDamageMultiplier = 1.1f,
            enemyHealthMultiplier = 0.8f,
            enemyDamageMultiplier = 0.8f,
            aimAssist = 0.5f,
            windEffect = 0.5f,
            turnTimeMultiplier = 1.5f,
            aiSkillLevel = 1
        };
        difficultyLevels.Add(easy);
        
        // Medium
        DifficultyLevel medium = new DifficultyLevel
        {
            name = "Medium",
            playerHealthMultiplier = 1f,
            playerDamageMultiplier = 1f,
            enemyHealthMultiplier = 1f,
            enemyDamageMultiplier = 1f,
            aimAssist = 0f,
            windEffect = 1f,
            turnTimeMultiplier = 1f,
            aiSkillLevel = 3
        };
        difficultyLevels.Add(medium);
        
        // Hard
        DifficultyLevel hard = new DifficultyLevel
        {
            name = "Hard",
            playerHealthMultiplier = 0.8f,
            playerDamageMultiplier = 0.9f,
            enemyHealthMultiplier = 1.2f,
            enemyDamageMultiplier = 1.2f,
            aimAssist = 0f,
            windEffect = 1.5f,
            turnTimeMultiplier = 0.8f,
            aiSkillLevel = 5
        };
        difficultyLevels.Add(hard);
        
        // Expert
        DifficultyLevel expert = new DifficultyLevel
        {
            name = "Expert",
            playerHealthMultiplier = 0.6f,
            playerDamageMultiplier = 0.8f,
            enemyHealthMultiplier = 1.5f,
            enemyDamageMultiplier = 1.5f,
            aimAssist = 0f,
            windEffect = 2f,
            turnTimeMultiplier = 0.6f,
            aiSkillLevel = 5
        };
        difficultyLevels.Add(expert);
    }
    
    public DifficultyLevel GetCurrentDifficulty()
    {
        if (currentDifficultyIndex >= 0 && currentDifficultyIndex < difficultyLevels.Count)
        {
            return difficultyLevels[currentDifficultyIndex];
        }
        return difficultyLevels[1]; // Default to medium
    }
    
    public void SetDifficulty(int index)
    {
        if (index >= 0 && index < difficultyLevels.Count)
        {
            currentDifficultyIndex = index;
            SaveDifficultySettings();
            Debug.Log("Difficulty set to: " + difficultyLevels[index].name);
        }
    }
    
    public void SetDifficultyByName(string name)
    {
        for (int i = 0; i < difficultyLevels.Count; i++)
        {
            if (difficultyLevels[i].name == name)
            {
                SetDifficulty(i);
                return;
            }
        }
        Debug.LogWarning("Difficulty level not found: " + name);
    }
    
    public void AdjustDifficultyBasedOnPerformance(bool playerWon, float matchDuration)
    {
        if (!enableAdaptiveDifficulty) return;
        
        gamesPlayed++;
        
        // Update performance rating
        if (playerWon)
        {
            performanceRating += adaptationRate;
        }
        else
        {
            performanceRating -= adaptationRate;
        }
        
        // Clamp performance rating
        performanceRating = Mathf.Clamp01(performanceRating);
        
        // Adjust difficulty after enough games
        if (gamesPlayed >= gamesForAdaptation)
        {
            AdjustDifficulty();
            gamesPlayed = 0;
        }
    }
    
    void AdjustDifficulty()
    {
        // Adjust based on performance
        if (performanceRating > 0.7f && currentDifficultyIndex < difficultyLevels.Count - 1)
        {
            // Player is doing well, increase difficulty
            SetDifficulty(currentDifficultyIndex + 1);
            performanceRating = 0.5f; // Reset rating
            Debug.Log("Increasing difficulty to: " + difficultyLevels[currentDifficultyIndex].name);
        }
        else if (performanceRating < 0.3f && currentDifficultyIndex > 0)
        {
            // Player is struggling, decrease difficulty
            SetDifficulty(currentDifficultyIndex - 1);
            performanceRating = 0.5f; // Reset rating
            Debug.Log("Decreasing difficulty to: " + difficultyLevels[currentDifficultyIndex].name);
        }
    }
    
    public float GetPlayerHealthMultiplier()
    {
        return GetCurrentDifficulty().playerHealthMultiplier;
    }
    
    public float GetPlayerDamageMultiplier()
    {
        return GetCurrentDifficulty().playerDamageMultiplier;
    }
    
    public float GetEnemyHealthMultiplier()
    {
        return GetCurrentDifficulty().enemyHealthMultiplier;
    }
    
    public float GetEnemyDamageMultiplier()
    {
        return GetCurrentDifficulty().enemyDamageMultiplier;
    }
    
    public float GetAimAssist()
    {
        return GetCurrentDifficulty().aimAssist;
    }
    
    public float GetWindEffect()
    {
        return GetCurrentDifficulty().windEffect;
    }
    
    public float GetTurnTimeMultiplier()
    {
        return GetCurrentDifficulty().turnTimeMultiplier;
    }
    
    public int GetAISkillLevel()
    {
        return GetCurrentDifficulty().aiSkillLevel;
    }
    
    void LoadDifficultySettings()
    {
        currentDifficultyIndex = PlayerPrefs.GetInt("DifficultyIndex", 1);
    }
    
    void SaveDifficultySettings()
    {
        PlayerPrefs.SetInt("DifficultyIndex", currentDifficultyIndex);
        PlayerPrefs.Save();
    }
    
    public List<string> GetDifficultyNames()
    {
        List<string> names = new List<string>();
        foreach (DifficultyLevel level in difficultyLevels)
        {
            names.Add(level.name);
        }
        return names;
    }
    
    public int GetCurrentDifficultyIndex()
    {
        return currentDifficultyIndex;
    }
}