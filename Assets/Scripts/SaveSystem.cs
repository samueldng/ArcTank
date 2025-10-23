using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

[System.Serializable]
public class SaveData
{
    // Player Progress
    public string playerName;
    public int playerLevel;
    public float playerXP;
    
    // Economy
    public int gold;
    public int gems;
    
    // Inventory
    public SerializableItem[] inventory;
    
    // Achievements
    public SerializableAchievement[] achievements;
    
    // Statistics
    public int totalMatchesPlayed;
    public int totalMatchesWon;
    public float totalPlayTime;
    
    // Settings
    public bool fullscreen;
    public float musicVolume;
    public float sfxVolume;
}

[System.Serializable]
public class SerializableItem
{
    public string itemId;
    public int quantity;
    
    public SerializableItem(string id, int qty)
    {
        itemId = id;
        quantity = qty;
    }
}

[System.Serializable]
public class SerializableAchievement
{
    public string achievementId;
    public int progress;
    public bool isUnlocked;
    
    public SerializableAchievement(string id, int progress, bool unlocked)
    {
        achievementId = id;
        this.progress = progress;
        isUnlocked = unlocked;
    }
}

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance;
    
    private const string SAVE_FOLDER = "/saves/";
    private const string SAVE_FILE = "save.dat";
    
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
    
    public void SaveGame()
    {
        // Create save data
        SaveData saveData = new SaveData();
        
        // Collect data from various systems
        CollectPlayerData(saveData);
        CollectEconomyData(saveData);
        CollectInventoryData(saveData);
        CollectAchievementData(saveData);
        CollectStatisticsData(saveData);
        CollectSettingsData(saveData);
        
        // Save to file
        SaveToFile(saveData);
        
        // Show notification
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Game Saved", "Your progress has been saved successfully.");
        }
        
        Debug.Log("Game saved successfully");
    }
    
    public bool LoadGame()
    {
        // Load from file
        SaveData saveData = LoadFromFile();
        
        if (saveData == null)
        {
            Debug.Log("No save file found");
            return false;
        }
        
        // Apply data to various systems
        ApplyPlayerData(saveData);
        ApplyEconomyData(saveData);
        ApplyInventoryData(saveData);
        ApplyAchievementData(saveData);
        ApplyStatisticsData(saveData);
        ApplySettingsData(saveData);
        
        Debug.Log("Game loaded successfully");
        return true;
    }
    
    void CollectPlayerData(SaveData saveData)
    {
        saveData.playerName = PlayerPrefs.GetString(GameConstants.PP_PLAYER_NAME, "Player");
        saveData.playerLevel = PlayerPrefs.GetInt(GameConstants.PP_PLAYER_LEVEL, 1);
        saveData.playerXP = PlayerPrefs.GetFloat(GameConstants.PP_PLAYER_XP, 0f);
    }
    
    void CollectEconomyData(SaveData saveData)
    {
        saveData.gold = PlayerPrefs.GetInt(GameConstants.PP_GOLD, GameConstants.STARTING_GOLD);
        saveData.gems = PlayerPrefs.GetInt(GameConstants.PP_GEMS, GameConstants.STARTING_GEMS);
    }
    
    void CollectInventoryData(SaveData saveData)
    {
        // This would typically interface with ItemSystem
        // For now, we'll create an empty array
        saveData.inventory = new SerializableItem[0];
    }
    
    void CollectAchievementData(SaveData saveData)
    {
        // This would typically interface with AchievementSystem
        // For now, we'll create an empty array
        saveData.achievements = new SerializableAchievement[0];
    }
    
    void CollectStatisticsData(SaveData saveData)
    {
        // This would typically interface with StatisticsManager
        saveData.totalMatchesPlayed = PlayerPrefs.GetInt("TotalMatchesPlayed", 0);
        saveData.totalMatchesWon = PlayerPrefs.GetInt("TotalMatchesWon", 0);
        saveData.totalPlayTime = PlayerPrefs.GetFloat("TotalPlayTime", 0f);
    }
    
    void CollectSettingsData(SaveData saveData)
    {
        // This would typically interface with ConfigManager
        saveData.fullscreen = PlayerPrefs.GetInt(GameConstants.PP_FULLSCREEN, 1) == 1;
        saveData.musicVolume = PlayerPrefs.GetFloat(GameConstants.PP_MUSIC_VOLUME, 0.8f);
        saveData.sfxVolume = PlayerPrefs.GetFloat(GameConstants.PP_SFX_VOLUME, 0.8f);
    }
    
    void ApplyPlayerData(SaveData saveData)
    {
        PlayerPrefs.SetString(GameConstants.PP_PLAYER_NAME, saveData.playerName);
        PlayerPrefs.SetInt(GameConstants.PP_PLAYER_LEVEL, saveData.playerLevel);
        PlayerPrefs.SetFloat(GameConstants.PP_PLAYER_XP, saveData.playerXP);
    }
    
    void ApplyEconomyData(SaveData saveData)
    {
        PlayerPrefs.SetInt(GameConstants.PP_GOLD, saveData.gold);
        PlayerPrefs.SetInt(GameConstants.PP_GEMS, saveData.gems);
    }
    
    void ApplyInventoryData(SaveData saveData)
    {
        // This would typically interface with ItemSystem
    }
    
    void ApplyAchievementData(SaveData saveData)
    {
        // This would typically interface with AchievementSystem
    }
    
    void ApplyStatisticsData(SaveData saveData)
    {
        // This would typically interface with StatisticsManager
        PlayerPrefs.SetInt("TotalMatchesPlayed", saveData.totalMatchesPlayed);
        PlayerPrefs.SetInt("TotalMatchesWon", saveData.totalMatchesWon);
        PlayerPrefs.SetFloat("TotalPlayTime", saveData.totalPlayTime);
    }
    
    void ApplySettingsData(SaveData saveData)
    {
        // This would typically interface with ConfigManager
        PlayerPrefs.SetInt(GameConstants.PP_FULLSCREEN, saveData.fullscreen ? 1 : 0);
        PlayerPrefs.SetFloat(GameConstants.PP_MUSIC_VOLUME, saveData.musicVolume);
        PlayerPrefs.SetFloat(GameConstants.PP_SFX_VOLUME, saveData.sfxVolume);
    }
    
    void SaveToFile(SaveData saveData)
    {
        // Create save folder if it doesn't exist
        string savePath = Application.persistentDataPath + SAVE_FOLDER;
        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
        }
        
        // Serialize and save
        BinaryFormatter formatter = new BinaryFormatter();
        string fullPath = savePath + SAVE_FILE;
        
        FileStream stream = new FileStream(fullPath, FileMode.Create);
        formatter.Serialize(stream, saveData);
        stream.Close();
    }
    
    SaveData LoadFromFile()
    {
        string fullPath = Application.persistentDataPath + SAVE_FOLDER + SAVE_FILE;
        
        if (File.Exists(fullPath))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(fullPath, FileMode.Open);
            
            SaveData saveData = formatter.Deserialize(stream) as SaveData;
            stream.Close();
            
            return saveData;
        }
        else
        {
            return null;
        }
    }
    
    public bool SaveFileExists()
    {
        string fullPath = Application.persistentDataPath + SAVE_FOLDER + SAVE_FILE;
        return File.Exists(fullPath);
    }
    
    public void DeleteSaveFile()
    {
        string fullPath = Application.persistentDataPath + SAVE_FOLDER + SAVE_FILE;
        
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            Debug.Log("Save file deleted");
        }
    }
}