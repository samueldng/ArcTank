using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class CloudSaveData
{
    public string playerId;
    public string playerName;
    public int playerLevel;
    public float playerXP;
    public int gold;
    public int gems;
    public List<SerializableItem> inventory;
    public List<SerializableAchievement> achievements;
    public float totalPlayTime;
    public int totalMatchesPlayed;
    public int totalMatchesWon;
    public string lastSaveTime;
    
    public CloudSaveData()
    {
        inventory = new List<SerializableItem>();
        achievements = new List<SerializableAchievement>();
    }
}

public class CloudSaveManager : MonoBehaviour
{
    [Header("Cloud Settings")]
    public bool enableCloudSave = true;
    public float autoSaveInterval = 300f; // 5 minutes
    public bool saveOnApplicationPause = true;
    public bool saveOnLevelComplete = true;
    
    [Header("Service Settings")]
    public string serviceUrl = "https://your-game-api.com/save";
    public string apiKey = "your-api-key";
    
    private float lastSaveTime;
    private bool isSaving = false;
    private CloudSaveData localSaveData;
    
    public static CloudSaveManager Instance;
    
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
        if (enableCloudSave)
        {
            // Start auto-save coroutine
            StartCoroutine(AutoSaveCoroutine());
            
            // Load initial data
            LoadLocalData();
        }
    }
    
    void OnApplicationPause(bool pauseStatus)
    {
        if (enableCloudSave && saveOnApplicationPause && !pauseStatus)
        {
            SaveToCloud();
        }
    }
    
    void OnApplicationQuit()
    {
        if (enableCloudSave)
        {
            SaveToCloud();
        }
    }
    
    IEnumerator AutoSaveCoroutine()
    {
        while (enableCloudSave)
        {
            if (Time.time - lastSaveTime >= autoSaveInterval)
            {
                SaveToCloud();
            }
            yield return new WaitForSeconds(1f);
        }
    }
    
    public void SaveToCloud()
    {
        if (!enableCloudSave || isSaving) return;
        
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            Debug.LogWarning("No internet connection. Save deferred.");
            return;
        }
        
        isSaving = true;
        lastSaveTime = Time.time;
        
        // Update local data
        UpdateLocalSaveData();
        
        // In a real implementation, you would send this to your cloud service
        // For now, we'll simulate the process
        StartCoroutine(SimulateCloudSave());
    }
    
    IEnumerator SimulateCloudSave()
    {
        // Simulate network delay
        yield return new WaitForSeconds(Random.Range(0.5f, 2f));
        
        // Simulate success/failure
        bool success = Random.Range(0, 100) > 5; // 95% success rate
        
        if (success)
        {
            Debug.Log("Cloud save successful");
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowSuccess("Cloud Save", "Game progress saved to cloud");
            }
        }
        else
        {
            Debug.LogWarning("Cloud save failed");
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowWarning("Cloud Save", "Failed to save progress to cloud");
            }
        }
        
        isSaving = false;
    }
    
    public void LoadFromCloud()
    {
        if (!enableCloudSave) return;
        
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            Debug.LogWarning("No internet connection. Cannot load from cloud.");
            return;
        }
        
        // In a real implementation, you would load from your cloud service
        // For now, we'll simulate the process
        StartCoroutine(SimulateCloudLoad());
    }
    
    IEnumerator SimulateCloudLoad()
    {
        // Simulate network delay
        yield return new WaitForSeconds(Random.Range(0.5f, 2f));
        
        // Simulate success/failure
        bool success = Random.Range(0, 100) > 10; // 90% success rate
        
        if (success)
        {
            Debug.Log("Cloud load successful");
            
            // Apply loaded data
            ApplyCloudData(CreateSampleCloudData());
            
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowSuccess("Cloud Load", "Game progress loaded from cloud");
            }
        }
        else
        {
            Debug.LogWarning("Cloud load failed");
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowError("Cloud Load", "Failed to load progress from cloud");
            }
        }
    }
    
    void UpdateLocalSaveData()
    {
        localSaveData = new CloudSaveData();
        
        // Player data
        localSaveData.playerId = SystemInfo.deviceUniqueIdentifier;
        localSaveData.playerName = PlayerPrefs.GetString(GameConstants.PP_PLAYER_NAME, "Player");
        localSaveData.playerLevel = PlayerPrefs.GetInt(GameConstants.PP_PLAYER_LEVEL, 1);
        localSaveData.playerXP = PlayerPrefs.GetFloat(GameConstants.PP_PLAYER_XP, 0f);
        localSaveData.gold = PlayerPrefs.GetInt(GameConstants.PP_GOLD, GameConstants.STARTING_GOLD);
        localSaveData.gems = PlayerPrefs.GetInt(GameConstants.PP_GEMS, GameConstants.STARTING_GEMS);
        
        // Time data
        localSaveData.totalPlayTime = PlayerPrefs.GetFloat("TotalPlayTime", 0f);
        localSaveData.totalMatchesPlayed = PlayerPrefs.GetInt("TotalMatchesPlayed", 0);
        localSaveData.totalMatchesWon = PlayerPrefs.GetInt("TotalMatchesWon", 0);
        
        // Timestamp
        localSaveData.lastSaveTime = System.DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
    }
    
    void ApplyCloudData(CloudSaveData data)
    {
        // Apply player data
        PlayerPrefs.SetString(GameConstants.PP_PLAYER_NAME, data.playerName);
        PlayerPrefs.SetInt(GameConstants.PP_PLAYER_LEVEL, data.playerLevel);
        PlayerPrefs.SetFloat(GameConstants.PP_PLAYER_XP, data.playerXP);
        PlayerPrefs.SetInt(GameConstants.PP_GOLD, data.gold);
        PlayerPrefs.SetInt(GameConstants.PP_GEMS, data.gems);
        
        // Apply time data
        PlayerPrefs.SetFloat("TotalPlayTime", data.totalPlayTime);
        PlayerPrefs.SetInt("TotalMatchesPlayed", data.totalMatchesPlayed);
        PlayerPrefs.SetInt("TotalMatchesWon", data.totalMatchesWon);
        
        PlayerPrefs.Save();
    }
    
    CloudSaveData CreateSampleCloudData()
    {
        CloudSaveData data = new CloudSaveData();
        data.playerId = SystemInfo.deviceUniqueIdentifier;
        data.playerName = "CloudPlayer";
        data.playerLevel = 5;
        data.playerXP = 1500f;
        data.gold = 2500;
        data.gems = 100;
        data.totalPlayTime = 3600f;
        data.totalMatchesPlayed = 25;
        data.totalMatchesWon = 18;
        data.lastSaveTime = System.DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        return data;
    }
    
    void LoadLocalData()
    {
        localSaveData = new CloudSaveData();
        UpdateLocalSaveData();
    }
    
    public bool IsCloudSaveEnabled()
    {
        return enableCloudSave;
    }
    
    public void SetCloudSaveEnabled(bool enabled)
    {
        enableCloudSave = enabled;
    }
    
    public string GetLastSaveTime()
    {
        if (localSaveData != null)
        {
            return localSaveData.lastSaveTime;
        }
        return "Never";
    }
    
    public bool IsSaving()
    {
        return isSaving;
    }
}