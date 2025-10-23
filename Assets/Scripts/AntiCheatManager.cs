using UnityEngine;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

public class AntiCheatManager : MonoBehaviour
{
    [Header("Anti-Cheat Settings")]
    public bool enableAntiCheat = true;
    public bool detectSpeedHack = true;
    public bool detectMemoryTampering = true;
    public bool detectInvalidValues = true;
    public float speedHackThreshold = 1.5f; // 50% faster than expected
    public float checkInterval = 5f;
    
    [Header("Punishment Settings")]
    public bool enablePunishments = false;
    public PunishmentType punishmentType = PunishmentType.Warning;
    public int maxWarnings = 3;
    public float banDuration = 3600f; // 1 hour
    
    private float lastCheckTime;
    private float expectedDeltaTime;
    private int warningCount = 0;
    private bool isBanned = false;
    private float banEndTime;
    
    private Dictionary<string, object> protectedValues = new Dictionary<string, object>();
    private Dictionary<string, string> valueHashes = new Dictionary<string, string>();
    
    public enum PunishmentType
    {
        Warning,
        TemporaryBan,
        PermanentBan,
        ResetProgress
    }
    
    public static AntiCheatManager Instance;
    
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
        expectedDeltaTime = 1f / Application.targetFrameRate;
        if (expectedDeltaTime <= 0) expectedDeltaTime = 1f / 60f;
        
        lastCheckTime = Time.time;
    }
    
    void Update()
    {
        if (!enableAntiCheat || isBanned) return;
        
        if (Time.time - lastCheckTime > checkInterval)
        {
            PerformChecks();
            lastCheckTime = Time.time;
        }
    }
    
    void PerformChecks()
    {
        if (detectSpeedHack)
        {
            CheckSpeedHack();
        }
        
        if (detectMemoryTampering)
        {
            CheckMemoryTampering();
        }
        
        if (detectInvalidValues)
        {
            CheckInvalidValues();
        }
    }
    
    void CheckSpeedHack()
    {
        // This is a simplified check - real implementation would be more complex
        float actualDeltaTime = Time.deltaTime;
        if (actualDeltaTime > 0 && expectedDeltaTime > 0)
        {
            float speedRatio = expectedDeltaTime / actualDeltaTime;
            if (speedRatio > speedHackThreshold)
            {
                Debug.LogWarning("Potential speed hack detected! Speed ratio: " + speedRatio);
                HandleCheatDetection("SpeedHack");
            }
        }
    }
    
    void CheckMemoryTampering()
    {
        // Verify protected values haven't been tampered with
        foreach (var kvp in valueHashes)
        {
            if (protectedValues.ContainsKey(kvp.Key))
            {
                string currentValue = protectedValues[kvp.Key].ToString();
                string currentHash = GenerateHash(currentValue);
                
                if (currentHash != kvp.Value)
                {
                    Debug.LogWarning("Memory tampering detected on: " + kvp.Key);
                    HandleCheatDetection("MemoryTampering");
                    return;
                }
            }
        }
    }
    
    void CheckInvalidValues()
    {
        // Check for impossible values
        int gold = PlayerPrefs.GetInt(GameConstants.PP_GOLD, 0);
        int gems = PlayerPrefs.GetInt(GameConstants.PP_GEMS, 0);
        int level = PlayerPrefs.GetInt(GameConstants.PP_PLAYER_LEVEL, 1);
        
        if (gold < 0 || gold > 1000000)
        {
            Debug.LogWarning("Invalid gold value detected: " + gold);
            HandleCheatDetection("InvalidGold");
        }
        
        if (gems < 0 || gems > 100000)
        {
            Debug.LogWarning("Invalid gems value detected: " + gems);
            HandleCheatDetection("InvalidGems");
        }
        
        if (level < 1 || level > 1000)
        {
            Debug.LogWarning("Invalid level value detected: " + level);
            HandleCheatDetection("InvalidLevel");
        }
    }
    
    void HandleCheatDetection(string cheatType)
    {
        if (!enableAntiCheat) return;
        
        warningCount++;
        Debug.Log("Cheat detected: " + cheatType + " (Warning " + warningCount + "/" + maxWarnings + ")");
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"cheat_type", cheatType},
                {"warning_count", warningCount}
            };
            AnalyticsManager.Instance.SendEvent("cheat_detected", parameters);
        }
        
        if (warningCount >= maxWarnings)
        {
            ApplyPunishment();
        }
        else if (enablePunishments)
        {
            // Show warning to player
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowWarning("Anti-Cheat", 
                    "Cheat detection warning " + warningCount + "/" + maxWarnings);
            }
        }
    }
    
    void ApplyPunishment()
    {
        switch (punishmentType)
        {
            case PunishmentType.Warning:
                // Already handled with warnings
                break;
                
            case PunishmentType.TemporaryBan:
                isBanned = true;
                banEndTime = Time.time + banDuration;
                Debug.Log("Player temporarily banned until: " + System.DateTime.Now.AddSeconds(banDuration));
                
                if (NotificationManager.Instance != null)
                {
                    NotificationManager.Instance.ShowError("Banned", 
                        "You have been temporarily banned for cheating.");
                }
                break;
                
            case PunishmentType.PermanentBan:
                isBanned = true;
                Debug.Log("Player permanently banned");
                
                if (NotificationManager.Instance != null)
                {
                    NotificationManager.Instance.ShowError("Banned", 
                        "You have been permanently banned for cheating.");
                }
                break;
                
            case PunishmentType.ResetProgress:
                ResetPlayerProgress();
                Debug.Log("Player progress reset due to cheating");
                
                if (NotificationManager.Instance != null)
                {
                    NotificationManager.Instance.ShowWarning("Progress Reset", 
                        "Your progress has been reset due to cheating detection.");
                }
                break;
        }
    }
    
    void ResetPlayerProgress()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }
    
    public void ProtectValue(string key, object value)
    {
        if (!enableAntiCheat) return;
        
        protectedValues[key] = value;
        valueHashes[key] = GenerateHash(value.ToString());
    }
    
    public void UpdateProtectedValue(string key, object value)
    {
        if (!enableAntiCheat) return;
        
        if (protectedValues.ContainsKey(key))
        {
            protectedValues[key] = value;
            valueHashes[key] = GenerateHash(value.ToString());
        }
    }
    
    string GenerateHash(string input)
    {
        using (SHA256 sha256Hash = SHA256.Create())
        {
            byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(input));
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                builder.Append(bytes[i].ToString("x2"));
            }
            return builder.ToString();
        }
    }
    
    public bool IsPlayerBanned()
    {
        if (isBanned && punishmentType == PunishmentType.TemporaryBan)
        {
            if (Time.time > banEndTime)
            {
                isBanned = false;
                warningCount = 0;
                return false;
            }
        }
        return isBanned;
    }
    
    public float GetBanTimeRemaining()
    {
        if (isBanned && Time.time < banEndTime)
        {
            return banEndTime - Time.time;
        }
        return 0f;
    }
    
    public int GetWarningCount()
    {
        return warningCount;
    }
    
    public int GetMaxWarnings()
    {
        return maxWarnings;
    }
    
    public void SetAntiCheatEnabled(bool enabled)
    {
        enableAntiCheat = enabled;
    }
    
    public bool IsAntiCheatEnabled()
    {
        return enableAntiCheat;
    }
}