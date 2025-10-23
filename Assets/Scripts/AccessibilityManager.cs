using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class AccessibilityManager : MonoBehaviour
{
    [Header("Accessibility Settings")]
    public bool enableAccessibility = true;
    public bool savePreferences = true;
    
    [Header("Visual Accessibility")]
    public bool highContrastMode = false;
    public float uiScale = 1.0f;
    public bool largeText = false;
    public bool colorBlindMode = false;
    public ColorBlindType colorBlindType = ColorBlindType.Normal;
    public bool reduceMotion = false;
    public bool screenReaderSupport = false;
    
    [Header("Audio Accessibility")]
    public bool subtitles = true;
    public float subtitleSize = 1.0f;
    public bool subtitleBackground = true;
    public float audioVolume = 1.0f;
    public bool monoAudio = false;
    
    [Header("Input Accessibility")]
    public bool remappableControls = true;
    public float inputSensitivity = 1.0f;
    public bool toggleAimMode = false;
    public float holdTime = 0.5f;
    public bool autoAim = false;
    
    [Header("Cognitive Accessibility")]
    public bool simplifiedUI = false;
    public bool pauseOnFocusLost = true;
    public bool confirmActions = true;
    public float textToSpeechSpeed = 1.0f;
    
    [Header("UI References")]
    public GameObject accessibilityPanel;
    public Slider uiScaleSlider;
    public Slider subtitleSizeSlider;
    public Slider audioVolumeSlider;
    public Slider inputSensitivitySlider;
    public Slider textToSpeechSpeedSlider;
    public Toggle highContrastToggle;
    public Toggle largeTextToggle;
    public Toggle colorBlindToggle;
    public Toggle reduceMotionToggle;
    public Toggle subtitlesToggle;
    public Toggle monoAudioToggle;
    public Toggle simplifiedUIToggle;
    public Toggle confirmActionsToggle;
    public Dropdown colorBlindDropdown;
    
    private string prefsKeyPrefix = "Accessibility_";
    
    public static AccessibilityManager Instance;
    
    public enum ColorBlindType
    {
        Normal,
        Protanopia,
        Protanomaly,
        Deuteranopia,
        Deuteranomaly,
        Tritanopia,
        Tritanomaly,
        Achromatopsia,
        Achromatomaly
    }
    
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
        LoadAccessibilityPreferences();
        ApplyAccessibilitySettings();
        SetupUI();
    }
    
    void LoadAccessibilityPreferences()
    {
        if (!savePreferences) return;
        
        highContrastMode = PlayerPrefs.GetInt(prefsKeyPrefix + "HighContrast", 0) == 1;
        uiScale = PlayerPrefs.GetFloat(prefsKeyPrefix + "UIScale", 1.0f);
        largeText = PlayerPrefs.GetInt(prefsKeyPrefix + "LargeText", 0) == 1;
        colorBlindMode = PlayerPrefs.GetInt(prefsKeyPrefix + "ColorBlind", 0) == 1;
        colorBlindType = (ColorBlindType)PlayerPrefs.GetInt(prefsKeyPrefix + "ColorBlindType", 0);
        reduceMotion = PlayerPrefs.GetInt(prefsKeyPrefix + "ReduceMotion", 0) == 1;
        screenReaderSupport = PlayerPrefs.GetInt(prefsKeyPrefix + "ScreenReader", 0) == 1;
        subtitles = PlayerPrefs.GetInt(prefsKeyPrefix + "Subtitles", 1) == 1;
        subtitleSize = PlayerPrefs.GetFloat(prefsKeyPrefix + "SubtitleSize", 1.0f);
        audioVolume = PlayerPrefs.GetFloat(prefsKeyPrefix + "AudioVolume", 1.0f);
        monoAudio = PlayerPrefs.GetInt(prefsKeyPrefix + "MonoAudio", 0) == 1;
        simplifiedUI = PlayerPrefs.GetInt(prefsKeyPrefix + "SimplifiedUI", 0) == 1;
        confirmActions = PlayerPrefs.GetInt(prefsKeyPrefix + "ConfirmActions", 1) == 1;
        inputSensitivity = PlayerPrefs.GetFloat(prefsKeyPrefix + "InputSensitivity", 1.0f);
        textToSpeechSpeed = PlayerPrefs.GetFloat(prefsKeyPrefix + "TextToSpeechSpeed", 1.0f);
    }
    
    void SaveAccessibilityPreferences()
    {
        if (!savePreferences) return;
        
        PlayerPrefs.SetInt(prefsKeyPrefix + "HighContrast", highContrastMode ? 1 : 0);
        PlayerPrefs.SetFloat(prefsKeyPrefix + "UIScale", uiScale);
        PlayerPrefs.SetInt(prefsKeyPrefix + "LargeText", largeText ? 1 : 0);
        PlayerPrefs.SetInt(prefsKeyPrefix + "ColorBlind", colorBlindMode ? 1 : 0);
        PlayerPrefs.SetInt(prefsKeyPrefix + "ColorBlindType", (int)colorBlindType);
        PlayerPrefs.SetInt(prefsKeyPrefix + "ReduceMotion", reduceMotion ? 1 : 0);
        PlayerPrefs.SetInt(prefsKeyPrefix + "ScreenReader", screenReaderSupport ? 1 : 0);
        PlayerPrefs.SetInt(prefsKeyPrefix + "Subtitles", subtitles ? 1 : 0);
        PlayerPrefs.SetFloat(prefsKeyPrefix + "SubtitleSize", subtitleSize);
        PlayerPrefs.SetFloat(prefsKeyPrefix + "AudioVolume", audioVolume);
        PlayerPrefs.SetInt(prefsKeyPrefix + "MonoAudio", monoAudio ? 1 : 0);
        PlayerPrefs.SetInt(prefsKeyPrefix + "SimplifiedUI", simplifiedUI ? 1 : 0);
        PlayerPrefs.SetInt(prefsKeyPrefix + "ConfirmActions", confirmActions ? 1 : 0);
        PlayerPrefs.SetFloat(prefsKeyPrefix + "InputSensitivity", inputSensitivity);
        PlayerPrefs.SetFloat(prefsKeyPrefix + "TextToSpeechSpeed", textToSpeechSpeed);
        PlayerPrefs.Save();
    }
    
    void SetupUI()
    {
        // Setup sliders
        if (uiScaleSlider != null)
        {
            uiScaleSlider.value = uiScale;
            uiScaleSlider.onValueChanged.AddListener(OnUIScaleChanged);
        }
        
        if (subtitleSizeSlider != null)
        {
            subtitleSizeSlider.value = subtitleSize;
            subtitleSizeSlider.onValueChanged.AddListener(OnSubtitleSizeChanged);
        }
        
        if (audioVolumeSlider != null)
        {
            audioVolumeSlider.value = audioVolume;
            audioVolumeSlider.onValueChanged.AddListener(OnAudioVolumeChanged);
        }
        
        if (inputSensitivitySlider != null)
        {
            inputSensitivitySlider.value = inputSensitivity;
            inputSensitivitySlider.onValueChanged.AddListener(OnInputSensitivityChanged);
        }
        
        if (textToSpeechSpeedSlider != null)
        {
            textToSpeechSpeedSlider.value = textToSpeechSpeed;
            textToSpeechSpeedSlider.onValueChanged.AddListener(OnTextToSpeechSpeedChanged);
        }
        
        // Setup toggles
        if (highContrastToggle != null)
        {
            highContrastToggle.isOn = highContrastMode;
            highContrastToggle.onValueChanged.AddListener(OnHighContrastChanged);
        }
        
        if (largeTextToggle != null)
        {
            largeTextToggle.isOn = largeText;
            largeTextToggle.onValueChanged.AddListener(OnLargeTextChanged);
        }
        
        if (colorBlindToggle != null)
        {
            colorBlindToggle.isOn = colorBlindMode;
            colorBlindToggle.onValueChanged.AddListener(OnColorBlindChanged);
        }
        
        if (reduceMotionToggle != null)
        {
            reduceMotionToggle.isOn = reduceMotion;
            reduceMotionToggle.onValueChanged.AddListener(OnReduceMotionChanged);
        }
        
        if (subtitlesToggle != null)
        {
            subtitlesToggle.isOn = subtitles;
            subtitlesToggle.onValueChanged.AddListener(OnSubtitlesChanged);
        }
        
        if (monoAudioToggle != null)
        {
            monoAudioToggle.isOn = monoAudio;
            monoAudioToggle.onValueChanged.AddListener(OnMonoAudioChanged);
        }
        
        if (simplifiedUIToggle != null)
        {
            simplifiedUIToggle.isOn = simplifiedUI;
            simplifiedUIToggle.onValueChanged.AddListener(OnSimplifiedUIChanged);
        }
        
        if (confirmActionsToggle != null)
        {
            confirmActionsToggle.isOn = confirmActions;
            confirmActionsToggle.onValueChanged.AddListener(OnConfirmActionsChanged);
        }
        
        // Setup color blind dropdown
        if (colorBlindDropdown != null)
        {
            colorBlindDropdown.ClearOptions();
            List<string> options = new List<string>();
            foreach (ColorBlindType type in System.Enum.GetValues(typeof(ColorBlindType)))
            {
                options.Add(type.ToString());
            }
            colorBlindDropdown.AddOptions(options);
            colorBlindDropdown.value = (int)colorBlindType;
            colorBlindDropdown.onValueChanged.AddListener(OnColorBlindTypeChanged);
        }
    }
    
    public void ApplyAccessibilitySettings()
    {
        if (!enableAccessibility) return;
        
        // Apply visual settings
        ApplyVisualAccessibility();
        
        // Apply audio settings
        ApplyAudioAccessibility();
        
        // Apply input settings
        ApplyInputAccessibility();
        
        // Apply cognitive settings
        ApplyCognitiveAccessibility();
        
        // Save preferences
        SaveAccessibilityPreferences();
        
        Debug.Log("Accessibility settings applied");
    }
    
    void ApplyVisualAccessibility()
    {
        // Apply UI scale
        if (CanvasScalerManager.Instance != null)
        {
            CanvasScalerManager.Instance.SetScale(uiScale);
        }
        
        // Apply high contrast mode
        if (highContrastMode)
        {
            // Enable high contrast shaders or materials
            Debug.Log("High contrast mode enabled");
        }
        
        // Apply large text
        if (largeText)
        {
            // Increase font sizes
            Debug.Log("Large text mode enabled");
        }
        
        // Apply color blind adjustments
        if (colorBlindMode)
        {
            ApplyColorBlindFilter();
        }
        
        // Apply motion reduction
        if (reduceMotion)
        {
            // Reduce or disable animations
            Debug.Log("Reduced motion enabled");
        }
    }
    
    void ApplyAudioAccessibility()
    {
        // Apply audio volume
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMasterVolume(audioVolume);
        }
        
        // Apply mono audio
        if (monoAudio)
        {
            // Enable mono audio processing
            Debug.Log("Mono audio enabled");
        }
        
        // Apply subtitles
        if (SubtitleManager.Instance != null)
        {
            SubtitleManager.Instance.SetSubtitlesEnabled(subtitles);
            SubtitleManager.Instance.SetSubtitleSize(subtitleSize);
        }
    }
    
    void ApplyInputAccessibility()
    {
        // Apply input sensitivity
        if (InputManager.Instance != null)
        {
            // This would need to be implemented in InputManager
            Debug.Log("Input sensitivity set to: " + inputSensitivity);
        }
        
        // Apply toggle aim mode
        if (toggleAimMode)
        {
            // Enable toggle aim instead of hold aim
            Debug.Log("Toggle aim mode enabled");
        }
    }
    
    void ApplyCognitiveAccessibility()
    {
        // Apply simplified UI
        if (simplifiedUI)
        {
            // Hide complex UI elements
            Debug.Log("Simplified UI enabled");
        }
        
        // Apply action confirmation
        if (confirmActions)
        {
            // Enable confirmation dialogs
            Debug.Log("Action confirmation enabled");
        }
    }
    
    void ApplyColorBlindFilter()
    {
        // Apply color blind filter based on type
        switch (colorBlindType)
        {
            case ColorBlindType.Protanopia:
                Debug.Log("Protanopia color filter applied");
                break;
            case ColorBlindType.Deuteranopia:
                Debug.Log("Deuteranopia color filter applied");
                break;
            case ColorBlindType.Tritanopia:
                Debug.Log("Tritanopia color filter applied");
                break;
            default:
                Debug.Log("Color blind filter applied: " + colorBlindType);
                break;
        }
    }
    
    // UI Event Handlers
    void OnUIScaleChanged(float value)
    {
        uiScale = value;
        ApplyVisualAccessibility();
    }
    
    void OnSubtitleSizeChanged(float value)
    {
        subtitleSize = value;
        if (SubtitleManager.Instance != null)
        {
            SubtitleManager.Instance.SetSubtitleSize(value);
        }
    }
    
    void OnAudioVolumeChanged(float value)
    {
        audioVolume = value;
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMasterVolume(value);
        }
    }
    
    void OnInputSensitivityChanged(float value)
    {
        inputSensitivity = value;
        // This would need to be implemented in InputManager
    }
    
    void OnTextToSpeechSpeedChanged(float value)
    {
        textToSpeechSpeed = value;
        // This would need to be implemented in TextToSpeechManager
    }
    
    void OnHighContrastChanged(bool value)
    {
        highContrastMode = value;
        ApplyVisualAccessibility();
    }
    
    void OnLargeTextChanged(bool value)
    {
        largeText = value;
        ApplyVisualAccessibility();
    }
    
    void OnColorBlindChanged(bool value)
    {
        colorBlindMode = value;
        ApplyVisualAccessibility();
    }
    
    void OnColorBlindTypeChanged(int value)
    {
        colorBlindType = (ColorBlindType)value;
        if (colorBlindMode)
        {
            ApplyVisualAccessibility();
        }
    }
    
    void OnReduceMotionChanged(bool value)
    {
        reduceMotion = value;
        ApplyVisualAccessibility();
    }
    
    void OnSubtitlesChanged(bool value)
    {
        subtitles = value;
        if (SubtitleManager.Instance != null)
        {
            SubtitleManager.Instance.SetSubtitlesEnabled(value);
        }
    }
    
    void OnMonoAudioChanged(bool value)
    {
        monoAudio = value;
        ApplyAudioAccessibility();
    }
    
    void OnSimplifiedUIChanged(bool value)
    {
        simplifiedUI = value;
        ApplyCognitiveAccessibility();
    }
    
    void OnConfirmActionsChanged(bool value)
    {
        confirmActions = value;
        // This would affect UI confirmation dialogs
    }
    
    public void ShowAccessibilityPanel()
    {
        if (accessibilityPanel != null)
        {
            accessibilityPanel.SetActive(true);
        }
    }
    
    public void HideAccessibilityPanel()
    {
        if (accessibilityPanel != null)
        {
            accessibilityPanel.SetActive(false);
        }
    }
    
    // Getter methods
    public bool IsHighContrastMode()
    {
        return highContrastMode;
    }
    
    public float GetUIScale()
    {
        return uiScale;
    }
    
    public bool IsLargeText()
    {
        return largeText;
    }
    
    public bool IsColorBlindMode()
    {
        return colorBlindMode;
    }
    
    public ColorBlindType GetColorBlindType()
    {
        return colorBlindType;
    }
    
    public bool IsReduceMotion()
    {
        return reduceMotion;
    }
    
    public bool AreSubtitlesEnabled()
    {
        return subtitles;
    }
    
    public float GetSubtitleSize()
    {
        return subtitleSize;
    }
    
    public float GetAudioVolume()
    {
        return audioVolume;
    }
    
    public bool IsMonoAudio()
    {
        return monoAudio;
    }
    
    public bool IsSimplifiedUI()
    {
        return simplifiedUI;
    }
    
    public bool IsConfirmActions()
    {
        return confirmActions;
    }
    
    public float GetInputSensitivity()
    {
        return inputSensitivity;
    }
    
    public float GetTextToSpeechSpeed()
    {
        return textToSpeechSpeed;
    }
    
    public bool IsAccessibilityEnabled()
    {
        return enableAccessibility;
    }
    
    public void SetAccessibilityEnabled(bool enabled)
    {
        enableAccessibility = enabled;
    }
}

// Helper class for managing canvas scaler
public class CanvasScalerManager : MonoBehaviour
{
    public static CanvasScalerManager Instance;
    private CanvasScaler canvasScaler;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            canvasScaler = GetComponent<CanvasScaler>();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void SetScale(float scale)
    {
        if (canvasScaler != null)
        {
            canvasScaler.scaleFactor = scale;
        }
    }
}