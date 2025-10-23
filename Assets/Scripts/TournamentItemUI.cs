using UnityEngine;
using UnityEngine.UI;
using System;

public class TournamentItemUI : MonoBehaviour
{
    [Header("UI Elements")]
    public Text tournamentNameText;
    public Text tournamentDescriptionText;
    public Text tournamentDateText;
    public Text tournamentParticipantsText;
    public Text tournamentPrizeText;
    public Text tournamentStatusText;
    public Text entryFeeText;
    public Button joinButton;
    public Button viewButton;
    public Image statusIcon;
    public Image featuredIcon;
    public GameObject prizeIcon;
    
    private Tournament tournamentData;
    
    void Start()
    {
        // Set up button listeners
        if (joinButton != null)
        {
            joinButton.onClick.AddListener(OnJoinButtonClicked);
        }
        
        if (viewButton != null)
        {
            viewButton.onClick.AddListener(OnViewButtonClicked);
        }
    }
    
    public void Initialize(Tournament tournament)
    {
        tournamentData = tournament;
        UpdateUI();
    }
    
    void UpdateUI()
    {
        if (tournamentData == null) return;
        
        // Update tournament name
        if (tournamentNameText != null)
        {
            tournamentNameText.text = tournamentData.name;
        }
        
        // Update tournament description
        if (tournamentDescriptionText != null)
        {
            tournamentDescriptionText.text = tournamentData.description;
        }
        
        // Update tournament dates
        if (tournamentDateText != null)
        {
            string dateRange = tournamentData.startDate.ToString("MMM dd") + " - " + 
                             tournamentData.endDate.ToString("MMM dd");
            tournamentDateText.text = dateRange;
        }
        
        // Update participant count
        if (tournamentParticipantsText != null)
        {
            tournamentParticipantsText.text = tournamentData.currentParticipants + "/" + 
                                            tournamentData.maxParticipants;
        }
        
        // Update prize information
        if (tournamentPrizeText != null && tournamentData.prizes.Count > 0)
        {
            TournamentPrize firstPrize = tournamentData.prizes[0];
            string prizeText = "";
            if (firstPrize.prizeAmount > 0)
            {
                prizeText = firstPrize.prizeAmount + " " + firstPrize.prizeCurrency;
            }
            if (!string.IsNullOrEmpty(firstPrize.prizeItem))
            {
                if (prizeText.Length > 0) prizeText += " + ";
                prizeText += firstPrize.prizeItemQuantity + "x Item";
            }
            tournamentPrizeText.text = prizeText;
        }
        
        // Update status
        if (tournamentStatusText != null)
        {
            tournamentStatusText.text = tournamentData.status.ToString();
        }
        
        // Update entry fee
        if (entryFeeText != null)
        {
            if (tournamentData.entryFee > 0)
            {
                entryFeeText.text = tournamentData.entryFee + " " + tournamentData.entryFeeCurrency;
            }
            else
            {
                entryFeeText.text = "Free";
                entryFeeText.color = Color.green;
            }
        }
        
        // Update status icon
        if (statusIcon != null)
        {
            switch (tournamentData.status)
            {
                case TournamentStatus.Open:
                    statusIcon.color = Color.green;
                    break;
                case TournamentStatus.InProgress:
                    statusIcon.color = Color.yellow;
                    break;
                case TournamentStatus.Completed:
                    statusIcon.color = Color.gray;
                    break;
                default:
                    statusIcon.color = Color.white;
                    break;
            }
        }
        
        // Update featured icon
        if (featuredIcon != null)
        {
            featuredIcon.gameObject.SetActive(tournamentData.isFeatured);
        }
        
        // Update prize icon
        if (prizeIcon != null)
        {
            prizeIcon.SetActive(tournamentData.prizes.Count > 0);
        }
        
        // Update button states
        UpdateButtonStates();
    }
    
    void UpdateButtonStates()
    {
        // Join button
        if (joinButton != null)
        {
            bool canJoin = tournamentData.status == TournamentStatus.Open && 
                          tournamentData.currentParticipants < tournamentData.maxParticipants;
            joinButton.gameObject.SetActive(canJoin);
            joinButton.interactable = canJoin;
        }
        
        // View button
        if (viewButton != null)
        {
            bool canView = tournamentData.status != TournamentStatus.Upcoming;
            viewButton.gameObject.SetActive(canView);
            viewButton.interactable = canView;
        }
    }
    
    void OnJoinButtonClicked()
    {
        if (tournamentData == null) return;
        
        if (TournamentManager.Instance != null)
        {
            TournamentManager.Instance.JoinTournament(tournamentData);
            UpdateUI(); // Refresh UI after joining
        }
    }
    
    void OnViewButtonClicked()
    {
        if (tournamentData == null) return;
        
        if (TournamentManager.Instance != null)
        {
            TournamentManager.Instance.ShowTournamentDetails(tournamentData);
        }
    }
    
    // Animation methods
    public void AnimateSelection()
    {
        // Add animation when tournament is selected
        // Could add visual effects here
    }
    
    public void HighlightTournament()
    {
        // Add visual highlight for featured tournaments
        // Could add animation or effect here
    }
}