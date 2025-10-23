using UnityEngine;
using UnityEngine.UI;
using System;

public class ChallengeUI : MonoBehaviour
{
    [Header("UI Elements")]
    public Text challengeNameText;
    public Text challengeDescriptionText;
    public Text progressText;
    public Slider progressSlider;
    public Button claimButton;
    public GameObject completedIndicator;
    public GameObject claimedIndicator;
    public Text rewardText;
    public Image challengeIcon;
    public Text timeRemainingText;
    
    private Challenge challengeData;
    
    void Start()
    {
        if (claimButton != null)
        {
            claimButton.onClick.AddListener(OnClaimButtonClicked);
        }
    }
    
    public void Initialize(Challenge challenge)
    {
        challengeData = challenge;
        UpdateUI();
    }
    
    void UpdateUI()
    {
        if (challengeData == null) return;
        
        // Update challenge name
        if (challengeNameText != null)
        {
            challengeNameText.text = challengeData.name;
        }
        
        // Update challenge description
        if (challengeDescriptionText != null)
        {
            challengeDescriptionText.text = challengeData.description;
        }
        
        // Update progress
        if (progressText != null)
        {
            progressText.text = challengeData.progress + "/" + challengeData.targetProgress;
        }
        
        // Update progress slider
        if (progressSlider != null)
        {
            progressSlider.maxValue = challengeData.targetProgress;
            progressSlider.value = challengeData.progress;
            
            // Change color based on progress
            if (challengeData.isCompleted)
            {
                progressSlider.GetComponentInChildren<Image>().color = Color.green;
            }
            else
            {
                float progressRatio = (float)challengeData.progress / challengeData.targetProgress;
                progressSlider.GetComponentInChildren<Image>().color = Color.Lerp(Color.red, Color.green, progressRatio);
            }
        }
        
        // Update claim button
        if (claimButton != null)
        {
            claimButton.gameObject.SetActive(challengeData.isCompleted && !challengeData.isClaimed);
            claimButton.interactable = challengeData.isCompleted && !challengeData.isClaimed;
        }
        
        // Update completed indicator
        if (completedIndicator != null)
        {
            completedIndicator.SetActive(challengeData.isCompleted && !challengeData.isClaimed);
        }
        
        // Update claimed indicator
        if (claimedIndicator != null)
        {
            claimedIndicator.SetActive(challengeData.isClaimed);
        }
        
        // Update reward text
        if (rewardText != null)
        {
            string rewardString = "";
            if (challengeData.reward.goldReward > 0)
            {
                rewardString += challengeData.reward.goldReward + " Gold";
            }
            if (challengeData.reward.gemReward > 0)
            {
                if (rewardString.Length > 0) rewardString += ", ";
                rewardString += challengeData.reward.gemReward + " Gems";
            }
            if (!string.IsNullOrEmpty(challengeData.reward.itemId))
            {
                if (rewardString.Length > 0) rewardString += ", ";
                rewardString += challengeData.reward.itemQuantity + "x " + challengeData.reward.itemId;
            }
            if (challengeData.reward.xpReward > 0)
            {
                if (rewardString.Length > 0) rewardString += ", ";
                rewardString += challengeData.reward.xpReward + " XP";
            }
            
            rewardText.text = rewardString;
        }
        
        // Update time remaining
        if (timeRemainingText != null)
        {
            TimeSpan timeRemaining = challengeData.endDate - DateTime.Now;
            if (timeRemaining.TotalSeconds > 0)
            {
                timeRemainingText.text = $"Ends in: {timeRemaining.Days}d {timeRemaining.Hours}h {timeRemaining.Minutes}m";
            }
            else
            {
                timeRemainingText.text = "Ended";
            }
        }
    }
    
    void OnClaimButtonClicked()
    {
        if (ChallengeManager.Instance != null && challengeData != null)
        {
            ChallengeManager.Instance.ClaimChallengeReward(challengeData);
            AnimateClaim();
        }
    }
    
    void AnimateClaim()
    {
        // Add visual feedback when claimed
        if (claimedIndicator != null)
        {
            claimedIndicator.SetActive(true);
        }
        
        if (claimButton != null)
        {
            claimButton.gameObject.SetActive(false);
        }
        
        // Could add particle effects or other animations here
    }
    
    // Animation methods
    public void HighlightChallenge()
    {
        // Add visual highlight for featured challenges
        // Could add animation or effect here
    }
    
    public void AnimateProgress()
    {
        // Add animation when progress updates
        // Could add visual effects here
    }
}