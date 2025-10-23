using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

[System.Serializable]
public class ReplayData
{
    public string replayId;
    public string playerName;
    public System.DateTime recordDate;
    public float duration;
    public string mapName;
    public string gameMode;
    public int playerScore;
    public int opponentScore;
    public bool playerWon;
    public List<ReplayEvent> events;
    public string filePath;
}

[System.Serializable]
public class ReplayEvent
{
    public float timestamp;
    public ReplayEventType eventType;
    public Vector3 position;
    public Vector3 force;
    public string playerId;
    public string targetId;
    public float value;
    
    public enum ReplayEventType
    {
        PlayerMove,
        ProjectileFired,
        ProjectileHit,
        Explosion,
        PlayerDamage,
        PlayerDeath,
        TurnStart,
        TurnEnd,
        MatchStart,
        MatchEnd
    }
}

public class ReplayManager : MonoBehaviour
{
    [Header("Replay Settings")]
    public bool enableReplays = true;
    public bool autoRecord = true;
    public float maxReplayDuration = 300f; // 5 minutes
    public int maxReplayFiles = 10;
    public string replayFolder = "Replays";
    
    [Header("UI References")]
    public GameObject replayPanel;
    public Transform replayListContainer;
    public GameObject replayItemPrefab;
    public UnityEngine.UI.Slider playbackSlider;
    public UnityEngine.UI.Text timeText;
    public UnityEngine.UI.Button playButton;
    public UnityEngine.UI.Button pauseButton;
    public UnityEngine.UI.Button stopButton;
    public UnityEngine.UI.Toggle autoPlayToggle;
    
    private ReplayData currentReplay;
    private List<ReplayData> savedReplays = new List<ReplayData>();
    private bool isRecording = false;
    private bool isPlaying = false;
    private float playbackTime = 0f;
    private int currentEventIndex = 0;
    
