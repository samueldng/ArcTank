using UnityEngine;
using System.Collections.Generic;

public class MasterController : MonoBehaviour
{
    [Header("System Initialization")]
    public bool initializeOnStart = true;
    public bool showInitializationLog = true;
    public float initializationDelay = 0.1f;
    
    [Header("Required Systems")]
    public bool initializeGameManager = true;
    public bool initializeAudioManager = true;
    public bool initializeUIManager = true;
    public bool initializeNetworkManager = true;
    public bool initializeLocalization = true;
    public bool initializeAccessibility = true;
    
    [Header("Game Systems")]
    public bool initializeEconomy = true;
    public bool initializeItems = true;
    public bool initializeAchievements = true;
    public bool initializeStatistics = true;
    
    [Header("Feature Systems")]
    public bool initializeAnalytics = true;
    public bool initializeNotifications = true;
    public bool initializeCloudSaves = true;
    public bool initializeAntiCheat = true;
    
    private List<string> initializedSystems = new List<string>();
    private bool initializationComplete = false;
    
    public static MasterController Instance;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            // Ensure we have the essential components
            EnsureEssentialComponents();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        if (initializeOnStart)
        {
            InitializeSystems();
        }
    }
    
    void EnsureEssentialComponents()
    {
        // Ensure we have essential components
        if (GetComponent<GameManager>() == null)
        {
            gameObject.AddComponent<GameManager>();
        }
        
        if (GetComponent<AudioManager>() == null)
        {
            gameObject.AddComponent<AudioManager>();
        }
        
        if (GetComponent<UIManager>() == null)
        {
            gameObject.AddComponent<UIManager>();
        }
    }
    
    public void InitializeSystems()
    {
        if (initializationComplete) return;
        
        LogMessage("Starting system initialization...");
        
        // Initialize systems in order of dependency
        StartCoroutine(InitializeSystemsCoroutine());
    }
    
    System.Collections.IEnumerator InitializeSystemsCoroutine()
    {
        // Core systems first
        if (initializeGameManager)
        {
            InitializeGameManager();
            yield return new WaitForSeconds(initializationDelay);
        }
        
        if (initializeAudioManager)
        {
            InitializeAudioManager();
            yield return new WaitForSeconds(initializationDelay);
        }
        
        if (initializeUIManager)
        {
            InitializeUIManager();
            yield return new WaitForSeconds(initializationDelay);
        }
        
        // Game systems
        if (initializeEconomy)
        {
            InitializeEconomyManager();
            yield return new WaitForSeconds(initializationDelay);
        }
        
        if (initializeItems)
        {
            InitializeItemSystem();
            yield return new WaitForSeconds(initializationDelay);
        }
        
        if (initializeAchievements)
        {
            InitializeAchievementSystem();
            yield return new WaitForSeconds(initializationDelay);
        }
        
        if (initializeStatistics)
        {
            InitializeStatisticsManager();
            yield return new WaitForSeconds(initializationDelay);
        }
        
        // Network systems
        if (initializeNetworkManager)
        {
            InitializeNetworkManager();
            yield return new WaitForSeconds(initializationDelay);
        }
        
        // Feature systems
        if (initializeAnalytics)
        {
            InitializeAnalyticsManager();
            yield return new WaitForSeconds(initializationDelay);
        }
        
        if (initializeNotifications)
        {
            InitializeNotificationManager();
            yield return new WaitForSeconds(initializationDelay);
        }
        
        if (initializeCloudSaves)
        {
            InitializeCloudSaveManager();
            yield return new WaitForSeconds(initializationDelay);
        }
        
        if (initializeAntiCheat)
        {
            InitializeAntiCheatManager();
            yield return new WaitForSeconds(initializationDelay);
        }
        
        // Localization and accessibility last
        if (initializeLocalization)
        {
            InitializeLocalizationSystem();
            yield return new WaitForSeconds(initializationDelay);
        }
        
        if (initializeAccessibility)
        {
            InitializeAccessibilityManager();
            yield return new WaitForSeconds(initializationDelay);
        }
        
        // Finalize initialization
        FinalizeInitialization();
        
        yield return null;
    }
    
    void InitializeGameManager()
    {
        if (GameManager.Instance == null)
        {
            GameObject gameManagerObj = new GameObject("GameManager");
            gameManagerObj.AddComponent<GameManager>();
            DontDestroyOnLoad(gameManagerObj);
            LogSystemInitialized("GameManager");
        }
    }
    
    void InitializeAudioManager()
    {
        if (AudioManager.Instance == null)
        {
            GameObject audioManagerObj = new GameObject("AudioManager");
            audioManagerObj.AddComponent<AudioManager>();
            DontDestroyOnLoad(audioManagerObj);
            LogSystemInitialized("AudioManager");
        }
    }
    
    void InitializeUIManager()
    {
        if (UIManager.Instance == null)
        {
            GameObject uiManagerObj = new GameObject("UIManager");
            uiManagerObj.AddComponent<UIManager>();
            DontDestroyOnLoad(uiManagerObj);
            LogSystemInitialized("UIManager");
        }
    }
    
    void InitializeEconomyManager()
    {
        if (EconomyManager.Instance == null)
        {
            GameObject economyObj = new GameObject("EconomyManager");
            economyObj.AddComponent<EconomyManager>();
            DontDestroyOnLoad(economyObj);
            LogSystemInitialized("EconomyManager");
        }
    }
    
    void InitializeItemSystem()
    {
        if (ItemSystem.Instance == null)
        {
            GameObject itemSystemObj = new GameObject("ItemSystem");
            itemSystemObj.AddComponent<ItemSystem>();
            DontDestroyOnLoad(itemSystemObj);
            LogSystemInitialized("ItemSystem");
        }
    }
    
    void InitializeAchievementSystem()
    {
        if (AchievementSystem.Instance == null)
        {
            GameObject achievementObj = new GameObject("AchievementSystem");
            achievementObj.AddComponent<AchievementSystem>();
            DontDestroyOnLoad(achievementObj);
            LogSystemInitialized("AchievementSystem");
        }
    }
    
    void InitializeStatisticsManager()
    {
        if (StatisticsManager.Instance == null)
        {
            GameObject statsObj = new GameObject("StatisticsManager");
            statsObj.AddComponent<StatisticsManager>();
            DontDestroyOnLoad(statsObj);
            LogSystemInitialized("StatisticsManager");
        }
    }
    
    void InitializeNetworkManager()
    {
        if (NetworkManager.Instance == null)
        {
            GameObject networkObj = new GameObject("NetworkManager");
            networkObj.AddComponent<NetworkManager>();
            DontDestroyOnLoad(networkObj);
            LogSystemInitialized("NetworkManager");
        }
    }
    
    void InitializeAnalyticsManager()
    {
        if (AnalyticsManager.Instance == null)
        {
            GameObject analyticsObj = new GameObject("AnalyticsManager");
            analyticsObj.AddComponent<AnalyticsManager>();
            DontDestroyOnLoad(analyticsObj);
            LogSystemInitialized("AnalyticsManager");
        }
    }
    
    void InitializeNotificationManager()
    {
        if (NotificationManager.Instance == null)
        {
            GameObject notificationObj = new GameObject("NotificationManager");
            notificationObj.AddComponent<NotificationManager>();
            DontDestroyOnLoad(notificationObj);
            LogSystemInitialized("NotificationManager");
        }
    }
    
    void InitializeCloudSaveManager()
    {
        if (CloudSaveManager.Instance == null)
        {
            GameObject cloudSaveObj = new GameObject("CloudSaveManager");
            cloudSaveObj.AddComponent<CloudSaveManager>();
            DontDestroyOnLoad(cloudSaveObj);
            LogSystemInitialized("CloudSaveManager");
        }
    }
    
    void InitializeAntiCheatManager()
    {
        if (AntiCheatManager.Instance == null)
        {
            GameObject antiCheatObj = new GameObject("AntiCheatManager");
            antiCheatObj.AddComponent<AntiCheatManager>();
            DontDestroyOnLoad(antiCheatObj);
            LogSystemInitialized("AntiCheatManager");
        }
    }
    
    void InitializeLocalizationSystem()
    {
        if (LocalizationSystem.Instance == null)
        {
            GameObject localizationObj = new GameObject("LocalizationSystem");
            localizationObj.AddComponent<LocalizationSystem>();
            DontDestroyOnLoad(localizationObj);
            LogSystemInitialized("LocalizationSystem");
        }
    }
    
    void InitializeAccessibilityManager()
    {
        if (AccessibilityManager.Instance == null)
        {
            GameObject accessibilityObj = new GameObject("AccessibilityManager");
            accessibilityObj.AddComponent<AccessibilityManager>();
            DontDestroyOnLoad(accessibilityObj);
            LogSystemInitialized("AccessibilityManager");
        }
    }
    
    void FinalizeInitialization()
    {
        initializationComplete = true;
        
        LogMessage("System initialization complete!");
        LogMessage("Initialized " + initializedSystems.Count + " systems:");
        
        foreach (string system in initializedSystems)
        {
            LogMessage("  - " + system);
        }
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"systems_initialized", initializedSystems.Count},
                {"initialization_time", Time.timeSinceLevelLoad}
            };
            AnalyticsManager.Instance.SendEvent("game_initialization_complete", parameters);
        }
        
        // Show welcome notification
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Welcome", 
                "ArcTank - Legends initialized successfully!");
        }
    }
    
    void LogSystemInitialized(string systemName)
    {
        initializedSystems.Add(systemName);
        if (showInitializationLog)
        {
            Debug.Log("Initialized: " + systemName);
        }
    }
    
    void LogMessage(string message)
    {
        if (showInitializationLog)
        {
            Debug.Log("[MasterController] " + message);
        }
    }
    
    // Public methods for manual initialization
    public void InitializeSpecificSystem<T>() where T : Component
    {
        string systemName = typeof(T).Name;
        
        // Check if system already exists
        if (FindObjectOfType<T>() != null)
        {
            Debug.Log(systemName + " already initialized");
            return;
        }
        
        // Create and initialize system
        GameObject systemObj = new GameObject(systemName);
        systemObj.AddComponent<T>();
        DontDestroyOnLoad(systemObj);
        
        LogSystemInitialized(systemName);
    }
    
    public bool IsInitializationComplete()
    {
        return initializationComplete;
    }
    
    public List<string> GetInitializedSystems()
    {
        return new List<string>(initializedSystems);
    }
    
    public int GetInitializedSystemCount()
    {
        return initializedSystems.Count;
    }
}