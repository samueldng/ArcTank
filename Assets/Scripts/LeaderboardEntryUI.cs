using UnityEngine;
using UnityEngine.UI;

public class LeaderboardEntryUI : MonoBehaviour
{
    [Header("UI Elements")]
    public Text rankText;
    public Text playerNameText;
    public Text scoreText;
    public Text winRateText;
    public Text matchesText;
    public Image rankIcon;
    public Image background;
    public GameObject crownIcon;
    public GameObject medalIcon;
    public GameObject starIcon;
    
    private LeaderboardEntry entryData;
    private bool isTopThree = false;
    
    public void Initialize(LeaderboardEntry entry, bool topThree)
    {
        entryData = entry;
        isTopThree = topThree;
        UpdateUI();
    }
    
    void UpdateUI()
    {
        if (entryData == null) return;
        
        // Update rank
        if (rankText != null)
        {
            rankText.text = entryData.rank.ToString();
        }
        
        // Update player name
        if (playerNameText != null)
        {
            playerNameText.text = entryData.playerName;
        }
        
        // Update score
        if (scoreText != null)
        {
            scoreText.text = entryData.score.ToString("N0"); // Format with thousands separators
        }
        
        // Update win rate
        if (winRateText != null)
        {
            winRateText.text = entryData.winRate.ToString("F1") + "%";
        }
        
        // Update matches
        if (matchesText != null)
        {
            matchesText.text = entryData.matchesPlayed.ToString() + " matches";
        }
        
        // Update rank icon
        if (rankIcon != null)
        {
            UpdateRankIcon();
        }
        
        // Update background
        if (background != null)
        {
            UpdateBackground();
        }
        
        // Update special icons
        if (crownIcon != null)
        {
            crownIcon.SetActive(entryData.rank == 1);
        }
        
        if (medalIcon != null)
        {
            medalIcon.SetActive(entryData.rank == 2 || entryData.rank == 3);
        }
        
        if (starIcon != null)
        {
            starIcon.SetActive(isTopThree);
        }
    }
    
    void UpdateRankIcon()
    {
        if (rankIcon == null) return;
        
        // Set different icons for different ranks
        switch (entryData.rank)
        {
            case 1:
                rankIcon.color = new Color(1f, 0.8f, 0.2f); // Gold
                break;
            case 2:
                rankIcon.color = new Color(0.8f, 0.8f, 0.8f); // Silver
                break;
            case 3:
                rankIcon.color = new Color(0.8f, 0.5f, 0.2f); // Bronze
                break;
            default:
                rankIcon.color = Color.white;
                break;
        }
    }
    
    void UpdateBackground()
    {
        if (background == null) return;
        
        // Highlight top players
        if (entryData.rank == 1)
        {
            background.color = new Color(1f, 0.9f, 0.5f, 0.3f); // Gold highlight
        }
        else if (entryData.rank <= 3)
        {
            background.color = new Color(0.8f, 0.8f, 0.8f, 0.2f); // Silver highlight
        }
        else if (entryData.rank <= 10)
        {
            background.color = new Color(0.5f, 0.5f, 1f, 0.2f); // Blue highlight
        }
        else
        {
            background.color = new Color(0.3f, 0.3f, 0.3f, 0.3f); // Default
        }
    }
    
    // Animation methods
    public void AnimateEntry()
    {
        // Add animation when entry is displayed
        // Could add fade-in or slide-in effects
    }
    
    public void HighlightEntry()
    {
        // Add visual highlight for player's own entry
        if (background != null)
        {
            background.color = new Color(0.2f, 0.8f, 0.2f, 0.5f); // Green highlight
        }
    }
    
    public void AnimateRankChange()
    {
        // Add animation when rank changes
        // Could add visual effects here
    }
}