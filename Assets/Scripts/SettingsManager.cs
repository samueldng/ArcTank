using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using System.Collections.Generic;

public class SettingsManager : MonoBehaviour
{
    [Header("Settings References")]
    public AudioMixer audioMixer;
    public Dropdown resolutionDropdown;
    public Dropdown qualityDropdown;
    public Toggle fullscreenToggle;
    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    public Slider sensitivitySlider;
    public Toggle aimAssistToggle;
    public Toggle vibrationsToggle;
    public Dropdown languageDropdown;
    public Dropdown fpsLimitDropdown;
    
    [Header("UI References")]
    public GameObject settingsPanel;
    public Button applyButton;
    public Button resetButton;
    
    private Resolution[] resolutions;
    private List<string> qualityLevels;
    private List<string> languages;
    private List<string> fpsLimits;
    
    private GameSettings currentSettings;
    
    public static SettingsManager Instance;
    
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
        LoadSettings();
        SetupUI();
        ApplySettings();
    }
    
    void LoadSettings()
    {
        currentSettings = new GameSettings();
        
        // Load settings from PlayerPrefs
        currentSettings.resolutionWidth = PlayerPrefs.GetInt("ResolutionWidth", Screen.currentResolution.width);
        currentSettings.resolutionHeight = PlayerPrefs.GetInt("ResolutionHeight", Screen.currentResolution.height);
        currentSettings.isFullscreen = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
        currentSettings.qualityLevel = PlayerPrefs.GetInt("QualityLevel", QualitySettings.GetQualityLevel());
        currentSettings.masterVolume = PlayerPrefs.GetFloat("MasterVolume", 0.8f);
        currentSettings.musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
        currentSettings.sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 0.8f);
        currentSettings.sensitivity = PlayerPrefs.GetFloat("Sensitivity", 1.0f);
        currentSettings.aimAssist = PlayerPrefs.GetInt("AimAssist", 0) == 1;
        currentSettings.vibrations = PlayerPrefs.GetInt("Vibrations", 1) == 1;
        currentSettings.language = PlayerPrefs.GetString("Language", "English");
        currentSettings.fpsLimit = PlayerPrefs.GetInt("FPSLimit", 60);
    }
    
    void SaveSettings()
    {
        // Save settings to PlayerPrefs
        PlayerPrefs.SetInt("ResolutionWidth", currentSettings.resolutionWidth);
        PlayerPrefs.SetInt("ResolutionHeight", currentSettings.resolutionHeight);
        PlayerPrefs.SetInt("Fullscreen", currentSettings.isFullscreen ? 1 : 0);
        PlayerPrefs.SetInt("QualityLevel", currentSettings.qualityLevel);
        PlayerPrefs.SetFloat("MasterVolume", currentSettings.masterVolume);
        PlayerPrefs.SetFloat("MusicVolume", currentSettings.musicVolume);
        PlayerPrefs.SetFloat("SFXVolume", currentSettings.sfxVolume);
        PlayerPrefs.SetFloat("Sensitivity", currentSettings.sensitivity);
        PlayerPrefs.SetInt("AimAssist", currentSettings.aimAssist ? 1 : 0);
        PlayerPrefs.SetInt("Vibrations", currentSettings.vibrations ? 1 : 0);
        PlayerPrefs.SetString("Language", currentSettings.language);
        PlayerPrefs.SetInt("FPSLimit", currentSettings.fpsLimit);
        PlayerPrefs.Save();
    }
    
    void SetupUI()
    {
        // Setup resolution dropdown
        if (resolutionDropdown != null)
        {
            resolutions = Screen.resolutions;
            resolutionDropdown.ClearOptions();
            
            List<string> options = new List<string>();
            int currentResolutionIndex = 0;
            
            for (int i = 0; i < resolutions.Length; i++)
            {
                string option = resolutions[i].width + " x " + resolutions[i].height;
                options.Add(option);
                
                if (resolutions[i].width == currentSettings.resolutionWidth &&
                    resolutions[i].height == currentSettings.resolutionHeight)
                {
                    currentResolutionIndex = i;
                }
            }
            
            resolutionDropdown.AddOptions(options);
            resolutionDropdown.value = currentResolutionIndex;
            resolutionDropdown.RefreshShownValue();
        }
        
        // Setup quality dropdown
        if (qualityDropdown != null)
        {
            qualityLevels = new List<string>(QualitySettings.names);
            qualityDropdown.ClearOptions();
            qualityDropdown.AddOptions(qualityLevels);
            qualityDropdown.value = currentSettings.qualityLevel;
            qualityDropdown.RefreshShownValue();
        }
        
        // Setup fullscreen toggle
        if (fullscreenToggle != null)
        {
            fullscreenToggle.isOn = currentSettings.isFullscreen;
        }
        
        // Setup volume sliders
        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.value = currentSettings.masterVolume;
        }
        
        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.value = currentSettings.musicVolume;
        }
        
        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.value = currentSettings.sfxVolume;
        }
        
        // Setup sensitivity slider
        if (sensitivitySlider != null)
        {
            sensitivitySlider.value = currentSettings.sensitivity;
        }
        
        // Setup aim assist toggle
        if (aimAssistToggle != null)
        {
            aimAssistToggle.isOn = currentSettings.aimAssist;
        }
        
        // Setup vibrations toggle
        if (vibrationsToggle != null)
        {
            vibrationsToggle.isOn = currentSettings.vibrations;
        }
        
        // Setup language dropdown
        if (languageDropdown != null)
        {
            languages = new List<string> { "English", "Portuguese", "Spanish", "French", "German" };
            languageDropdown.ClearOptions();
            languageDropdown.AddOptions(languages);
            
            int languageIndex = languages.IndexOf(currentSettings.language);
            if (languageIndex >= 0)
            {
                languageDropdown.value = languageIndex;
            }
            languageDropdown.RefreshShownValue();
        }
        
        // Setup FPS limit dropdown
        if (fpsLimitDropdown != null)
        {
            fpsLimits = new List<string> { "30", "60", "90", "120", "Unlimited" };
            fpsLimitDropdown.ClearOptions();
            fpsLimitDropdown.AddOptions(fpsLimits);
            
            string fpsString = currentSettings.fpsLimit == 0 ? "Unlimited" : currentSettings.fpsLimit.ToString();
            int fpsIndex = fpsLimits.IndexOf(fpsString);
            if (fpsIndex >= 0)
            {
                fpsLimitDropdown.value = fpsIndex;
            }
            fpsLimitDropdown.RefreshShownValue();
        }
        
        // Setup buttons
        if (applyButton != null)
        {
            applyButton.onClick.AddListener(ApplySettings);
        }
        
        if (resetButton != null)
        {
            resetButton.onClick.AddListener(ResetSettings);
        }
    }
    
    public void ApplySettings()
    {
        // Apply resolution and fullscreen
        if (resolutionDropdown != null && resolutions.Length > 0)
        {
            Resolution resolution = resolutions[resolutionDropdown.value];
            currentSettings.resolutionWidth = resolution.width;
            currentSettings.resolutionHeight = resolution.height;
            Screen.SetResolution(resolution.width, resolution.height, currentSettings.isFullscreen);
        }
        
        if (fullscreenToggle != null)
        {
            currentSettings.isFullscreen = fullscreenToggle.isOn;
            Screen.fullScreen = currentSettings.isFullscreen;
        }
        
        // Apply quality settings
        if (qualityDropdown != null)
        {
            currentSettings.qualityLevel = qualityDropdown.value;
            QualitySettings.SetQualityLevel(currentSettings.qualityLevel);
        }
        
        // Apply audio settings
        if (masterVolumeSlider != null)
        {
            currentSettings.masterVolume = masterVolumeSlider.value;
            if (audioMixer != null)
            {
                audioMixer.SetFloat("MasterVolume", Mathf.Log10(currentSettings.masterVolume) * 20);
            }
        }
        
        if (musicVolumeSlider != null)
        {
            currentSettings.musicVolume = musicVolumeSlider.value;
            if (audioMixer != null)
            {
                audioMixer.SetFloat("MusicVolume", Mathf.Log10(currentSettings.musicVolume) * 20);
            }
        }
        
        if (sfxVolumeSlider != null)
        {
            currentSettings.sfxVolume = sfxVolumeSlider.value;
            if (audioMixer != null)
            {
                audioMixer.SetFloat("SFXVolume", Mathf.Log10(currentSettings.sfxVolume) * 20);
            }
        }
        
        // Apply gameplay settings
        if (sensitivitySlider != null)
        {
            currentSettings.sensitivity = sensitivitySlider.value;
        }
        
        if (aimAssistToggle != null)
        {
            currentSettings.aimAssist = aimAssistToggle.isOn;
        }
        
        if (vibrationsToggle != null)
        {
            currentSettings.vibrations = vibrationsToggle.isOn;
        }
        
        // Apply language
        if (languageDropdown != null && languages.Count > 0)
        {
            currentSettings.language = languages[languageDropdown.value];
        }
        
        // Apply FPS limit
        if (fpsLimitDropdown != null && fpsLimits.Count > 0)
        {
            string selectedFPS = fpsLimits[fpsLimitDropdown.value];
            currentSettings.fpsLimit = selectedFPS == "Unlimited" ? 0 : int.Parse(selectedFPS);
            Application.targetFrameRate = currentSettings.fpsLimit;
        }
        
        // Save settings
        SaveSettings();
        
        // Show notification
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Settings", "Settings applied successfully!");
        }
        
        Debug.Log("Settings applied");
    }
    
    public void ResetSettings()
    {
        // Reset to default settings
        currentSettings = new GameSettings();
        
        // Update UI to reflect defaults
        SetupUI();
        
        // Apply settings
        ApplySettings();
        
        // Show notification
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowInfo("Settings", "Settings reset to default values");
        }
        
        Debug.Log("Settings reset to defaults");
    }
    
    public void ShowSettingsPanel()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }
    
    public void HideSettingsPanel()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }
    
    // Getter methods for other systems
    public float GetMasterVolume()
    {
        return currentSettings.masterVolume;
    }
    
    public float GetMusicVolume()
    {
        return currentSettings.musicVolume;
    }
    
    public float GetSFXVolume()
    {
        return currentSettings.sfxVolume;
    }
    
    public float GetSensitivity()
    {
        return currentSettings.sensitivity;
    }
    
    public bool GetAimAssist()
    {
        return currentSettings.aimAssist;
    }
    
    public bool GetVibrations()
    {
        return currentSettings.vibrations;
    }
    
    public string GetLanguage()
    {
        return currentSettings.language;
    }
    
    public int GetFPSLimit()
    {
        return currentSettings.fpsLimit;
    }
}

[System.Serializable]
public class GameSettings
{
    public int resolutionWidth = 1920;
    public int resolutionHeight = 1080;
    public bool isFullscreen = true;
    public int qualityLevel = 3;
    public float masterVolume = 0.8f;
    public float musicVolume = 0.7f;
    public float sfxVolume = 0.8f;
    public float sensitivity = 1.0f;
    public bool aimAssist = false;
    public bool vibrations = true;
    public string language = "English";
    public int fpsLimit = 60;
}