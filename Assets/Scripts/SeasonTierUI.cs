using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class SeasonTierUI : MonoBehaviour
{
    [Header("UI Elements")]
    public Text tierNumberText;
    public Text tierXPText;
    public Transform freeRewardsContainer;
    public Transform premiumRewardsContainer;
    public GameObject freeRewardItemPrefab;
    public GameObject premiumRewardItemPrefab;
    public Button claimButton;
    public GameObject claimedIndicator;
    public GameObject lockedIndicator;
    public Image tierBackground;
    
    private SeasonPassTier tierData;
    private bool isUnlocked;
    private bool isClaimed;
    private bool canClaim;
    private bool hasPremiumPass;
    
    void Start()
    {
        if (claimButton != null)
        {
            claimButton.onClick.AddListener(OnClaimButtonClicked);
        }
    }
    
    public void Initialize(SeasonPassTier tier, bool unlocked, bool claimed, bool canClaimRewards, bool premiumPass)
    {
        tierData = tier;
        isUnlocked = unlocked;
        isClaimed = claimed;
        canClaim = canClaimRewards;
        hasPremiumPass = premiumPass;
        
        UpdateUI();
    }
    
    void UpdateUI()
    {
        // Update tier number
        if (tierNumberText != null)
        {
            tierNumberText.text = tierData.tierNumber.ToString();
        }
        
        // Update XP requirement
        if (tierXPText != null)
        {
            tierXPText.text = tierData.requiredXP.ToString() + " XP";
        }
        
        // Update rewards display
        CreateRewardItems();
        
        // Update claim button
        if (claimButton != null)
        {
            claimButton.gameObject.SetActive(canClaim);
            claimButton.interactable = canClaim;
        }
        
        // Update claimed indicator
        if (claimedIndicator != null)
        {
            claimedIndicator.SetActive(isClaimed);
        }
        
        // Update locked indicator
        if (lockedIndicator != null)
        {
            lockedIndicator.SetActive(!isUnlocked);
        }
        
        // Update background based on state
        if (tierBackground != null)
        {
            if (isClaimed)
            {
                tierBackground.color = new Color(0.3f, 0.3f, 0.3f, 0.7f); // Dark gray for claimed
            }
            else if (canClaim)
            {
                tierBackground.color = new Color(0.2f, 0.8f, 0.2f, 0.9f); // Green for claimable
            }
            else if (isUnlocked)
            {
                tierBackground.color = new Color(0.4f, 0.4f, 0.4f, 0.7f); // Medium gray for unlocked
            }
            else
            {
                tierBackground.color = new Color(0.2f, 0.2f, 0.2f, 0.7f); // Dark gray for locked
            }
        }
    }
    
    void CreateRewardItems()
    {
        // Clear existing reward items
        if (freeRewardsContainer != null)
        {
            foreach (Transform child in freeRewardsContainer)
            {
                Destroy(child.gameObject);
            }
        }
        
        if (premiumRewardsContainer != null)
        {
            foreach (Transform child in premiumRewardsContainer)
            {
                Destroy(child.gameObject);
            }
        }
        
        // Create free reward items
        if (tierData.freeRewards != null && freeRewardsContainer != null && freeRewardItemPrefab != null)
        {
            foreach (SeasonReward reward in tierData.freeRewards)
            {
                CreateRewardItem(reward, freeRewardsContainer, freeRewardItemPrefab, false);
            }
        }
        
        // Create premium reward items
        if (tierData.premiumRewards != null && premiumRewardsContainer != null && premiumRewardItemPrefab != null)
        {
            foreach (SeasonReward reward in tierData.premiumRewards)
            {
                CreateRewardItem(reward, premiumRewardsContainer, premiumRewardItemPrefab, true);
            }
        }
    }
    
    void CreateRewardItem(SeasonReward reward, Transform container, GameObject prefab, bool isPremium)
    {
        GameObject rewardObject = Instantiate(prefab, container);
        SeasonRewardUI rewardUI = rewardObject.GetComponent<SeasonRewardUI>();
        
        if (rewardUI != null)
        {
            rewardUI.Initialize(reward, isPremium, hasPremiumPass);
        }
    }
    
    void OnClaimButtonClicked()
    {
        if (SeasonPassManager.Instance != null)
        {
            SeasonPassManager.Instance.ClaimTierRewards(tierData.tierNumber);
        }
    }
    
    // Animation methods
    public void AnimateClaim()
    {
        // Add visual feedback when claimed
        if (claimedIndicator != null)
        {
            claimedIndicator.SetActive(true);
            // Add animation if needed
        }
    }
    
    public void HighlightTier()
    {
        // Add visual highlight for current tier
        if (tierBackground != null)
        {
            // Could add animation or effect here
        }
    }
}