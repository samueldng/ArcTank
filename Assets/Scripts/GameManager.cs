using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    public GameMode gameMode = GameMode.Local;
    public int maxRounds = 5;
    
    [Header("References")]
    public PlayerTurnManager turnManager;
    public EconomyManager economyManager;
    public ItemSystem itemSystem;
    public UIManager uiManager;
    public WindController windController;
    
    [Header("Game State")]
    public GameState currentState = GameState.Menu;
    public int currentRound = 1;
    
    public enum GameMode
    {
        Local,
        Online
    }
    
    public enum GameState
    {
        Menu,
        Playing,
        Paused,
        RoundEnd,
        GameEnd
    }
    
    public static GameManager Instance;
    
    void Awake()
    {
        // Singleton pattern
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
        InitializeGame();
    }
    
    void InitializeGame()
    {
        // Load player data
        if (economyManager != null)
        {
            // Economy data is loaded automatically by EconomyManager
        }
        
        if (itemSystem != null)
        {
            // Item data is loaded automatically by ItemSystem
        }
        
        Debug.Log("Game initialized");
    }
    
    public void StartLocalGame()
    {
        gameMode = GameMode.Local;
        currentState = GameState.Playing;
        
        // Load battle scene
        SceneManager.LoadScene("BattleScene");
        
        Debug.Log("Starting local game");
    }
    
    public void StartOnlineGame()
    {
        gameMode = GameMode.Online;
        currentState = GameState.Playing;
        
        // Connect to network
        if (NetworkManager.Instance != null)
        {
            NetworkManager.Instance.ConnectToNetwork();
        }
        
        // Load battle scene
        SceneManager.LoadScene("BattleScene");
        
        Debug.Log("Starting online game");
    }
    
    public void PauseGame()
    {
        if (currentState == GameState.Playing)
        {
            currentState = GameState.Paused;
            Time.timeScale = 0f;
            
            if (uiManager != null)
            {
                uiManager.ShowPauseMenu();
            }
            
            Debug.Log("Game paused");
        }
    }
    
    public void ResumeGame()
    {
        if (currentState == GameState.Paused)
        {
            currentState = GameState.Playing;
            Time.timeScale = 1f;
            
            if (uiManager != null)
            {
                uiManager.HidePauseMenu();
            }
            
            Debug.Log("Game resumed");
        }
    }
    
    public void EndRound(bool player1Won)
    {
        currentState = GameState.RoundEnd;
        
        // Grant rewards
        if (economyManager != null)
        {
            economyManager.GrantMatchRewards(player1Won);
        }
        
        // Show round end UI
        Debug.Log("Round " + currentRound + " ended. Player " + (player1Won ? "1" : "2") + " won.");
        
        // Check if game should end
        if (currentRound >= maxRounds)
        {
            EndGame(player1Won);
        }
        else
        {
            // Start next round
            currentRound++;
            Invoke("StartNextRound", 3f);
        }
    }
    
    void StartNextRound()
    {
        currentState = GameState.Playing;
        Debug.Log("Starting round " + currentRound);
    }
    
    public void EndGame(bool player1Won)
    {
        currentState = GameState.GameEnd;
        
        // Show victory/defeat screen
        Debug.Log("Game ended. Player " + (player1Won ? "1" : "2") + " won!");
        
        // Return to main menu after delay
        Invoke("ReturnToMainMenu", 5f);
    }
    
    void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
        currentState = GameState.Menu;
        currentRound = 1;
    }
    
    public void QuitToMainMenu()
    {
        Time.timeScale = 1f; // Reset time scale
        SceneManager.LoadScene("MainMenu");
        currentState = GameState.Menu;
        currentRound = 1;
    }
    
    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
    
    void Update()
    {
        // Handle pause input
        if (Input.GetKeyDown(KeyCode.Escape) && currentState == GameState.Playing)
        {
            PauseGame();
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && currentState == GameState.Paused)
        {
            ResumeGame();
        }
    }
}