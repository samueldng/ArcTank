using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class RemoteConfig
{
    public string configId;
    public string version;
    public System.DateTime lastUpdated;
    public Dictionary<string, object> settings;
    public List<FeatureToggle> featureToggles;
    public List<EventConfig> events;
    public List<A/BTest> abTests;
}

[System.Serializable]
public class FeatureToggle
{
    public string featureName;
    public bool isEnabled;
    public string description;
    public List<string> affectedPlatforms;
}

[System.Serializable]
public class EventConfig
{
    public string eventId;
    public string eventName;
    public System.DateTime startDate;
    public System.DateTime endDate;
    public bool isActive;
    public Dictionary<string, object> eventSettings;
}

[System.Serializable]
public class ABTest
{
    public string testId;
    public string testName;
    public string parameterName;
    public List<ABTestVariant> variants;
    public float startTime;
    public float endTime;
}

[System.Serializable]
public class ABTestVariant
{
    public string variantName;
    public float weight;
    public Dictionary<string, object> settings;
}

public class RemoteConfigManager : MonoBehaviour
{
    [Header("Remote Config Settings")]
    public bool enableRemoteConfig = true;
    public string configServerURL = "https://yourgame.com/config/";
    public float updateInterval = 300f; // 5 minutes
    public bool fallbackToDefaults = true;
    public bool autoUpdate = true;
    
    [Header("Default Configuration")]
    public bool defaultFeatureToggles = true;
    public float defaultGameSpeed = 1.0f;
    public int defaultMaxPlayers = 2;
    public bool defaultSeasonalEvents = true;
    
    private RemoteConfig currentConfig;
    private Dictionary<string, object> runtimeSettings = new Dictionary<string, object>();
    private Dictionary<string, string> playerABTestAssignments = new Dictionary<string, string>();
    private float lastUpdateTime;
    
    public static RemoteConfigManager Instance;
    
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
        lastUpdateTime = Time.time;
        LoadLocalConfig();
        