    public static ReplayManager Instance;
    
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
        LoadSavedReplays();
    }
    
    void Update()
    {
        if (!enableReplays) return;
        
        if (isPlaying && currentReplay != null)
        {
            UpdatePlayback();
        }
    }
    
    public void StartRecording()
    {
        if (!enableReplays || isRecording) return;
        
        isRecording = true;
        currentReplay = new ReplayData
        {
            replayId = "replay_" + System.DateTime.Now.ToString("yyyyMMddHHmmss"),
            playerName = PlayerPrefs.GetString(GameConstants.PP_PLAYER_NAME, "Player"),
            recordDate = System.DateTime.Now,
            events = new List<ReplayEvent>(),
            duration = 0f
        };
        
        // Record initial event
        RecordEvent(ReplayEvent.ReplayEventType.MatchStart, Vector3.zero, Vector3.zero, "", "", 0f);
        
        Debug.Log("Replay recording started");
    }
    
    public void StopRecording()
    {
        if (!isRecording) return;
        
        isRecording = false;
        
        // Record final event
        if (currentReplay != null)
        {
            RecordEvent(ReplayEvent.ReplayEventType.MatchEnd, Vector3.zero, Vector3.zero, "", "", 0f);
            currentReplay.duration = playbackTime;
            
            // Save replay
            SaveReplay();
        }
        
        Debug.Log("Replay recording stopped");
    }
    
    public void RecordEvent(ReplayEvent.ReplayEventType eventType, Vector3 position, Vector3 force, 
                          string playerId, string targetId, float value)
    {
        if (!isRecording || currentReplay == null) return;
        
        ReplayEvent replayEvent = new ReplayEvent
        {
            timestamp = playbackTime,
            eventType = eventType,
            position = position,
            force = force,
            playerId = playerId,
            targetId = targetId,
            value = value
        };
        
        currentReplay.events.Add(replayEvent);
    }
    
    void SaveReplay()
    {
        if (currentReplay == null) return;
        
        // Create replay folder if it doesn't exist
        string folderPath = Path.Combine(Application.persistentDataPath, replayFolder);
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }
        
        // Generate file path
        string fileName = currentReplay.replayId + ".replay";
        currentReplay.filePath = Path.Combine(folderPath, fileName);
        
        // Serialize and save
        try
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(currentReplay.filePath, FileMode.Create);
            formatter.Serialize(stream, currentReplay);
            stream.Close();
            
            // Add to saved replays
            savedReplays.Add(currentReplay);
            
            // Limit number of saved replays
            if (savedReplays.Count > maxReplayFiles)
            {
                ReplayData oldestReplay = savedReplays[0];
                savedReplays.RemoveAt(0);
                if (File.Exists(oldestReplay.filePath))
                {
                    File.Delete(oldestReplay.filePath);
                }
            }
            
            Debug.Log("Replay saved: " + fileName);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to save replay: " + e.Message);
        }
    }
    
    void LoadSavedReplays()
    {
        string folderPath = Path.Combine(Application.persistentDataPath, replayFolder);
        if (!Directory.Exists(folderPath)) return;
        
        // Load all replay files
        string[] files = Directory.GetFiles(folderPath, "*.replay");
        foreach (string file in files)
        {
            try
            {
                BinaryFormatter formatter = new BinaryFormatter();
                FileStream stream = new FileStream(file, FileMode.Open);
                ReplayData replay = formatter.Deserialize(stream) as ReplayData;
                stream.Close();
                
                if (replay != null)
                {
                    replay.filePath = file;
                    savedReplays.Add(replay);
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError("Failed to load replay: " + e.Message);
            }
        }
        
        // Sort by date
        savedReplays.Sort((a, b) => b.recordDate.CompareTo(a.recordDate));
        
        Debug.Log("Loaded " + savedReplays.Count + " replays");
    }
    
    public void PlayReplay(ReplayData replay)
    {
        if (isPlaying) return;
        
        currentReplay = replay;
        isPlaying = true;
        playbackTime = 0f;
        currentEventIndex = 0;
        
        // Initialize playback
        InitializeReplayScene();
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowInfo("Replay", "Playing replay: " + replay.replayId);
        }
        
        // Update UI
        UpdateReplayUI();
    }
    
    void InitializeReplayScene()
    {
        // In a real implementation, this would set up the scene for replay playback
        // For now, we'll just simulate it
        Debug.Log("Replay scene initialized");
    }
    
    void UpdatePlayback()
    {
        if (currentReplay == null || currentReplay.events.Count == 0) return;
        
        // Update playback time
        playbackTime += Time.deltaTime;
        
        // Process events up to current time
        while (currentEventIndex < currentReplay.events.Count && 
               currentReplay.events[currentEventIndex].timestamp <= playbackTime)
        {
            ProcessReplayEvent(currentReplay.events[currentEventIndex]);
            currentEventIndex++;
        }
        
        // Check if replay is finished
        if (playbackTime >= currentReplay.duration)
        {
            StopPlayback();
        }
        
        // Update UI
        UpdateReplayUI();
    }
    
    void ProcessReplayEvent(ReplayEvent replayEvent)
    {
        // In a real implementation, this would recreate the game events
        // For now, we'll just log them
        switch (replayEvent.eventType)
        {
            case ReplayEvent.ReplayEventType.ProjectileFired:
                Debug.Log("Replay: Projectile fired at " + replayEvent.position);
                break;
            case ReplayEvent.ReplayEventType.Explosion:
                Debug.Log("Replay: Explosion at " + replayEvent.position);
                break;
            case ReplayEvent.ReplayEventType.PlayerDamage:
                Debug.Log("Replay: Player damaged by " + replayEvent.value + " points");
                break;
            case ReplayEvent.ReplayEventType.PlayerDeath:
                Debug.Log("Replay: Player died");
                break;
        }
    }
    
    public void PausePlayback()
    {
        isPlaying = false;
        UpdateReplayUI();
    }
    
    public void ResumePlayback()
    {
        isPlaying = true;
        UpdateReplayUI();
    }
    
    public void StopPlayback()
    {
        isPlaying = false;
        playbackTime = 0f;
        currentEventIndex = 0;
        UpdateReplayUI();
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowInfo("Replay", "Replay stopped");
        }
    }
    
    void UpdateReplayUI()
    {
        if (playbackSlider != null && currentReplay != null)
        {
            playbackSlider.value = Mathf.Clamp01(playbackTime / currentReplay.duration);
        }
        
        if (timeText != null && currentReplay != null)
        {
            timeText.text = FormatTime(playbackTime) + " / " + FormatTime(currentReplay.duration);
        }
        
        if (playButton != null)
        {
            playButton.gameObject.SetActive(!isPlaying);
        }
        
        if (pauseButton != null)
        {
            pauseButton.gameObject.SetActive(isPlaying);
        }
    }
    
    string FormatTime(float seconds)
    {
        int minutes = Mathf.FloorToInt(seconds / 60);
        int secs = Mathf.FloorToInt(seconds % 60);
        return minutes.ToString("00") + ":" + secs.ToString("00");
    }
    
    public void ShowReplayPanel()
    {
        if (replayPanel != null)
        {
            replayPanel.SetActive(true);
            CreateReplayListUI();
        }
    }
    
    public void HideReplayPanel()
    {
        if (replayPanel != null)
        {
            replayPanel.SetActive(false);
        }
    }
    
    void CreateReplayListUI()
    {
        if (replayListContainer == null || replayItemPrefab == null) return;
        
        // Clear existing items
        foreach (Transform child in replayListContainer)
        {
            Destroy(child.gameObject);
        }
        
        // Create UI for each replay
        foreach (ReplayData replay in savedReplays)
        {
            GameObject replayObject = Instantiate(replayItemPrefab, replayListContainer);
            ReplayItemUI replayUI = replayObject.GetComponent<ReplayItemUI>();
            
            if (replayUI != null)
            {
                replayUI.Initialize(replay);
            }
        }
    }
    
    public void DeleteReplay(ReplayData replay)
    {
        if (replay == null) return;
        
        // Remove from list
        savedReplays.Remove(replay);
        
        // Delete file
        if (!string.IsNullOrEmpty(replay.filePath) && File.Exists(replay.filePath))
        {
            File.Delete(replay.filePath);
        }
        
        // Refresh UI
        CreateReplayListUI();
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowInfo("Replay", "Replay deleted");
        }
    }
    
    public void ShareReplay(ReplayData replay)
    {
        if (replay == null) return;
        
        // In a real implementation, this would share the replay file
        if (SocialSharingManager.Instance != null)
        {
            SocialSharingManager.Instance.ShareGame();
        }
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Replay", "Replay shared!");
        }
    }
    
    public List<ReplayData> GetSavedReplays()
    {
        return new List<ReplayData>(savedReplays);
    }
    
    public bool IsRecording()
    {
        return isRecording;
    }
    
    public bool IsPlaying()
    {
        return isPlaying;
    }
    
    public bool IsReplayEnabled()
    {
        return enableReplays;
    }
    
    public void SetReplayEnabled(bool enabled)
    {
        enableReplays = enabled;
    }
}