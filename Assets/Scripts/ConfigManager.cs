using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class GameConfig
{
    // Graphics Settings
    public bool fullscreen = true;
    public int screenWidth = 1920;
    public int screenHeight = 1080;
    public int targetFrameRate = 60;
    public int qualityLevel = 3; // Medium
    
    // Audio Settings
    public float masterVolume = 1.0f;
    public float musicVolume = 0.8f;
    public float sfxVolume = 0.8f;
    
    // Gameplay Settings
    public bool invertAimY = false;
    public float aimSensitivity = 1.0f;
    public bool autoEndTurn = false;
    public float autoEndTurnTime = 10f;
    
    // Network Settings
    public string playerName = "Player";
    public string lastConnectedIP = "127.0.0.1";
    public int lastConnectedPort = 7350;
    
    // UI Settings
    public bool showFPS = false;
    public bool showTrajectory = true;
    public bool showWindIndicator = true;
    public float uiScale = 1.0f;
    
    // Controls
    public KeyCode moveLeft = KeyCode.A;
    public KeyCode moveRight = KeyCode.D;
    public KeyCode jump = KeyCode.Space;
    public KeyCode fire = KeyCode.Mouse0;
    public KeyCode aim = KeyCode.Mouse1;
    public KeyCode endTurn = KeyCode.Return;
    public KeyCode pause = KeyCode.Escape;
}

public class ConfigManager : MonoBehaviour
{
    [Header("Configuration")]
    public GameConfig config;
    
    private const string CONFIG_FILE_NAME = "GameConfig.json";
    
    public static ConfigManager Instance;
    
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
        LoadConfig();
        ApplyConfig();
    }
    
    public void LoadConfig()
    {
        // Try to load from PlayerPrefs first
        string json = PlayerPrefs.GetString(CONFIG_FILE_NAME, "");
        
        if (!string.IsNullOrEmpty(json))
        {
            try
            {
                config = JsonUtility.FromJson<GameConfig>(json);
                Debug.Log("Configuration loaded from PlayerPrefs");
            }
            catch (System.Exception e)
            {
                Debug.LogError("Failed to load configuration: " + e.Message);
                CreateDefaultConfig();
            }
        }
        else
        {
            CreateDefaultConfig();
        }
    }
    
    void CreateDefaultConfig()
    {
        config = new GameConfig();
        SaveConfig();
        Debug.Log("Default configuration created");
    }
    
    public void SaveConfig()
    {
        string json = JsonUtility.ToJson(config, true);
        PlayerPrefs.SetString(CONFIG_FILE_NAME, json);
        PlayerPrefs.Save();
        Debug.Log("Configuration saved");
    }
    
    public void ApplyConfig()
    {
        // Apply graphics settings
        Screen.SetResolution(config.screenWidth, config.screenHeight, config.fullscreen);
        QualitySettings.SetQualityLevel(config.qualityLevel);
        Application.targetFrameRate = config.targetFrameRate;
        
        // Apply audio settings would typically be done through AudioManager
        
        // Apply UI settings
        // This would typically be done through UIManager
        
        Debug.Log("Configuration applied");
    }
    
    public void ResetToDefaults()
    {
        CreateDefaultConfig();
        ApplyConfig();
        Debug.Log("Configuration reset to defaults");
    }
    
    void OnApplicationQuit()
    {
        SaveConfig();
    }
    
    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            SaveConfig();
        }
    }
}