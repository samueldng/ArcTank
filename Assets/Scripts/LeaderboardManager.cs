using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class LeaderboardEntry
{
    public string playerId;
    public string playerName;
    public int score;
    public int rank;
    public string region;
    public System.DateTime lastUpdate;
    public int matchesPlayed;
    public int matchesWon;
    public float winRate;
}

public class LeaderboardManager : MonoBehaviour
{
    [Header("Leaderboard Settings")]
    public bool enableLeaderboards = true;
    public float refreshInterval = 60f; // 1 minute
    public int maxEntries = 100;
    public string defaultRegion = "Global";
    
    [Header("UI References")]
    public GameObject leaderboardPanel;
    public Transform leaderboardContainer;
    public GameObject leaderboardItemPrefab;
    public UnityEngine.UI.Dropdown regionDropdown;
    public UnityEngine.UI.Text titleText;
    
    [Header("Leaderboard Types")]
    public bool enableGlobalLeaderboard = true;
    public bool enableWeeklyLeaderboard = true;
    public bool enableFriendsLeaderboard = true;
    
    private List<LeaderboardEntry> globalLeaderboard = new List<LeaderboardEntry>();
    private List<LeaderboardEntry> weeklyLeaderboard = new List<LeaderboardEntry>();
    private List<LeaderboardEntry> friendsLeaderboard = new List<LeaderboardEntry>();
    
    private string currentRegion = "Global";
    private string currentLeaderboardType = "Global";
    private float lastRefreshTime;
    
