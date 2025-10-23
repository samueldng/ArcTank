using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject storePanel;
    
    [Header("Loading Settings")]
    public float loadingDelay = 1.0f;
    
    void Start()
    {
        ShowMainMenu();
    }
    
    public void PlayLocalGame()
    {
        Debug.Log("Starting local game...");
        Invoke("LoadBattleScene", loadingDelay);
    }
    
    public void PlayOnlineGame()
    {
        Debug.Log("Connecting to online game...");
        // In a full implementation, this would connect to Photon/Nakama
        Invoke("LoadBattleScene", loadingDelay);
    }
    
    void LoadBattleScene()
    {
        SceneManager.LoadScene("BattleScene");
    }
    
    public void OpenSettings()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }
    
    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }
    
    public void OpenStore()
    {
        mainMenuPanel.SetActive(false);
        storePanel.SetActive(true);
    }
    
    public void CloseStore()
    {
        storePanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }
    
    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        settingsPanel.SetActive(false);
        storePanel.SetActive(false);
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