using UnityEngine;
using UnityEngine.UI;
using System;

public class TournamentMatchUI : MonoBehaviour
{
    [Header("UI Elements")]
    public Text player1NameText;
    public Text player2NameText;
    public Text player1ScoreText;
    public Text player2ScoreText;
    public Text matchRoundText;
    public Text matchStatusText;
    public Text matchTimeText;
    public Image statusIcon;
    public GameObject winnerIndicator1;
    public GameObject winnerIndicator2;
    public Button watchButton;
    public Button replayButton;
    
    private TournamentMatch matchData;
    
    void Start()
    {
        // Set up button listeners
        if (watchButton != null)
        {
            watchButton.onClick.AddListener(OnWatchButtonClicked);
        }
        
        if (replayButton != null)
        {
            replayButton.onClick.AddListener(OnReplayButtonClicked);
        }
    }
    
    public void Initialize(TournamentMatch match)
    {
        matchData = match;
        UpdateUI();
    }
    
    void UpdateUI()
    {
        if (matchData == null) return;
        
        // Update player names
        if (player1NameText != null)
        {
            player1NameText.text = matchData.player1Name;
        }
        
        if (player2NameText != null)
        {
            player2NameText.text = matchData.player2Name;
        }
        
        // Update scores
        if (player1ScoreText != null)
        {
            player1ScoreText.text = matchData.player1Score.ToString();
        }
        
        if (player2ScoreText != null)
        {
            player2ScoreText.text = matchData.player2Score.ToString();
        }
        
        // Update round
        if (matchRoundText != null)
        {
            matchRoundText.text = "Round " + matchData.round;
        }
        
        // Update status
        if (matchStatusText != null)
        {
            matchStatusText.text = matchData.status.ToString();
        }
        
        // Update match time
        if (matchTimeText != null)
        {
            if (matchData.status == TournamentMatch.MatchStatus.Scheduled)
            {
                TimeSpan timeUntil = matchData.scheduledTime - DateTime.Now;
                if (timeUntil.TotalSeconds > 0)
                {
                    matchTimeText.text = "Starts in: " + FormatTimeSpan(timeUntil);
                }
                else
                {
                    matchTimeText.text = "Starting soon";
                }
            }
            else if (matchData.status == TournamentMatch.MatchStatus.InProgress)
            {
                matchTimeText.text = "In Progress";
            }
            else if (matchData.status == TournamentMatch.MatchStatus.Completed)
            {
                matchTimeText.text = "Completed";
            }
            else
            {
                matchTimeText.text = "Cancelled";
            }
        }
        
        // Update status icon
        if (statusIcon != null)
        {
            switch (matchData.status)
            {
                case TournamentMatch.MatchStatus.Scheduled:
                    statusIcon.color = Color.blue;
                    break;
                case TournamentMatch.MatchStatus.InProgress:
                    statusIcon.color = Color.yellow;
                    break;
                case TournamentMatch.MatchStatus.Completed:
                    statusIcon.color = Color.green;
                    break;
                default:
                    statusIcon.color = Color.gray;
                    break;
            }
        }
        
        // Update winner indicators
        if (winnerIndicator1 != null)
        {
            winnerIndicator1.SetActive(matchData.winnerId == matchData.player1Id);
        }
        
        if (winnerIndicator2 != null)
        {
            winnerIndicator2.SetActive(matchData.winnerId == matchData.player2Id);
        }
        
        // Update button states
        UpdateButtonStates();
    }
    
    void UpdateButtonStates()
    {
        // Watch button
        if (watchButton != null)
        {
            bool canWatch = matchData.status == TournamentMatch.MatchStatus.InProgress;
            watchButton.gameObject.SetActive(canWatch);
            watchButton.interactable = canWatch;
        }
        
        // Replay button
        if (replayButton != null)
        {
            bool canReplay = matchData.status == TournamentMatch.MatchStatus.Completed;
            replayButton.gameObject.SetActive(canReplay);
            replayButton.interactable = canReplay;
        }
    }
    
    void OnWatchButtonClicked()
    {
        if (matchData == null) return;
        
        // In a real implementation, this would connect to watch the live match
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowInfo("Tournament", 
                "Connecting to live match: " + matchData.player1Name + " vs " + matchData.player2Name);
        }
    }
    
    void OnReplayButtonClicked()
    {
        if (matchData == null) return;
        
        // In a real implementation, this would play the match replay
        if (ReplayManager.Instance != null)
        {
            // Would need to find the appropriate replay for this match
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowInfo("Tournament", 
                    "Replay not available for this match");
            }
        }
    }
    
    string FormatTimeSpan(TimeSpan timeSpan)
    {
        if (timeSpan.TotalDays >= 1)
        {
            return Mathf.FloorToInt((float)timeSpan.TotalDays) + "d " + timeSpan.Hours + "h";
        }
        else if (timeSpan.TotalHours >= 1)
        {
            return timeSpan.Hours + "h " + timeSpan.Minutes + "m";
        }
        else
        {
            return timeSpan.Minutes + "m " + timeSpan.Seconds + "s";
        }
    }
    
    // Animation methods
    public void AnimateMatchUpdate()
    {
        // Add animation when match status updates
        // Could add visual effects here
    }
    
    public void HighlightMatch()
    {
        // Add visual highlight for important matches
        // Could add animation or effect here
    }
}