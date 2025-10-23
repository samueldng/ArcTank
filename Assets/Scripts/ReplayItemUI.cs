using UnityEngine;
using UnityEngine.UI;

public class ReplayItemUI : MonoBehaviour
{
    [Header("UI Elements")]
    public Text replayNameText;
    public Text replayDateText;
    public Text replayDurationText;
    public Text replayResultText;
    public Text replayMapText;
    public Button playButton;
    public Button deleteButton;
    public Button shareButton;
    public Image resultIcon;
    public GameObject winIndicator;
    public GameObject lossIndicator;
    
    private ReplayData replayData;
    
    void Start()
    {
        // Set up button listeners
        if (playButton != null)
        {
            playButton.onClick.AddListener(OnPlayButtonClicked);
        }
        
        if (deleteButton != null)
        {
            deleteButton.onClick.AddListener(OnDeleteButtonClicked);
        }
        
        if (shareButton != null)
        {
            shareButton.onClick.AddListener(OnShareButtonClicked);
        }
    }
    
    public void Initialize(ReplayData replay)
    {
        replayData = replay;
        UpdateUI();
    }
    
    void UpdateUI()
    {
        if (replayData == null) return;
        
        // Update replay name
        if (replayNameText != null)
        {
            replayNameText.text = replayData.replayId;
        }
        
        // Update replay date
        if (replayDateText != null)
        {
            replayDateText.text = replayData.recordDate.ToString("yyyy-MM-dd HH:mm");
        }
        
        // Update replay duration
        if (replayDurationText != null)
        {
            replayDurationText.text = FormatTime(replayData.duration);
        }
        
        // Update replay result
        if (replayResultText != null)
        {
            replayResultText.text = replayData.playerWon ? "Victory" : "Defeat";
            replayResultText.color = replayData.playerWon ? Color.green : Color.red;
        }
        
        // Update replay map
        if (replayMapText != null)
        {
            replayMapText.text = replayData.mapName;
        }
        
        // Update result indicators
        if (winIndicator != null)
        {
            winIndicator.SetActive(replayData.playerWon);
        }
        
        if (lossIndicator != null)
        {
            lossIndicator.SetActive(!replayData.playerWon);
        }
        
        // Update result icon
        if (resultIcon != null)
        {
            resultIcon.color = replayData.playerWon ? Color.green : Color.red;
        }
    }
    
    void OnPlayButtonClicked()
    {
        if (replayData == null) return;
        
        if (ReplayManager.Instance != null)
        {
            ReplayManager.Instance.PlayReplay(replayData);
        }
    }
    
    void OnDeleteButtonClicked()
    {
        if (replayData == null) return;
        
        // Confirm deletion
        if (NotificationManager.Instance != null)
        {
            // In a real implementation, you might want to show a confirmation dialog
            ReplayManager.Instance.DeleteReplay(replayData);
        }
    }
    
    void OnShareButtonClicked()
    {
        if (replayData == null) return;
        
        if (ReplayManager.Instance != null)
        {
            ReplayManager.Instance.ShareReplay(replayData);
        }
    }
    
    string FormatTime(float seconds)
    {
        int minutes = Mathf.FloorToInt(seconds / 60);
        int secs = Mathf.FloorToInt(seconds % 60);
        return minutes.ToString("00") + ":" + secs.ToString("00");
    }
    
    // Animation methods
    public void AnimateSelection()
    {
        // Add animation when replay is selected
        // Could add visual effects here
    }
    
    public void HighlightReplay()
    {
        // Add visual highlight for featured replays
        // Could add animation or effect here
    }
}