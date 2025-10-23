using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[System.Serializable]
public class SubtitleEntry
{
    public string id;
    public string text;
    public float startTime;
    public float endTime;
    public string speaker;
    public SubtitleType type;
    
    public enum SubtitleType
    {
        Dialogue,
        Narration,
        SoundEffect,
        Notification
    }
}

public class SubtitleManager : MonoBehaviour
{
    [Header("Subtitle Settings")]
    public bool enableSubtitles = true;
    public float subtitleDuration = 5f;
    public int maxSubtitleLines = 3;
    public bool showSpeakerNames = true;
    public bool showBackground = true;
    
    [Header("UI References")]
    public GameObject subtitlePanel;
    public Text subtitleText;
    public Image subtitleBackground;
    public VerticalLayoutGroup subtitleLayout;
    
    [Header("Styling")]
    public Font subtitleFont;
    public int baseFontSize = 24;
    public Color subtitleColor = Color.white;
    public Color speakerColor = Color.yellow;
    public Color backgroundColor = new Color(0, 0, 0, 0.7f);
    
    private Queue<SubtitleEntry> subtitleQueue = new Queue<SubtitleEntry>();
    private SubtitleEntry currentSubtitle;
    private float subtitleTimer = 0f;
    private List<SubtitleEntry> activeSubtitles = new List<SubtitleEntry>();
    
