using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Friend
{
    public string playerId;
    public string playerName;
    public string status; // Online, Offline, InGame, etc.
    public int playerLevel;
    public System.DateTime lastSeen;
    public bool isOnline;
    public string currentActivity;
}

public class FriendSystem : MonoBehaviour
{
    [Header("Friend System Settings")]
    public bool enableFriendSystem = true;
    public int maxFriends = 100;
    public float updateInterval = 30f; // Seconds between status updates
    
    [Header("UI References")]
    public GameObject friendsPanel;
    public Transform friendsListContainer;
    public GameObject friendItemPrefab;
    public UnityEngine.UI.InputField addFriendInput;
    
    private List<Friend> friendsList = new List<Friend>();
    private List<Friend> pendingRequests = new List<Friend>();
    private List<Friend> friendRequests = new List<Friend>();
    
    private float lastUpdateTime;
    
    public static FriendSystem Instance;
    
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
        LoadFriends();
        lastUpdateTime = Time.time;
    }
    
    void Update()
    {
        if (!enableFriendSystem) return;
        
        if (Time.time - lastUpdateTime > updateInterval)
        {
            UpdateFriendStatuses();
            lastUpdateTime = Time.time;
        }
    }
    
    void LoadFriends()
    {
        // In a real implementation, this would load from a server or cloud storage
        // For now, we'll create some sample friends
        CreateSampleFriends();
    }
    
    void CreateSampleFriends()
    {
        System.DateTime now = System.DateTime.Now;
        
        Friend friend1 = new Friend
        {
            playerId = "player_001",
            playerName = "PlayerOne",
            status = "Online",
            playerLevel = 15,
            lastSeen = now,
            isOnline = true,
            currentActivity = "In Main Menu"
        };
        friendsList.Add(friend1);
        
        Friend friend2 = new Friend
        {
            playerId = "player_002",
            playerName = "PlayerTwo",
            status = "InGame",
            playerLevel = 12,
            lastSeen = now.AddMinutes(-5),
            isOnline = true,
            currentActivity = "Playing Match"
        };
        friendsList.Add(friend2);
        
        Friend friend3 = new Friend
        {
            playerId = "player_003",
            playerName = "PlayerThree",
            status = "Offline",
            playerLevel = 8,
            lastSeen = now.AddHours(-2),
            isOnline = false,
            currentActivity = "Offline"
        };
        friendsList.Add(friend3);
    }
    
    public void AddFriend(string playerName)
    {
        if (!enableFriendSystem) return;
        
        // Check if already friends
        if (friendsList.Exists(f => f.playerName == playerName))
        {
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowWarning("Friend System", 
                    playerName + " is already your friend!");
            }
            return;
        }
        
        // Check if already sent request
        if (pendingRequests.Exists(f => f.playerName == playerName))
        {
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowWarning("Friend System", 
                    "Friend request already sent to " + playerName);
            }
            return;
        }
        
        // In a real implementation, this would send a request to the server
        // For now, we'll simulate adding a friend
        
        Friend newFriend = new Friend
        {
            playerId = "player_" + UnityEngine.Random.Range(1000, 9999),
            playerName = playerName,
            status = "Pending",
            playerLevel = 1,
            lastSeen = System.DateTime.Now,
            isOnline = false,
            currentActivity = "Friend Request Sent"
        };
        
        pendingRequests.Add(newFriend);
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Friend Request", 
                "Friend request sent to " + playerName);
        }
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"friend_name", playerName}
            };
            AnalyticsManager.Instance.SendEvent("friend_request_sent", parameters);
        }
    }
    
    public void AcceptFriendRequest(Friend friend)
    {
        if (!enableFriendSystem) return;
        
        // Remove from requests
        friendRequests.Remove(friend);
        
        // Add to friends list
        friend.status = "Online";
        friend.currentActivity = "Added as Friend";
        friendsList.Add(friend);
        
        // Update UI
        CreateFriendsListUI();
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Friend Added", 
                friend.playerName + " is now your friend!");
        }
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"friend_name", friend.playerName}
            };
            AnalyticsManager.Instance.SendEvent("friend_request_accepted", parameters);
        }
    }
    
    public void DeclineFriendRequest(Friend friend)
    {
        if (!enableFriendSystem) return;
        
        // Remove from requests
        friendRequests.Remove(friend);
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowInfo("Friend Request", 
                "Friend request from " + friend.playerName + " declined");
        }
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"friend_name", friend.playerName}
            };
            AnalyticsManager.Instance.SendEvent("friend_request_declined", parameters);
        }
    }
    
    public void RemoveFriend(Friend friend)
    {
        if (!enableFriendSystem) return;
        
        // Remove from friends list
        friendsList.Remove(friend);
        
        // Update UI
        CreateFriendsListUI();
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowInfo("Friend Removed", 
                friend.playerName + " removed from friends list");
        }
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"friend_name", friend.playerName}
            };
            AnalyticsManager.Instance.SendEvent("friend_removed", parameters);
        }
    }
    
    void UpdateFriendStatuses()
    {
        System.DateTime now = System.DateTime.Now;
        
        // Update online status (simulated)
        foreach (Friend friend in friendsList)
        {
            // Randomly update status for demo purposes
            if (Random.Range(0, 100) < 10) // 10% chance to update
            {
                string[] statuses = { "Online", "Offline", "InGame", "In Menu" };
                friend.status = statuses[Random.Range(0, statuses.Length)];
                friend.lastSeen = now;
                friend.isOnline = friend.status != "Offline";
                
                if (friend.status == "InGame")
                {
                    friend.currentActivity = "Playing Match";
                }
                else if (friend.status == "Online")
                {
                    friend.currentActivity = "In Main Menu";
                }
                else
                {
                    friend.currentActivity = friend.status;
                }
            }
        }
        
        // Update UI
        CreateFriendsListUI();
    }
    
    void CreateFriendsListUI()
    {
        if (friendsListContainer == null || friendItemPrefab == null) return;
        
        // Clear existing items
        foreach (Transform child in friendsListContainer)
        {
            Destroy(child.gameObject);
        }
        
        // Create UI for each friend
        foreach (Friend friend in friendsList)
        {
            GameObject friendObject = Instantiate(friendItemPrefab, friendsListContainer);
            FriendUI friendUI = friendObject.GetComponent<FriendUI>();
            
            if (friendUI != null)
            {
                friendUI.Initialize(friend);
            }
        }
    }
    
    public void ShowFriendsPanel()
    {
        if (friendsPanel != null)
        {
            friendsPanel.SetActive(true);
            CreateFriendsListUI();
        }
    }
    
    public void HideFriendsPanel()
    {
        if (friendsPanel != null)
        {
            friendsPanel.SetActive(false);
        }
    }
    
    public void OnAddFriendButtonClicked()
    {
        if (addFriendInput != null && !string.IsNullOrEmpty(addFriendInput.text))
        {
            AddFriend(addFriendInput.text.Trim());
            addFriendInput.text = "";
        }
    }
    
    public List<Friend> GetFriendsList()
    {
        return new List<Friend>(friendsList);
    }
    
    public List<Friend> GetOnlineFriends()
    {
        return friendsList.FindAll(f => f.isOnline);
    }
    
    public Friend GetFriendByName(string name)
    {
        return friendsList.Find(f => f.playerName == name);
    }
    
    public int GetFriendCount()
    {
        return friendsList.Count;
    }
    
    public int GetOnlineFriendCount()
    {
        return friendsList.FindAll(f => f.isOnline).Count;
    }
    
    public bool IsFriend(string playerName)
    {
        return friendsList.Exists(f => f.playerName == playerName);
    }
    
    // Methods for receiving friend requests (would be called by network system)
    public void ReceiveFriendRequest(Friend requester)
    {
        if (!enableFriendSystem) return;
        
        friendRequests.Add(requester);
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowNotification("Friend Request", 
                requester.playerName + " wants to be your friend!", 
                Notification.NotificationType.Info);
        }
    }
    
    // Methods for updating player status
    public void SetPlayerStatus(string status, string activity)
    {
        // This would update the player's status for their friends
        // In a real implementation, this would send to the server
        Debug.Log("Player status updated: " + status + " - " + activity);
    }
    
    public bool IsFriendSystemEnabled()
    {
        return enableFriendSystem;
    }
    
    public void SetFriendSystemEnabled(bool enabled)
    {
        enableFriendSystem = enabled;
    }
}