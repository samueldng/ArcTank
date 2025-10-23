using UnityEngine;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("UI Elements")]
    public Button localGameButton;
    public Button onlineGameButton;
    public Button storeButton;
    public Button settingsButton;
    public Button quitButton;
    
    [Header("Settings Panel")]
    public GameObject settingsPanel;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    public Toggle fullscreenToggle;
    
    [Header("Store Panel")]
    public GameObject storePanel;
    
    [Header("References")]
    public GameManager gameManager;
    
    void Start()
    {
        // Set up button listeners
        if (localGameButton != null)
            localGameButton.onClick.AddListener(StartLocalGame);
            
        if (onlineGameButton != null)
            onlineGameButton.onClick.AddListener(StartOnlineGame);
            
        if (storeButton != null)
            storeButton.onClick.AddListener(OpenStore);
            
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OpenSettings);
            
        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);
            
        // Set up settings panel
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
            
        if (storePanel != null)
            storePanel.SetActive(false);
            
        // Load saved settings
        LoadSettings();
    }
    
    public void StartLocalGame()
    {
        if (gameManager != null)
        {
            gameManager.StartLocalGame();
        }
    }
    
    public void StartOnlineGame()
    {
        if (gameManager != null)
        {
            gameManager.StartOnlineGame();
        }
    }
    
    public void OpenStore()
    {
        if (storePanel != null)
        {
            storePanel.SetActive(true);
        }
    }
    
    public void CloseStore()
    {
        if (storePanel != null)
        {
            storePanel.SetActive(false);
        }
    }
    
    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }
    
    public void CloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }
    
    public void SaveSettings()
    {
        // Save audio settings
        if (musicVolumeSlider != null)
            PlayerPrefs.SetFloat("MusicVolume", musicVolumeSlider.value);
            
        if (sfxVolumeSlider != null)
            PlayerPrefs.SetFloat("SFXVolume", sfxVolumeSlider.value);
            
        // Save fullscreen setting
        if (fullscreenToggle != null)
            PlayerPrefs.SetInt("Fullscreen", fullscreenToggle.isOn ? 1 : 0);
            
        PlayerPrefs.Save();
        
        // Apply settings
        ApplySettings();
    }
    
    void LoadSettings()
    {
        // Load audio settings
        if (musicVolumeSlider != null)
            musicVolumeSlider.value = PlayerPrefs.GetFloat("MusicVolume", 0.8f);
            
        if (sfxVolumeSlider != null)
            sfxVolumeSlider.value = PlayerPrefs.GetFloat("SFXVolume", 0.8f);
            
        // Load fullscreen setting
        if (fullscreenToggle != null)
            fullscreenToggle.isOn = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
            
        // Apply settings
        ApplySettings();
    }
    
    void ApplySettings()
    {
        // Apply audio settings
        if (musicVolumeSlider != null)
        {
            // Find and set music audio source volume
            AudioSource[] audioSources = FindObjectsOfType<AudioSource>();
            foreach (AudioSource source in audioSources)
            {
                // This is a simplified approach - in a real game, you'd categorize audio sources
                source.volume = musicVolumeSlider.value;
            }
        }
        
        // Apply fullscreen setting
        if (fullscreenToggle != null)
        {
            Screen.fullScreen = fullscreenToggle.isOn;
        }
    }
    
    public void QuitGame()
    {
        if (gameManager != null)
        {
            gameManager.QuitGame();
        }
    }
}