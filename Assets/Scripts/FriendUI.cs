using UnityEngine;
using UnityEngine.UI;

public class FriendUI : MonoBehaviour
{
    [Header("UI Elements")]
    public Text friendNameText;
    public Text friendLevelText;
    public Text friendStatusText;
    public Text friendActivityText;
    public Image friendIcon;
    public Image statusIndicator;
    public Button inviteButton;
    public Button removeButton;
    public Button acceptButton;
    public Button declineButton;
    public GameObject onlineIndicator;
    public GameObject offlineIndicator;
    
    private Friend friendData;
    
    void Start()
    {
        // Set up button listeners
        if (inviteButton != null)
        {
            inviteButton.onClick.AddListener(OnInviteButtonClicked);
        }
        
        if (removeButton != null)
        {
            removeButton.onClick.AddListener(OnRemoveButtonClicked);
        }
        
        if (acceptButton != null)
        {
            acceptButton.onClick.AddListener(OnAcceptButtonClicked);
        }
        
        if (declineButton != null)
        {
            declineButton.onClick.AddListener(OnDeclineButtonClicked);
        }
    }
    
    public void Initialize(Friend friend)
    {
        friendData = friend;
        UpdateUI();
    }
    
    void UpdateUI()
    {
        if (friendData == null) return;
        
        // Update friend name
        if (friendNameText != null)
        {
            friendNameText.text = friendData.playerName;
        }
        
        // Update friend level
        if (friendLevelText != null)
        {
            friendLevelText.text = "Lvl " + friendData.playerLevel;
        }
        
        // Update friend status
        if (friendStatusText != null)
        {
            friendStatusText.text = friendData.status;
        }
        
        // Update friend activity
        if (friendActivityText != null)
        {
            friendActivityText.text = friendData.currentActivity;
        }
        
        // Update online/offline indicators
        if (onlineIndicator != null)
        {
            onlineIndicator.SetActive(friendData.isOnline);
        }
        
        if (offlineIndicator != null)
        {
            offlineIndicator.SetActive(!friendData.isOnline);
        }
        
        // Update status indicator color
        if (statusIndicator != null)
        {
            if (friendData.isOnline)
            {
                if (friendData.status == "InGame")
                {
                    statusIndicator.color = Color.red; // In game
                }
                else
                {
                    statusIndicator.color = Color.green; // Online
                }
            }
            else
            {
                statusIndicator.color = Color.gray; // Offline
            }
        }
        
        // Update button visibility based on friend status
        if (inviteButton != null)
        {
            // Show invite button only for online friends
            inviteButton.gameObject.SetActive(friendData.isOnline);
        }
        
        if (removeButton != null)
        {
            // Show remove button for confirmed friends
            removeButton.gameObject.SetActive(true);
        }
        
        if (acceptButton != null)
        {
            // Show accept button for friend requests
            acceptButton.gameObject.SetActive(false); // This is a friend, not a request
        }
        
        if (declineButton != null)
        {
            // Show decline button for friend requests
            declineButton.gameObject.SetActive(false); // This is a friend, not a request
        }
    }
    
    void OnInviteButtonClicked()
    {
        if (friendData == null) return;
        
        // In a real implementation, this would send an invite to the friend
        Debug.Log("Inviting friend: " + friendData.playerName);
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Invite Sent", 
                "Invite sent to " + friendData.playerName);
        }
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"friend_name", friendData.playerName}
            };
            AnalyticsManager.Instance.SendEvent("friend_invited", parameters);
        }
    }
    
    void OnRemoveButtonClicked()
    {
        if (friendData == null) return;
        
        if (FriendSystem.Instance != null)
        {
            FriendSystem.Instance.RemoveFriend(friendData);
        }
    }
    
    void OnAcceptButtonClicked()
    {
        if (friendData == null) return;
        
        if (FriendSystem.Instance != null)
        {
            FriendSystem.Instance.AcceptFriendRequest(friendData);
        }
    }
    
    void OnDeclineButtonClicked()
    {
        if (friendData == null) return;
        
        if (FriendSystem.Instance != null)
        {
            FriendSystem.Instance.DeclineFriendRequest(friendData);
        }
    }
    
    // Animation methods
    public void HighlightFriend()
    {
        // Add visual highlight for featured friends
        // Could add animation or effect here
    }
    
    public void AnimateStatusChange()
    {
        // Add animation when friend status changes
        // Could add visual effects here
    }
}