using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class MatchmakingQueue
{
    public string queueName;
    public int playerCount;
    public int maxPlayers;
    public List<QueuedPlayer> players;
    public float averageWaitTime;
    public QueueType type;
    
    public enum QueueType
    {
        QuickMatch,
        Ranked,
        Custom,
        Tournament
    }
}

[System.Serializable]
public class QueuedPlayer
{
    public string playerId;
    public string playerName;
    public int playerLevel;
    public int mmr; // Matchmaking rating
    public System.DateTime queueTime;
    public string region;
    public List<string> preferredModes;
}

[System.Serializable]
public class GameMatch
{
    public string matchId;
    public List<QueuedPlayer> players;
    public string serverAddress;
    public int serverPort;
    public MatchStatus status;
    public System.DateTime startTime;
    public string mode;
    public string map;
    
    public enum MatchStatus
    {
        WaitingForPlayers,
        Starting,
        InProgress,
        Finished,
        Cancelled
    }
}

public class MatchmakingManager : MonoBehaviour
{
    [Header("Matchmaking Settings")]
    public bool enableMatchmaking = true;
    public float updateInterval = 5f;
    public int quickMatchPlayerCount = 2;
    public int rankedMatchPlayerCount = 2;
    public float maxWaitTime = 300f; // 5 minutes
    public string defaultRegion = "Global";
    
    [Header("Matchmaking Queues")]
    public List<MatchmakingQueue> queues;
    public List<GameMatch> activeMatches;
    
    [Header("UI References")]
    public GameObject matchmakingPanel;
    public UnityEngine.UI.Text statusText;
    public UnityEngine.UI.Text queuePositionText;
    public UnityEngine.UI.Text waitTimeText;
    public UnityEngine.UI.Slider waitTimeSlider;
    public GameObject cancelButton;
    
    private QueuedPlayer localPlayer;
    private MatchmakingQueue currentQueue;
    private float queueStartTime;
    private bool isInQueue = false;
    private float lastUpdateTime;
    
