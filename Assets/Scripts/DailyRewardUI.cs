using UnityEngine;
using UnityEngine.UI;

public class DailyRewardUI : MonoBehaviour
{
    [Header("UI Elements")]
    public Text dayText;
    public Text rewardText;
    public Image rewardIcon;
    public Image background;
    public GameObject claimButton;
    public GameObject claimedIndicator;
    public GameObject currentDayIndicator;
    
    private DailyReward rewardData;
    private int dayNumber;
    private bool isCurrentDay;
    private bool isClaimed;
    private bool isUpcoming;
    
    void Start()
    {
        if (claimButton != null)
        {
            Button button = claimButton.GetComponent<Button>();
            if (button != null)
            {
                button.onClick.AddListener(OnClaimButtonClicked);
            }
        }
    }
    
    public void Initialize(DailyReward reward, int day, bool currentDay, bool claimed, bool upcoming)
    {
        rewardData = reward;
        dayNumber = day;
        isCurrentDay = currentDay;
        isClaimed = claimed;
        isUpcoming = upcoming;
        
        UpdateUI();
    }
    
    void UpdateUI()
    {
        // Update day text
        if (dayText != null)
        {
            dayText.text = "Day " + dayNumber;
        }
        
        // Update reward text
        if (rewardText != null)
        {
            string rewardString = rewardData.goldReward + " Gold";
            if (rewardData.gemReward > 0)
            {
                rewardString += "\n" + rewardData.gemReward + " Gems";
            }
            if (!string.IsNullOrEmpty(rewardData.itemId))
            {
                rewardString += "\n" + rewardData.itemQuantity + "x " + rewardData.itemId;
            }
            rewardText.text = rewardString;
        }
        
        // Update reward icon
        if (rewardIcon != null && rewardData.icon != null)
        {
            rewardIcon.sprite = rewardData.icon;
        }
        
        // Update background color based on state
        if (background != null)
        {
            if (isClaimed)
            {
                background.color = new Color(0.3f, 0.3f, 0.3f, 0.7f); // Dark gray for claimed
            }
            else if (isCurrentDay)
            {
                background.color = new Color(0.2f, 0.8f, 0.2f, 0.9f); // Green for current day
            }
            else if (isUpcoming)
            {
                background.color = new Color(0.5f, 0.5f, 0.5f, 0.5f); // Light gray for upcoming
            }
            else
            {
                background.color = new Color(0.4f, 0.4f, 0.4f, 0.7f); // Medium gray for available
            }
        }
        
        // Update claim button visibility
        if (claimButton != null)
        {
            claimButton.SetActive(isCurrentDay && !isClaimed);
        }
        
        // Update claimed indicator
        if (claimedIndicator != null)
        {
            claimedIndicator.SetActive(isClaimed);
        }
        
        // Update current day indicator
        if (currentDayIndicator != null)
        {
            currentDayIndicator.SetActive(isCurrentDay && !isClaimed);
        }
    }
    
    void OnClaimButtonClicked()
    {
        if (DailyRewardsManager.Instance != null)
        {
            DailyRewardsManager.Instance.ClaimDailyReward();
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
    
    public void HighlightCurrentDay()
    {
        // Add visual highlight for current day
        if (background != null)
        {
            // Could add animation or effect here
        }
    }
}