        if (autoUpdate)
        {
            UpdateRemoteConfig();
        }
    }
    
    void Update()
    {
        if (!enableRemoteConfig) return;
        
        if (autoUpdate && Time.time - lastUpdateTime > updateInterval)
        {
            UpdateRemoteConfig();
            lastUpdateTime = Time.time;
        }
    }
    
    void LoadLocalConfig()
    {
        // Load cached config from PlayerPrefs
        string cachedConfig = PlayerPrefs.GetString("RemoteConfig_Cached", "");
        if (!string.IsNullOrEmpty(cachedConfig))
        {
            // In a real implementation, you would deserialize the JSON
            // For now, we'll create a default config
            CreateDefaultConfig();
        }
        else
        {
            CreateDefaultConfig();
        }
    }
    
    void CreateDefaultConfig()
    {
        currentConfig = new RemoteConfig
        {
            configId = "default_config",
            version = GameConstants.GAME_VERSION,
            lastUpdated = System.DateTime.Now,
            settings = new Dictionary<string, object>(),
            featureToggles = new List<FeatureToggle>(),
            events = new List<EventConfig>(),
            abTests = new List<ABTest>()
        };
        
        // Add default settings
        currentConfig.settings["game_speed"] = defaultGameSpeed;
        currentConfig.settings["max_players"] = defaultMaxPlayers;
        
        // Add default feature toggles
        currentConfig.featureToggles.Add(new FeatureToggle
        {
            featureName = "seasonal_events",
            isEnabled = defaultSeasonalEvents,
            description = "Enable seasonal events and content"
        });
        
        currentConfig.featureToggles.Add(new FeatureToggle
        {
            featureName = "new_ui",
            isEnabled = false,
            description = "Enable new user interface"
        });
        
        Debug.Log("Loaded default remote configuration");
    }
    
    public void UpdateRemoteConfig()
    {
        if (!enableRemoteConfig) return;
        
        // In a real implementation, this would fetch config from a server
        // For now, we'll simulate the update
        StartCoroutine(SimulateConfigUpdate());
    }
    
    System.Collections.IEnumerator SimulateConfigUpdate()
    {
        // Simulate network delay
        yield return new WaitForSeconds(Random.Range(0.5f, 2f));
        
        // Simulate success/failure
        bool success = Random.Range(0, 100) > 10; // 90% success rate
        
        if (success)
        {
            // Update config with new data
            currentConfig.lastUpdated = System.DateTime.Now;
            currentConfig.version = GameConstants.GAME_VERSION;
            
            // Apply new settings
            ApplyConfigSettings();
            
            // Cache config locally
            CacheConfigLocally();
            
            Debug.Log("Remote configuration updated successfully");
            
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowInfo("Config Update", 
                    "Game configuration updated");
            }
        }
        else
        {
            Debug.LogWarning("Failed to update remote configuration");
            
            if (fallbackToDefaults)
            {
                CreateDefaultConfig();
                ApplyConfigSettings();
            }
        }
    }
    
    void ApplyConfigSettings()
    {
        // Apply settings to runtime dictionary
        runtimeSettings.Clear();
        foreach (var setting in currentConfig.settings)
        {
            runtimeSettings[setting.Key] = setting.Value;
        }
        
        // Apply feature toggles
        foreach (FeatureToggle toggle in currentConfig.featureToggles)
        {
            runtimeSettings["feature_" + toggle.featureName] = toggle.isEnabled;
        }
        
        // Check for active events
        CheckActiveEvents();
        
        // Assign A/B tests
        AssignABTests();
        
        Debug.Log("Remote configuration applied");
    }
    
    void CacheConfigLocally()
    {
        // In a real implementation, you would serialize the config to JSON
        // For now, we'll just mark that we have a cached config
        PlayerPrefs.SetString("RemoteConfig_Cached", "true");
        PlayerPrefs.SetString("RemoteConfig_LastUpdate", System.DateTime.Now.ToString());
        PlayerPrefs.Save();
    }
    
    void CheckActiveEvents()
    {
        System.DateTime now = System.DateTime.Now;
        bool eventStateChanged = false;
        
        foreach (EventConfig eventConfig in currentConfig.events)
        {
            bool wasActive = eventConfig.isActive;
            eventConfig.isActive = now >= eventConfig.startDate && now <= eventConfig.endDate;
            
            if (wasActive != eventConfig.isActive)
            {
                eventStateChanged = true;
                
                // Notify event system
                if (eventConfig.isActive)
                {
                    OnEventStarted(eventConfig);
                }
                else
                {
                    OnEventEnded(eventConfig);
                }
            }
        }
        
        if (eventStateChanged)
        {
            // Refresh UI or game systems that depend on events
            Debug.Log("Event state changed - refreshing systems");
        }
    }
    
    void AssignABTests()
    {
        string playerId = SystemInfo.deviceUniqueIdentifier;
        
        foreach (ABTest test in currentConfig.abTests)
        {
            if (!playerABTestAssignments.ContainsKey(test.testId))
            {
                // Assign player to a variant
                string assignedVariant = AssignVariant(test);
                playerABTestAssignments[test.testId] = assignedVariant;
                
                Debug.Log("Player assigned to A/B test: " + test.testName + 
                         " -> Variant: " + assignedVariant);
            }
        }
    }
    
    string AssignVariant(ABTest test)
    {
        // Simple weighted random assignment
        float totalWeight = 0f;
        foreach (ABTestVariant variant in test.variants)
        {
            totalWeight += variant.weight;
        }
        
        float randomValue = Random.Range(0f, totalWeight);
        float currentWeight = 0f;
        
        foreach (ABTestVariant variant in test.variants)
        {
            currentWeight += variant.weight;
            if (randomValue <= currentWeight)
            {
                return variant.variantName;
            }
        }
        
        // Fallback to first variant
        return test.variants.Count > 0 ? test.variants[0].variantName : "control";
    }
    
    void OnEventStarted(EventConfig eventConfig)
    {
        Debug.Log("Event started: " + eventConfig.eventName);
        
        // Apply event settings
        foreach (var setting in eventConfig.eventSettings)
        {
            runtimeSettings["event_" + eventConfig.eventId + "_" + setting.Key] = setting.Value;
        }
        
        // Notify systems
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Event", 
                "New event started: " + eventConfig.eventName);
        }
    }
    
    void OnEventEnded(EventConfig eventConfig)
    {
        Debug.Log("Event ended: " + eventConfig.eventName);
        
        // Remove event settings
        List<string> keysToRemove = new List<string>();
        foreach (var key in runtimeSettings.Keys)
        {
            if (key.StartsWith("event_" + eventConfig.eventId + "_"))
            {
                keysToRemove.Add(key);
            }
        }
        
        foreach (string key in keysToRemove)
        {
            runtimeSettings.Remove(key);
        }
        
        // Notify systems
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowInfo("Event", 
                "Event ended: " + eventConfig.eventName);
        }
    }
    
    // Getter methods for settings
    public T GetSetting<T>(string key, T defaultValue)
    {
        if (runtimeSettings.ContainsKey(key))
        {
            try
            {
                return (T)System.Convert.ChangeType(runtimeSettings[key], typeof(T));
            }
            catch
            {
                Debug.LogWarning("Failed to convert setting: " + key);
                return defaultValue;
            }
        }
        return defaultValue;
    }
    
    public bool GetFeatureToggle(string featureName)
    {
        return GetSetting<bool>("feature_" + featureName, false);
    }
    
    public T GetEventSetting<T>(string eventId, string key, T defaultValue)
    {
        return GetSetting<T>("event_" + eventId + "_" + key, defaultValue);
    }
    
    public string GetABTestVariant(string testId)
    {
        return playerABTestAssignments.ContainsKey(testId) ? 
               playerABTestAssignments[testId] : "control";
    }
    
    public RemoteConfig GetCurrentConfig()
    {
        return currentConfig;
    }
    
    public bool IsRemoteConfigEnabled()
    {
        return enableRemoteConfig;
    }
    
    public void SetRemoteConfigEnabled(bool enabled)
    {
        enableRemoteConfig = enabled;
    }
}