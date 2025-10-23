using UnityEngine;
using System.Collections.Generic;

public class AnalyticsEventTracker : MonoBehaviour
{
    [Header("Event Tracking Settings")]
    public bool enableEventTracking = true;
    public float flushInterval = 30f; // Send events every 30 seconds
    public int maxEventsPerFlush = 50;
    public bool trackSceneChanges = true;
    public bool trackButtonClicks = true;
    public bool trackPlayerProgress = true;
    
    [Header("Performance Tracking")]
    public bool trackPerformance = true;
    public float performanceCheckInterval = 10f;
    
    private List<AnalyticsEvent> pendingEvents = new List<AnalyticsEvent>();
    private float lastFlushTime;
    private float lastPerformanceCheck;
    
    // Performance metrics
    private int frameCount = 0;
    private float fpsTimer = 0f;
    private float minFPS = float.MaxValue;
    private float maxFPS = 0f;
    private float averageFPS = 0f;
    private int fpsSampleCount = 0;
    
    public static AnalyticsEventTracker Instance;
    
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
        lastFlushTime = Time.time;
        lastPerformanceCheck = Time.time;
        
        // Track game start
        TrackEvent("game_start", new Dictionary<string, object>
        {
            {"version", GameConstants.GAME_VERSION},
            {"platform", Application.platform.ToString()},
            {"device_model", SystemInfo.deviceModel},
            {"device_name", SystemInfo.deviceName}
        });
    }
    
    void Update()
    {
        if (!enableEventTracking) return;
        
        // Track FPS
        if (trackPerformance)
        {
            TrackFPS();
        }
        
        // Flush events periodically
        if (Time.time - lastFlushTime > flushInterval)
        {
            FlushEvents();
            lastFlushTime = Time.time;
        }
    }
    
    void TrackFPS()
    {
        frameCount++;
        fpsTimer += Time.unscaledDeltaTime;
        
        if (fpsTimer >= 1.0f)
        {
            float currentFPS = frameCount / fpsTimer;
            
            // Update FPS metrics
            if (currentFPS < minFPS) minFPS = currentFPS;
            if (currentFPS > maxFPS) maxFPS = currentFPS;
            
            // Update average FPS
            averageFPS = (averageFPS * fpsSampleCount + currentFPS) / (fpsSampleCount + 1);
            fpsSampleCount++;
            
            frameCount = 0;
            fpsTimer = 0f;
            
            // Periodically send performance data
            if (Time.time - lastPerformanceCheck > performanceCheckInterval)
            {
                TrackEvent("performance_metrics", new Dictionary<string, object>
                {
                    {"avg_fps", averageFPS},
                    {"min_fps", minFPS},
                    {"max_fps", maxFPS},
                    {"memory_mb", System.GC.GetTotalMemory(false) / (1024 * 1024)},
                    {"battery_level", SystemInfo.batteryLevel}
                });
                
                lastPerformanceCheck = Time.time;
            }
        }
    }
    
    public void TrackEvent(string eventName, Dictionary<string, object> parameters = null)
    {
        if (!enableEventTracking) return;
        
        AnalyticsEvent analyticsEvent = new AnalyticsEvent
        {
            eventName = eventName,
            parameters = parameters ?? new Dictionary<string, object>(),
            timestamp = System.DateTime.Now,
            sessionId = GetSessionId()
        };
        
        pendingEvents.Add(analyticsEvent);
        
        // Auto-flush if we have too many events
        if (pendingEvents.Count >= maxEventsPerFlush)
        {
            FlushEvents();
        }
    }
    
    public void TrackSceneChange(string sceneName)
    {
        if (!enableEventTracking || !trackSceneChanges) return;
        
        TrackEvent("scene_change", new Dictionary<string, object>
        {
            {"scene_name", sceneName},
            {"scene_time", Time.timeSinceLevelLoad}
        });
    }
    
    public void TrackButtonClick(string buttonName, string context = "")
    {
        if (!enableEventTracking || !trackButtonClicks) return;
        
        TrackEvent("button_click", new Dictionary<string, object>
        {
            {"button_name", buttonName},
            {"context", context},
            {"ui_depth", GetUIDepth()}
        });
    }
    
    public void TrackPlayerProgress(string progressType, int value, string context = "")
    {
        if (!enableEventTracking || !trackPlayerProgress) return;
        
        TrackEvent("player_progress", new Dictionary<string, object>
        {
            {"progress_type", progressType},
            {"value", value},
            {"context", context},
            {"player_level", PlayerPrefs.GetInt(GameConstants.PP_PLAYER_LEVEL, 1)}
        });
    }
    
    public void TrackCurrencyTransaction(string currencyType, int amount, string transactionType, string item = "")
    {
        if (!enableEventTracking) return;
        
        TrackEvent("currency_transaction", new Dictionary<string, object>
        {
            {"currency_type", currencyType},
            {"amount", amount},
            {"transaction_type", transactionType},
            {"item", item},
            {"player_balance", GetPlayerCurrencyBalance(currencyType)}
        });
    }
    
    public void TrackCombatEvent(string eventType, string weaponType, float damage, bool hit = true)
    {
        if (!enableEventTracking) return;
        
        TrackEvent("combat_event", new Dictionary<string, object>
        {
            {"event_type", eventType},
            {"weapon_type", weaponType},
            {"damage", damage},
            {"hit", hit},
            {"player_level", PlayerPrefs.GetInt(GameConstants.PP_PLAYER_LEVEL, 1)}
        });
    }
    
    public void TrackSocialEvent(string eventType, string targetPlayer = "")
    {
        if (!enableEventTracking) return;
        
        TrackEvent("social_event", new Dictionary<string, object>
        {
            {"event_type", eventType},
            {"target_player", targetPlayer},
            {"player_name", PlayerPrefs.GetString(GameConstants.PP_PLAYER_NAME, "Player")}
        });
    }
    
    void FlushEvents()
    {
        if (pendingEvents.Count == 0) return;
        
        // In a real implementation, this would send events to an analytics service
        // For now, we'll log them and simulate sending
        Debug.Log("Flushing " + pendingEvents.Count + " analytics events");
        
        foreach (AnalyticsEvent analyticsEvent in pendingEvents)
        {
            // Log event details
            string paramString = "";
            if (analyticsEvent.parameters.Count > 0)
            {
                List<string> paramStrings = new List<string>();
                foreach (var param in analyticsEvent.parameters)
                {
                    paramStrings.Add(param.Key + "=" + param.Value.ToString());
                }
                paramString = " (" + string.Join(", ", paramStrings) + ")";
            }
            
            Debug.Log("Analytics Event: " + analyticsEvent.eventName + paramString);
        }
        
        // Clear pending events
        pendingEvents.Clear();
        
        // Reset FPS metrics for next period
        minFPS = float.MaxValue;
        maxFPS = 0f;
        averageFPS = 0f;
        fpsSampleCount = 0;
    }
    
    string GetSessionId()
    {
        // In a real implementation, this would be a persistent session ID
        return "session_" + System.DateTime.Now.ToString("yyyyMMddHHmmss");
    }
    
    int GetUIDepth()
    {
        // In a real implementation, this would calculate the UI hierarchy depth
        return 1;
    }
    
    int GetPlayerCurrencyBalance(string currencyType)
    {
        switch (currencyType.ToLower())
        {
            case "gold":
                return PlayerPrefs.GetInt(GameConstants.PP_GOLD, GameConstants.STARTING_GOLD);
            case "gems":
                return PlayerPrefs.GetInt(GameConstants.PP_GEMS, GameConstants.STARTING_GEMS);
            default:
                return 0;
        }
    }
    
    void OnApplicationPause(bool pauseStatus)
    {
        if (!enableEventTracking) return;
        
        if (pauseStatus)
        {
            TrackEvent("application_pause");
        }
        else
        {
            TrackEvent("application_resume");
        }
    }
    
    void OnApplicationQuit()
    {
        if (!enableEventTracking) return;
        
        TrackEvent("application_quit", new Dictionary<string, object>
        {
            {"session_duration", Time.timeSinceLevelLoad},
            {"total_play_time", PlayerPrefs.GetFloat("TotalPlayTime", 0f)}
        });
        
        FlushEvents();
    }
    
    // Getter methods
    public List<AnalyticsEvent> GetPendingEvents()
    {
        return new List<AnalyticsEvent>(pendingEvents);
    }
    
    public int GetPendingEventCount()
    {
        return pendingEvents.Count;
    }
    
    public bool IsEventTrackingEnabled()
    {
        return enableEventTracking;
    }
    
    public void SetEventTrackingEnabled(bool enabled)
    {
        enableEventTracking = enabled;
    }
}

[System.Serializable]
public class AnalyticsEvent
{
    public string eventName;
    public Dictionary<string, object> parameters;
    public System.DateTime timestamp;
    public string sessionId;
}