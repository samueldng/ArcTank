using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class FeedbackManager : MonoBehaviour
{
    [Header("Feedback Settings")]
    public bool enableFeedback = true;
    public float promptInterval = 300f; // 5 minutes
    public int matchesBeforePrompt = 3;
    public bool autoPrompt = true;
    
    [Header("UI References")]
    public GameObject feedbackPanel;
    public InputField feedbackInput;
    public Dropdown feedbackTypeDropdown;
    public Button submitButton;
    public Button cancelButton;
    public Slider ratingSlider;
    public Text ratingText;
    public Toggle anonymousToggle;
    
    private int matchesPlayed = 0;
    private float lastPromptTime;
    private string lastFeedbackType = "";
    
    public static FeedbackManager Instance;
    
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
        lastPromptTime = Time.time;
        SetupUI();
        LoadFeedbackData();
    }
    
    void SetupUI()
    {
        // Setup feedback type dropdown
        if (feedbackTypeDropdown != null)
        {
            List<string> feedbackTypes = new List<string>
            {
                "Gameplay",
                "Graphics",
                "Audio",
                "UI/UX",
                "Performance",
                "Content",
                "Bugs",
                "Suggestions",
                "Other"
            };
            
            feedbackTypeDropdown.ClearOptions();
            feedbackTypeDropdown.AddOptions(feedbackTypes);
            feedbackTypeDropdown.onValueChanged.AddListener(OnFeedbackTypeChanged);
        }
        
        // Setup rating slider
        if (ratingSlider != null)
        {
            ratingSlider.onValueChanged.AddListener(OnRatingChanged);
        }
        
        // Setup buttons
        if (submitButton != null)
        {
            submitButton.onClick.AddListener(SubmitFeedback);
        }
        
        if (cancelButton != null)
        {
            cancelButton.onClick.AddListener(CancelFeedback);
        }
        
        // Initialize rating text
        if (ratingText != null)
        {
            ratingText.text = "Rating: " + (ratingSlider != null ? ratingSlider.value : 5) + "/10";
        }
    }
    
    void LoadFeedbackData()
    {
        matchesPlayed = PlayerPrefs.GetInt("Feedback_MatchesPlayed", 0);
        lastFeedbackType = PlayerPrefs.GetString("Feedback_LastType", "");
    }
    
    void SaveFeedbackData()
    {
        PlayerPrefs.SetInt("Feedback_MatchesPlayed", matchesPlayed);
        PlayerPrefs.SetString("Feedback_LastType", lastFeedbackType);
        PlayerPrefs.Save();
    }
    
    public void OnMatchCompleted()
    {
        if (!enableFeedback) return;
        
        matchesPlayed++;
        SaveFeedbackData();
        
        // Auto-prompt for feedback
        if (autoPrompt && matchesPlayed >= matchesBeforePrompt)
        {
            float timeSinceLastPrompt = Time.time - lastPromptTime;
            if (timeSinceLastPrompt >= promptInterval)
            {
                PromptForFeedback();
            }
        }
    }
    
    public void PromptForFeedback()
    {
        if (!enableFeedback) return;
        
        ShowFeedbackPanel();
        lastPromptTime = Time.time;
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowInfo("Feedback", 
                "We'd love to hear your thoughts on the game!");
        }
    }
    
    void OnFeedbackTypeChanged(int index)
    {
        if (feedbackTypeDropdown == null) return;
        
        lastFeedbackType = feedbackTypeDropdown.options[index].text;
    }
    
    void OnRatingChanged(float value)
    {
        if (ratingText != null)
        {
            ratingText.text = "Rating: " + Mathf.RoundToInt(value) + "/10";
        }
    }
    
    public void SubmitFeedback()
    {
        if (!enableFeedback || feedbackInput == null) return;
        
        string feedbackText = feedbackInput.text.Trim();
        if (string.IsNullOrEmpty(feedbackText))
        {
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowWarning("Feedback", 
                    "Please enter your feedback before submitting.");
            }
            return;
        }
        
        // Get feedback data
        string feedbackType = feedbackTypeDropdown != null && feedbackTypeDropdown.options.Count > 0 ?
            feedbackTypeDropdown.options[feedbackTypeDropdown.value].text : "General";
        int rating = ratingSlider != null ? Mathf.RoundToInt(ratingSlider.value) : 5;
        bool isAnonymous = anonymousToggle != null ? anonymousToggle.isOn : false;
        
        // Send feedback (in a real implementation, this would go to a server)
        SendFeedback(feedbackType, feedbackText, rating, isAnonymous);
        
        // Reset for next feedback
        if (feedbackInput != null)
        {
            feedbackInput.text = "";
        }
        
        if (ratingSlider != null)
        {
            ratingSlider.value = 5;
        }
        
        HideFeedbackPanel();
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Feedback", 
                "Thank you for your feedback! We appreciate your input.");
        }
        
        // Reset match counter
        matchesPlayed = 0;
        SaveFeedbackData();
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"feedback_type", feedbackType},
                {"feedback_length", feedbackText.Length},
                {"rating", rating},
                {"anonymous", isAnonymous}
            };
            AnalyticsManager.Instance.SendEvent("feedback_submitted", parameters);
        }
    }
    
    void SendFeedback(string type, string text, int rating, bool anonymous)
    {
        // In a real implementation, this would send feedback to a server
        // For now, we'll just log it
        string playerName = anonymous ? "Anonymous" : 
                           PlayerPrefs.GetString(GameConstants.PP_PLAYER_NAME, "Player");
        
        Debug.Log("Feedback submitted:");
        Debug.Log("  Player: " + playerName);
        Debug.Log("  Type: " + type);
        Debug.Log("  Rating: " + rating + "/10");
        Debug.Log("  Message: " + text);
        
        // Save last feedback type
        lastFeedbackType = type;
        SaveFeedbackData();
    }
    
    public void CancelFeedback()
    {
        HideFeedbackPanel();
    }
    
    public void ShowFeedbackPanel()
    {
        if (feedbackPanel != null)
        {
            feedbackPanel.SetActive(true);
            
            // Set default feedback type if we have one
            if (!string.IsNullOrEmpty(lastFeedbackType) && feedbackTypeDropdown != null)
            {
                for (int i = 0; i < feedbackTypeDropdown.options.Count; i++)
                {
                    if (feedbackTypeDropdown.options[i].text == lastFeedbackType)
                    {
                        feedbackTypeDropdown.value = i;
                        break;
                    }
                }
            }
        }
    }
    
    public void HideFeedbackPanel()
    {
        if (feedbackPanel != null)
        {
            feedbackPanel.SetActive(false);
        }
    }
    
    // Quick feedback methods
    public void SendQuickFeedback(string type, string message)
    {
        if (!enableFeedback) return;
        
        SendFeedback(type, message, 5, false);
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Feedback", 
                "Quick feedback sent. Thank you!");
        }
    }
    
    public void ReportBug(string bugDescription)
    {
        if (!enableFeedback) return;
        
        SendFeedback("Bugs", bugDescription, 1, false);
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Bug Report", 
                "Bug report submitted. We'll look into it!");
        }
    }
    
    public void SuggestFeature(string suggestion)
    {
        if (!enableFeedback) return;
        
        SendFeedback("Suggestions", suggestion, 8, false);
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Suggestion", 
                "Feature suggestion submitted. Thank you for your idea!");
        }
    }
    
    // Getter methods
    public int GetMatchesPlayed()
    {
        return matchesPlayed;
    }
    
    public bool IsFeedbackEnabled()
    {
        return enableFeedback;
    }
    
    public void SetFeedbackEnabled(bool enabled)
    {
        enableFeedback = enabled;
    }
}