    public static MatchmakingManager Instance;
    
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
        lastUpdateTime = Time.time;
        CreateMatchmakingQueues();
    }
    
    void Update()
    {
        if (!enableMatchmaking) return;
        
        if (isInQueue && Time.time - lastUpdateTime > updateInterval)
        {
            UpdateQueueStatus();
            lastUpdateTime = Time.time;
        }
    }
    
    void CreateMatchmakingQueues()
    {
        // Create default queues
        MatchmakingQueue quickMatch = new MatchmakingQueue
        {
            queueName = "Quick Match",
            playerCount = 0,
            maxPlayers = 100,
            players = new List<QueuedPlayer>(),
            averageWaitTime = 30f,
            type = MatchmakingQueue.QueueType.QuickMatch
        };
        queues.Add(quickMatch);
        
        MatchmakingQueue ranked = new MatchmakingQueue
        {
            queueName = "Ranked",
            playerCount = 0,
            maxPlayers = 50,
            players = new List<QueuedPlayer>(),
            averageWaitTime = 60f,
            type = MatchmakingQueue.QueueType.Ranked
        };
        queues.Add(ranked);
        
        MatchmakingQueue custom = new MatchmakingQueue
        {
            queueName = "Custom Game",
            playerCount = 0,
            maxPlayers = 20,
            players = new List<QueuedPlayer>(),
            averageWaitTime = 0f,
            type = MatchmakingQueue.QueueType.Custom
        };
        queues.Add(custom);
    }
    
    public void JoinQueue(MatchmakingQueue.QueueType queueType)
    {
        if (!enableMatchmaking || isInQueue) return;
        
        // Find the queue
        currentQueue = queues.Find(q => q.type == queueType);
        if (currentQueue == null)
        {
            Debug.LogError("Queue not found: " + queueType);
            return;
        }
        
        // Create local player info
        localPlayer = new QueuedPlayer
        {
            playerId = SystemInfo.deviceUniqueIdentifier,
            playerName = PlayerPrefs.GetString(GameConstants.PP_PLAYER_NAME, "Player"),
            playerLevel = PlayerPrefs.GetInt(GameConstants.PP_PLAYER_LEVEL, 1),
            mmr = 1000, // Default MMR
            queueTime = System.DateTime.Now,
            region = defaultRegion,
            preferredModes = new List<string> { "Standard", "Deathmatch" }
        };
        
        // Add player to queue
        currentQueue.players.Add(localPlayer);
        currentQueue.playerCount++;
        queueStartTime = Time.time;
        isInQueue = true;
        
        // Show matchmaking panel
        ShowMatchmakingPanel();
        UpdateQueueUI();
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowInfo("Matchmaking", 
                "Joined " + currentQueue.queueName + " queue");
        }
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"queue_type", queueType.ToString()},
                {"player_level", localPlayer.playerLevel}
            };
            AnalyticsManager.Instance.SendEvent("queue_joined", parameters);
        }
    }
    
    public void LeaveQueue()
    {
        if (!isInQueue) return;
        
        // Remove player from queue
        if (currentQueue != null && localPlayer != null)
        {
            currentQueue.players.Remove(localPlayer);
            currentQueue.playerCount--;
        }
        
        // Reset queue state
        isInQueue = false;
        currentQueue = null;
        localPlayer = null;
        
        // Hide matchmaking panel
        HideMatchmakingPanel();
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowInfo("Matchmaking", 
                "Left matchmaking queue");
        }
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.SendEvent("queue_left");
        }
    }
    
    void UpdateQueueStatus()
    {
        if (!isInQueue || currentQueue == null) return;
        
        // Check if we've been in queue too long
        float timeInQueue = Time.time - queueStartTime;
        if (timeInQueue > maxWaitTime)
        {
            // Timeout - leave queue
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowWarning("Matchmaking", 
                    "Matchmaking timeout. Please try again.");
            }
            LeaveQueue();
            return;
        }
        
        // Check if we have enough players
        int requiredPlayers = GetRequiredPlayersForQueue(currentQueue.type);
        if (currentQueue.playerCount >= requiredPlayers)
        {
            // Enough players - start match
            StartMatch();
            return;
        }
        
        // Update UI
        UpdateQueueUI();
    }
    
    void UpdateQueueUI()
    {
        if (statusText != null)
        {
            statusText.text = "In Queue: " + currentQueue.queueName;
        }
        
        if (queuePositionText != null && localPlayer != null)
        {
            int position = currentQueue.players.IndexOf(localPlayer) + 1;
            queuePositionText.text = "Position: " + position + "/" + currentQueue.playerCount;
        }
        
        if (waitTimeText != null)
        {
            float timeInQueue = Time.time - queueStartTime;
            waitTimeText.text = "Wait Time: " + Mathf.FloorToInt(timeInQueue / 60) + ":" + 
                              (Mathf.FloorToInt(timeInQueue) % 60).ToString("00");
        }
        
        if (waitTimeSlider != null)
        {
            float timeInQueue = Time.time - queueStartTime;
            waitTimeSlider.value = Mathf.Clamp01(timeInQueue / maxWaitTime);
        }
    }
    
    void StartMatch()
    {
        if (currentQueue == null) return;
        
        // Create match
        GameMatch newMatch = new GameMatch
        {
            matchId = "match_" + System.DateTime.Now.ToString("yyyyMMddHHmmss"),
            players = new List<QueuedPlayer>(currentQueue.players),
            serverAddress = "127.0.0.1", // Would come from server in real implementation
            serverPort = 7777,
            status = GameMatch.MatchStatus.Starting,
            startTime = System.DateTime.Now,
            mode = "Standard",
            map = "DefaultMap"
        };
        
        activeMatches.Add(newMatch);
        
        // Remove players from queue
        int requiredPlayers = GetRequiredPlayersForQueue(currentQueue.type);
        currentQueue.players.RemoveRange(0, Mathf.Min(requiredPlayers, currentQueue.players.Count));
        currentQueue.playerCount -= requiredPlayers;
        
        // Reset queue state
        isInQueue = false;
        
        // Hide matchmaking panel
        HideMatchmakingPanel();
        
        // Notify player
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Match Found", 
                "Starting match! Connecting to server...");
        }
        
        // Start connection process
        ConnectToMatch(newMatch);
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"match_id", newMatch.matchId},
                {"player_count", newMatch.players.Count},
                {"mode", newMatch.mode}
            };
            AnalyticsManager.Instance.SendEvent("match_started", parameters);
        }
    }
    
    void ConnectToMatch(GameMatch match)
    {
        // In a real implementation, this would connect to the game server
        // For now, we'll simulate the connection
        StartCoroutine(SimulateConnection(match));
    }
    
    System.Collections.IEnumerator SimulateConnection(GameMatch match)
    {
        if (statusText != null)
        {
            statusText.text = "Connecting to match...";
        }
        
        // Simulate connection time
        yield return new WaitForSeconds(3f);
        
        // Launch battle scene
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartOnlineGame();
        }
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.SendEvent("match_connected");
        }
    }
    
    int GetRequiredPlayersForQueue(MatchmakingQueue.QueueType queueType)
    {
        switch (queueType)
        {
            case MatchmakingQueue.QueueType.QuickMatch:
                return quickMatchPlayerCount;
            case MatchmakingQueue.QueueType.Ranked:
                return rankedMatchPlayerCount;
            case MatchmakingQueue.QueueType.Custom:
                return 2; // Custom games can start with 2
            default:
                return 2;
        }
    }
    
    public void ShowMatchmakingPanel()
    {
        if (matchmakingPanel != null)
        {
            matchmakingPanel.SetActive(true);
        }
    }
    
    public void HideMatchmakingPanel()
    {
        if (matchmakingPanel != null)
        {
            matchmakingPanel.SetActive(false);
        }
    }
    
    public void OnCancelButtonClicked()
    {
        LeaveQueue();
    }
    
    // Getter methods
    public List<MatchmakingQueue> GetAvailableQueues()
    {
        return new List<MatchmakingQueue>(queues);
    }
    
    public MatchmakingQueue GetQueueByType(MatchmakingQueue.QueueType type)
    {
        return queues.Find(q => q.type == type);
    }
    
    public bool IsInQueue()
    {
        return isInQueue;
    }
    
    public float GetTimeInQueue()
    {
        if (isInQueue)
        {
            return Time.time - queueStartTime;
        }
        return 0f;
    }
    
    public bool IsMatchmakingEnabled()
    {
        return enableMatchmaking;
    }
    
    public void SetMatchmakingEnabled(bool enabled)
    {
        enableMatchmaking = enabled;
    }
}