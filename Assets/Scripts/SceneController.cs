using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    [Header("Loading Settings")]
    public float loadingDelay = 1.0f;
    
    public static SceneController Instance;
    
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
    
    public void LoadMainMenu()
    {
        LoadScene("MainMenu");
    }
    
    public void LoadBattleScene()
    {
        LoadScene("BattleScene");
    }
    
    public void LoadInventoryScene()
    {
        LoadScene("InventoryScene");
    }
    
    public void LoadStoreScene()
    {
        LoadScene("StoreScene");
    }
    
    public void LoadScene(string sceneName)
    {
        Debug.Log("Loading scene: " + sceneName);
        Invoke("LoadSceneDelayed", loadingDelay);
    }
    
    void LoadSceneDelayed()
    {
        // In a real implementation, you might want to show a loading screen here
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public void LoadSceneAsync(string sceneName)
    {
        Debug.Log("Loading scene asynchronously: " + sceneName);
        StartCoroutine(LoadSceneAsyncCoroutine(sceneName));
    }
    
    System.Collections.IEnumerator LoadSceneAsyncCoroutine(string sceneName)
    {
        // Show loading screen
        // ShowLoadingScreen(true);
        
        // Begin loading
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        
        // Wait until the asynchronous scene fully loads
        while (!asyncLoad.isDone)
        {
            // Update loading progress
            float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
            Debug.Log("Loading progress: " + (progress * 100) + "%");
            
            yield return null;
        }
        
        // Hide loading screen
        // ShowLoadingScreen(false);
    }
    
    public void ReloadCurrentScene()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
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
}