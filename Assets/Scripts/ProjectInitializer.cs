using UnityEngine;

public class ProjectInitializer : MonoBehaviour
{
    [Header("System References")]
    public GameManager gameManager;
    public AudioManager audioManager;
    public UIManager uiManager;
    public NetworkManager networkManager;
    
    [Header("Player Settings")]
    public bool loadPlayerData = true;
    public bool initializeEconomy = true;
    public bool setupInput = true;
    
    void Awake()
    {
        // Ensure we don't destroy this object when loading scenes
        DontDestroyOnLoad(gameObject);
        
        // Initialize core systems
        InitializeCoreSystems();
        
        // Load player data
        if (loadPlayerData)
        {
            LoadPlayerData();
        }
        
        // Set up input system
        if (setupInput)
        {
            SetupInputSystem();
        }
        
        Debug.Log("Project initialized successfully");
    }
    
    void InitializeCoreSystems()
    {
        // Ensure we have a GameManager
        if (gameManager == null)
        {
            GameObject gmObject = new GameObject("GameManager");
            gameManager = gmObject.AddComponent<GameManager>();
            DontDestroyOnLoad(gmObject);
        }
        
        // Ensure we have an AudioManager
        if (audioManager == null)
        {
            GameObject amObject = new GameObject("AudioManager");
            audioManager = amObject.AddComponent<AudioManager>();
            DontDestroyOnLoad(amObject);
        }
        
        // Ensure we have a UIManager
        if (uiManager == null)
        {
            GameObject uiObject = new GameObject("UIManager");
            uiManager = uiObject.AddComponent<UIManager>();
            DontDestroyOnLoad(uiObject);
        }
        
        // Ensure we have a NetworkManager
        if (networkManager == null)
        {
            GameObject nmObject = new GameObject("NetworkManager");
            networkManager = nmObject.AddComponent<NetworkManager>();
            DontDestroyOnLoad(nmObject);
        }
    }
    
    void LoadPlayerData()
    {
        // Load player preferences
        PlayerPrefs.Save();
        
        // In a real implementation, this would load:
        // - Player progress
        // - Unlocked items
        // - Currency balances
        // - Settings preferences
        // - Achievement progress
        
        Debug.Log("Player data loaded");
    }
    
    void SetupInputSystem()
    {
        // In a real implementation, this would set up:
        // - Control bindings
        // - Sensitivity settings
        // - Touch vs mouse preferences
        // - Accessibility options
        
        Debug.Log("Input system configured");
    }
    
    void Start()
    {
        // Show main menu
        if (uiManager != null)
        {
            uiManager.ShowMainMenu();
        }
    }
}