using UnityEngine;
using System.Collections.Generic;

public class AnalyticsManager : MonoBehaviour
{
    [Header("Analytics Settings")]
    public bool enableAnalytics = true;
    public bool sendInEditor = false;
    
    private Dictionary<string, int> eventCounts = new Dictionary<string, int>();
    private Dictionary<string, float> eventTimings = new Dictionary<string, float>();
    
    public static AnalyticsManager Instance;
    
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
        if (enableAnalytics)
        {
            SendEvent("game_start", new Dictionary<string, object>
            {
                {"version", GameConstants.GAME_VERSION},
                {"platform", Application.platform.ToString()}
            });
        }
    }
    
    public void SendEvent(string eventName, Dictionary<string, object> parameters = null)
    {
        if (!enableAnalytics) return;
        if (!sendInEditor && Application.isEditor) return;
        
        // Track event count
        if (eventCounts.ContainsKey(eventName))
        {
            eventCounts[eventName]++;
        }
        else
        {
            eventCounts[eventName] = 1;
        }
        
        // Log event (in a real implementation, this would send to a service like Firebase)
        string paramString = "";
        if (parameters != null)
        {
            List<string> paramStrings = new List<string>();
            foreach (var param in parameters)
            {
                paramStrings.Add(param.Key + "=" + param.Value.ToString());
            }
            paramString = string.Join(", ", paramStrings);
        }
        
        Debug.Log("Analytics Event: " + eventName + (paramString.Length > 0 ? " (" + paramString + ")" : ""));
        
        // In a real implementation, you would send this to your analytics service:
        // FirebaseAnalytics.LogEvent(eventName, parameters);
    }
    
    public void SendLevelStart(string levelName)
    {
        SendEvent("level_start", new Dictionary<string, object>
        {
            {"level_name", levelName}
        });
    }
    
    public void SendLevelComplete(string levelName, float timeTaken, bool success)
    {
        SendEvent("level_complete", new Dictionary<string, object>
        {
            {"level_name", levelName},
            {"time_taken", timeTaken},
            {"success", success}
        });
    }
    
    public void SendPlayerDeath(string cause, Vector3 position)
    {
        SendEvent("player_death", new Dictionary<string, object>
        {
            {"cause", cause},
            {"position_x", position.x},
            {"position_y", position.y}
        });
    }
    
    public void SendCurrencyGain(string currencyType, int amount, string source)
    {
        SendEvent("currency_gain", new Dictionary<string, object>
        {
            {"currency_type", currencyType},
            {"amount", amount},
            {"source", source}
        });
    }
    
    public void SendItemPurchase(string itemId, string currencyType, int price)
    {
        SendEvent("item_purchase", new Dictionary<string, object>
        {
            {"item_id", itemId},
            {"currency_type", currencyType},
            {"price", price}
        });
    }
    
    public void SendAchievementUnlock(string achievementId)
    {
        SendEvent("achievement_unlock", new Dictionary<string, object>
        {
            {"achievement_id", achievementId}
        });
    }
    
    public void SendSocialShare(string platform)
    {
        SendEvent("social_share", new Dictionary<string, object>
        {
            {"platform", platform}
        });
    }
    
    public void SendSessionStart()
    {
        SendEvent("session_start", new Dictionary<string, object>
        {
            {"session_id", System.Guid.NewGuid().ToString()}
        });
    }
    
    public void SendSessionEnd(float sessionDuration)
    {
        SendEvent("session_end", new Dictionary<string, object>
        {
            {"session_duration", sessionDuration}
        });
    }
    
    public void BeginTimingEvent(string eventName)
    {
        if (enableAnalytics)
        {
            eventTimings[eventName] = Time.time;
        }
    }
    
    public void EndTimingEvent(string eventName)
    {
        if (enableAnalytics && eventTimings.ContainsKey(eventName))
        {
            float duration = Time.time - eventTimings[eventName];
            SendEvent(eventName + "_duration", new Dictionary<string, object>
            {
                {"duration", duration}
            });
            eventTimings.Remove(eventName);
        }
    }
    
    public Dictionary<string, int> GetEventCounts()
    {
        return new Dictionary<string, int>(eventCounts);
    }
    
    void OnApplicationPause(bool pauseStatus)
    {
        if (enableAnalytics)
        {
            if (pauseStatus)
            {
                SendEvent("application_pause");
            }
            else
            {
                SendEvent("application_resume");
            }
        }
    }
    
    void OnApplicationQuit()
    {
        if (enableAnalytics)
        {
            SendEvent("application_quit");
        }
    }
}