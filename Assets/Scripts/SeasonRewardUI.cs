using UnityEngine;
using UnityEngine.UI;

public class SeasonRewardUI : MonoBehaviour
{
    [Header("UI Elements")]
    public Image rewardIcon;
    public Text rewardText;
    public Image background;
    public GameObject premiumOverlay;
    public GameObject lockedOverlay;
    
    private SeasonReward rewardData;
    private bool isPremiumReward;
    private bool hasPremiumPass;
    
    public void Initialize(SeasonReward reward, bool premium, bool playerHasPremium)
    {
        rewardData = reward;
        isPremiumReward = premium;
        hasPremiumPass = playerHasPremium;
        
        UpdateUI();
    }
    
    void UpdateUI()
    {
        // Update reward icon
        if (rewardIcon != null && rewardData.icon != null)
        {
            rewardIcon.sprite = rewardData.icon;
        }
        
        // Update reward text
        if (rewardText != null)
        {
            switch (rewardData.type)
            {
                case SeasonReward.RewardType.Currency:
                    if (rewardData.gemAmount > 0)
                    {
                        rewardText.text = rewardData.gemAmount.ToString();
                    }
                    else if (rewardData.goldAmount > 0)
                    {
                        rewardText.text = rewardData.goldAmount.ToString();
                    }
                    break;
                    
                case SeasonReward.RewardType.Item:
                case SeasonReward.RewardType.Cosmetic:
                    rewardText.text = rewardData.quantity.ToString();
                    break;
            }
        }
        
        // Update background color based on reward type
        if (background != null)
        {
            switch (rewardData.type)
            {
                case SeasonReward.RewardType.Currency:
                    background.color = new Color(1f, 0.8f, 0.2f, 0.9f); // Gold for currency
                    break;
                case SeasonReward.RewardType.Item:
                    background.color = new Color(0.2f, 0.6f, 1f, 0.9f); // Blue for items
                    break;
                case SeasonReward.RewardType.Cosmetic:
                    background.color = new Color(0.8f, 0.2f, 0.8f, 0.9f); // Purple for cosmetics
                    break;
            }
        }
        
        // Update premium overlay
        if (premiumOverlay != null)
        {
            premiumOverlay.SetActive(isPremiumReward);
        }
        
        // Update locked overlay
        if (lockedOverlay != null)
        {
            lockedOverlay.SetActive(isPremiumReward && !hasPremiumPass);
        }
    }
    
    // Animation methods
    public void AnimateReceive()
    {
        // Add visual feedback when reward is received
        // Could add particle effects, scaling animation, etc.
    }
    
    public void HighlightReward()
    {
        // Add visual highlight for featured rewards
        if (background != null)
        {
            // Could add animation or effect here
        }
    }
}