    public static LeaderboardManager Instance;
    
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
        lastRefreshTime = Time.time;
        LoadLeaderboardData();
        SetupRegionDropdown();
    }
    
    void Update()
    {
        if (!enableLeaderboards) return;
        
        if (Time.time - lastRefreshTime > refreshInterval)
        {
            RefreshLeaderboards();
            lastRefreshTime = Time.time;
        }
    }
    
    void LoadLeaderboardData()
    {
        // In a real implementation, this would load from a server
        // For now, we'll create sample data
        CreateSampleLeaderboards();
    }
    
    void CreateSampleLeaderboards()
    {
        System.DateTime now = System.DateTime.Now;
        
        // Create sample global leaderboard
        globalLeaderboard.Clear();
        for (int i = 0; i < 20; i++)
        {
            LeaderboardEntry entry = new LeaderboardEntry
            {
                playerId = "player_" + (i + 1).ToString("000"),
                playerName = "Player" + (i + 1),
                score = Random.Range(1000, 10000),
                rank = i + 1,
                region = "Global",
                lastUpdate = now.AddHours(-Random.Range(0, 24)),
                matchesPlayed = Random.Range(10, 100),
                matchesWon = Random.Range(5, 50)
            };
            entry.winRate = (float)entry.matchesWon / entry.matchesPlayed * 100f;
            globalLeaderboard.Add(entry);
        }
        
        // Sort by score
        globalLeaderboard.Sort((a, b) => b.score.CompareTo(a.score));
        for (int i = 0; i < globalLeaderboard.Count; i++)
        {
            globalLeaderboard[i].rank = i + 1;
        }
        
        // Copy to weekly (same data for demo)
        weeklyLeaderboard = new List<LeaderboardEntry>(globalLeaderboard);
        
        // Copy to friends (subset for demo)
        friendsLeaderboard = new List<LeaderboardEntry>();
        for (int i = 0; i < Mathf.Min(10, globalLeaderboard.Count); i++)
        {
            friendsLeaderboard.Add(globalLeaderboard[i]);
        }
    }
    
    void RefreshLeaderboards()
    {
        // In a real implementation, this would fetch updated data from server
        Debug.Log("Leaderboards refreshed");
        CreateLeaderboardUI();
    }
    
    void SetupRegionDropdown()
    {
        if (regionDropdown == null) return;
        
        List<string> regions = new List<string> { "Global", "North America", "Europe", "Asia", "South America", "Africa", "Oceania" };
        List<UnityEngine.UI.Dropdown.OptionData> options = new List<UnityEngine.UI.Dropdown.OptionData>();
        
        foreach (string region in regions)
        {
            options.Add(new UnityEngine.UI.Dropdown.OptionData(region));
        }
        
        regionDropdown.ClearOptions();
        regionDropdown.AddOptions(options);
        regionDropdown.onValueChanged.AddListener(OnRegionChanged);
    }
    
    void OnRegionChanged(int index)
    {
        if (regionDropdown == null) return;
        
        currentRegion = regionDropdown.options[index].text;
        RefreshCurrentLeaderboard();
    }
    
    void RefreshCurrentLeaderboard()
    {
        // In a real implementation, this would fetch data for the selected region
        CreateLeaderboardUI();
    }
    
    void CreateLeaderboardUI()
    {
        if (leaderboardContainer == null || leaderboardItemPrefab == null) return;
        
        // Clear existing items
        foreach (Transform child in leaderboardContainer)
        {
            Destroy(child.gameObject);
        }
        
        // Get current leaderboard data
        List<LeaderboardEntry> currentLeaderboard = GetCurrentLeaderboard();
        
        // Create UI for each entry
        for (int i = 0; i < Mathf.Min(maxEntries, currentLeaderboard.Count); i++)
        {
            LeaderboardEntry entry = currentLeaderboard[i];
            GameObject entryObject = Instantiate(leaderboardItemPrefab, leaderboardContainer);
            LeaderboardEntryUI entryUI = entryObject.GetComponent<LeaderboardEntryUI>();
            
            if (entryUI != null)
            {
                entryUI.Initialize(entry, i < 3); // Top 3 get special treatment
            }
        }
        
        // Update title
        if (titleText != null)
        {
            titleText.text = currentLeaderboardType + " Leaderboard - " + currentRegion;
        }
    }
    
    List<LeaderboardEntry> GetCurrentLeaderboard()
    {
        switch (currentLeaderboardType)
        {
            case "Weekly":
                return weeklyLeaderboard;
            case "Friends":
                return friendsLeaderboard;
            default:
                return globalLeaderboard;
        }
    }
    
    public void ShowGlobalLeaderboard()
    {
        currentLeaderboardType = "Global";
        CreateLeaderboardUI();
    }
    
    public void ShowWeeklyLeaderboard()
    {
        currentLeaderboardType = "Weekly";
        CreateLeaderboardUI();
    }
    
    public void ShowFriendsLeaderboard()
    {
        currentLeaderboardType = "Friends";
        CreateLeaderboardUI();
    }
    
    public void SubmitScore(string playerName, int score)
    {
        if (!enableLeaderboards) return;
        
        // In a real implementation, this would send the score to the server
        Debug.Log("Score submitted: " + playerName + " - " + score);
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"player_name", playerName},
                {"score", score}
            };
            AnalyticsManager.Instance.SendEvent("score_submitted", parameters);
        }
    }
    
    public void ShowLeaderboardPanel()
    {
        if (leaderboardPanel != null)
        {
            leaderboardPanel.SetActive(true);
            ShowGlobalLeaderboard(); // Show default leaderboard
        }
    }
    
    public void HideLeaderboardPanel()
    {
        if (leaderboardPanel != null)
        {
            leaderboardPanel.SetActive(false);
        }
    }
    
    public List<LeaderboardEntry> GetGlobalLeaderboard()
    {
        return new List<LeaderboardEntry>(globalLeaderboard);
    }
    
    public List<LeaderboardEntry> GetWeeklyLeaderboard()
    {
        return new List<LeaderboardEntry>(weeklyLeaderboard);
    }
    
    public List<LeaderboardEntry> GetFriendsLeaderboard()
    {
        return new List<LeaderboardEntry>(friendsLeaderboard);
    }
    
    public LeaderboardEntry GetPlayerRank(string playerName)
    {
        List<LeaderboardEntry> currentLeaderboard = GetCurrentLeaderboard();
        return currentLeaderboard.Find(entry => entry.playerName == playerName);
    }
    
    public int GetPlayerRankNumber(string playerName)
    {
        LeaderboardEntry entry = GetPlayerRank(playerName);
        return entry != null ? entry.rank : -1;
    }
    
    public bool IsLeaderboardEnabled()
    {
        return enableLeaderboards;
    }
    
    public void SetLeaderboardEnabled(bool enabled)
    {
        enableLeaderboards = enabled;
    }
    
    // Methods for updating player stats
    public void UpdatePlayerStats(string playerName, int matchesPlayed, int matchesWon, int totalScore)
    {
        // This would update player stats for leaderboard calculations
        Debug.Log("Player stats updated: " + playerName);
    }
}