    public static SubtitleManager Instance;
    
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
        InitializeSubtitlePanel();
        LoadSubtitleSettings();
    }
    
    void Update()
    {
        if (!enableSubtitles) return;
        
        UpdateSubtitles();
    }
    
    void InitializeSubtitlePanel()
    {
        if (subtitlePanel == null) return;
        
        // Set up subtitle text
        if (subtitleText != null)
        {
            subtitleText.font = subtitleFont;
            subtitleText.fontSize = baseFontSize;
            subtitleText.color = subtitleColor;
            subtitleText.alignment = TextAnchor.LowerCenter;
        }
        
        // Set up background
        if (subtitleBackground != null)
        {
            subtitleBackground.color = backgroundColor;
            subtitleBackground.enabled = showBackground;
        }
        
        // Hide panel initially
        subtitlePanel.SetActive(false);
    }
    
    void LoadSubtitleSettings()
    {
        enableSubtitles = PlayerPrefs.GetInt("Subtitles_Enabled", 1) == 1;
        subtitleDuration = PlayerPrefs.GetFloat("Subtitles_Duration", 5f);
        maxSubtitleLines = PlayerPrefs.GetInt("Subtitles_MaxLines", 3);
        showSpeakerNames = PlayerPrefs.GetInt("Subtitles_ShowSpeaker", 1) == 1;
        showBackground = PlayerPrefs.GetInt("Subtitles_ShowBackground", 1) == 1;
    }
    
    void SaveSubtitleSettings()
    {
        PlayerPrefs.SetInt("Subtitles_Enabled", enableSubtitles ? 1 : 0);
        PlayerPrefs.SetFloat("Subtitles_Duration", subtitleDuration);
        PlayerPrefs.SetInt("Subtitles_MaxLines", maxSubtitleLines);
        PlayerPrefs.SetInt("Subtitles_ShowSpeaker", showSpeakerNames ? 1 : 0);
        PlayerPrefs.SetInt("Subtitles_ShowBackground", showBackground ? 1 : 0);
        PlayerPrefs.Save();
    }
    
    void UpdateSubtitles()
    {
        if (currentSubtitle != null)
        {
            subtitleTimer += Time.deltaTime;
            
            if (subtitleTimer >= subtitleDuration)
            {
                HideCurrentSubtitle();
            }
        }
        else if (subtitleQueue.Count > 0)
        {
            ShowNextSubtitle();
        }
    }
    
    public void ShowSubtitle(string text, string speaker = "", SubtitleEntry.SubtitleType type = SubtitleEntry.SubtitleType.Dialogue)
    {
        if (!enableSubtitles) return;
        
        SubtitleEntry subtitle = new SubtitleEntry
        {
            id = "subtitle_" + System.DateTime.Now.Ticks,
            text = text,
            speaker = speaker,
            type = type,
            startTime = Time.time,
            endTime = Time.time + subtitleDuration
        };
        
        ShowSubtitle(subtitle);
    }
    
    public void ShowSubtitle(SubtitleEntry subtitle)
    {
        if (!enableSubtitles) return;
        
        // Add to queue if we already have a subtitle showing
        if (currentSubtitle != null)
        {
            subtitleQueue.Enqueue(subtitle);
        }
        else
        {
            DisplaySubtitle(subtitle);
        }
    }
    
    void DisplaySubtitle(SubtitleEntry subtitle)
    {
        currentSubtitle = subtitle;
        subtitleTimer = 0f;
        
        // Format subtitle text
        string displayText = "";
        if (showSpeakerNames && !string.IsNullOrEmpty(subtitle.speaker))
        {
            displayText = "<color=#" + ColorToHex(speakerColor) + "><b>" + subtitle.speaker + ":</b></color> " + subtitle.text;
        }
        else
        {
            displayText = subtitle.text;
        }
        
        // Update UI
        if (subtitleText != null)
        {
            subtitleText.text = displayText;
        }
        
        if (subtitlePanel != null)
        {
            subtitlePanel.SetActive(true);
        }
        
        // Apply styling based on type
        ApplySubtitleStyling(subtitle.type);
        
        Debug.Log("Subtitle shown: " + displayText);
    }
    
    void ShowNextSubtitle()
    {
        if (subtitleQueue.Count > 0)
        {
            SubtitleEntry nextSubtitle = subtitleQueue.Dequeue();
            DisplaySubtitle(nextSubtitle);
        }
    }
    
    void HideCurrentSubtitle()
    {
        currentSubtitle = null;
        
        if (subtitlePanel != null)
        {
            subtitlePanel.SetActive(false);
        }
        
        // Show next subtitle if available
        if (subtitleQueue.Count > 0)
        {
            ShowNextSubtitle();
        }
    }
    
    void ApplySubtitleStyling(SubtitleEntry.SubtitleType type)
    {
        if (subtitleText == null) return;
        
        switch (type)
        {
            case SubtitleEntry.SubtitleType.Dialogue:
                subtitleText.fontStyle = FontStyle.Normal;
                break;
            case SubtitleEntry.SubtitleType.Narration:
                subtitleText.fontStyle = FontStyle.Italic;
                break;
            case SubtitleEntry.SubtitleType.SoundEffect:
                subtitleText.fontStyle = FontStyle.Bold;
                break;
            case SubtitleEntry.SubtitleType.Notification:
                subtitleText.fontStyle = FontStyle.Bold;
                subtitleText.color = Color.yellow;
                break;
        }
    }
    
    string ColorToHex(Color color)
    {
        return ((int)(color.r * 255)).ToString("X2") +
               ((int)(color.g * 255)).ToString("X2") +
               ((int)(color.b * 255)).ToString("X2");
    }
    
    public void HideAllSubtitles()
    {
        subtitleQueue.Clear();
        HideCurrentSubtitle();
    }
    
    public void SetSubtitlesEnabled(bool enabled)
    {
        enableSubtitles = enabled;
        SaveSubtitleSettings();
        
        if (!enabled)
        {
            HideAllSubtitles();
        }
    }
    
    public void SetSubtitleDuration(float duration)
    {
        subtitleDuration = duration;
        SaveSubtitleSettings();
    }
    
    public void SetSubtitleSize(float sizeMultiplier)
    {
        if (subtitleText != null)
        {
            subtitleText.fontSize = Mathf.RoundToInt(baseFontSize * sizeMultiplier);
        }
        SaveSubtitleSettings();
    }
    
    public void SetShowSpeakerNames(bool show)
    {
        showSpeakerNames = show;
        SaveSubtitleSettings();
    }
    
    public void SetShowBackground(bool show)
    {
        showBackground = show;
        if (subtitleBackground != null)
        {
            subtitleBackground.enabled = show;
        }
        SaveSubtitleSettings();
    }
    
    // Predefined subtitles for common game events
    public void ShowWelcomeSubtitle()
    {
        ShowSubtitle("Welcome to ArcTank - Legends!", "System", SubtitleEntry.SubtitleType.Notification);
    }
    
    public void ShowTutorialSubtitle(string instruction)
    {
        ShowSubtitle(instruction, "Tutorial", SubtitleEntry.SubtitleType.Narration);
    }
    
    public void ShowCombatSubtitle(string action, string speaker = "")
    {
        ShowSubtitle(action, speaker, SubtitleEntry.SubtitleType.Dialogue);
    }
    
    public void ShowNotificationSubtitle(string message)
    {
        ShowSubtitle(message, "Notification", SubtitleEntry.SubtitleType.Notification);
    }
    
    public void ShowSoundEffectSubtitle(string soundEffect)
    {
        ShowSubtitle(soundEffect, "", SubtitleEntry.SubtitleType.SoundEffect);
    }
    
    // Getter methods
    public bool AreSubtitlesEnabled()
    {
        return enableSubtitles;
    }
    
    public float GetSubtitleDuration()
    {
        return subtitleDuration;
    }
    
    public int GetMaxSubtitleLines()
    {
        return maxSubtitleLines;
    }
    
    public bool ShowSpeakerNames()
    {
        return showSpeakerNames;
    }
    
    public bool ShowBackground()
    {
        return showBackground;
    }
}