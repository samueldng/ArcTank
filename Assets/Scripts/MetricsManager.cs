using UnityEngine;
using System.Collections.Generic;

public class MetricsManager : MonoBehaviour
{
    [Header("Metrics Settings")]
    public bool enableMetrics = true;
    public float metricsUpdateInterval = 10f;
    
    [Header("Performance Metrics")]
    public float averageFPS = 0f;
    public int frameCount = 0;
    public float fpsTimer = 0f;
    public float minFPS = float.MaxValue;
    public float maxFPS = 0f;
    
    [Header("Gameplay Metrics")]
    public int totalShotsFired = 0;
    public int totalHits = 0;
    public int totalMisses = 0;
    public float averageShotAccuracy = 0f;
    public float totalTimeInMatches = 0f;
    public int matchesCompleted = 0;
    public float averageMatchDuration = 0f;
    
    [Header("Player Behavior")]
    public Dictionary<string, int> uiElementClicks = new Dictionary<string, int>();
    public Dictionary<string, float> timeInScreens = new Dictionary<string, float>();
    public List<float> shotDistances = new List<float>();
    public List<float> shotAngles = new List<float>();
    
    [Header("Technical Metrics")]
    public long totalMemoryUsage = 0;
    public int activeCoroutines = 0;
    public int activeObjects = 0;
    
    private float lastMetricsUpdate;
    private string currentScreen = "Unknown";
    private float screenStartTime;
    
    public static MetricsManager Instance;
    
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
        screenStartTime = Time.time;
        lastMetricsUpdate = Time.time;
    }
    
    void Update()
    {
        if (!enableMetrics) return;
        
        // Track FPS
        TrackFPS();
        
        // Update metrics periodically
        if (Time.time - lastMetricsUpdate > metricsUpdateInterval)
        {
            UpdateMetrics();
            lastMetricsUpdate = Time.time;
        }
    }
    
    void TrackFPS()
    {
        frameCount++;
        fpsTimer += Time.unscaledDeltaTime;
        
        if (fpsTimer >= 1.0f)
        {
            float currentFPS = frameCount / fpsTimer;
            averageFPS = (averageFPS * (Time.timeSinceLevelLoad - 1) + currentFPS) / Time.timeSinceLevelLoad;
            
            if (currentFPS < minFPS) minFPS = currentFPS;
            if (currentFPS > maxFPS) maxFPS = currentFPS;
            
            frameCount = 0;
            fpsTimer = 0f;
        }
    }
    
    void UpdateMetrics()
    {
        // Update memory usage
        totalMemoryUsage = System.GC.GetTotalMemory(false);
        
        // Update active objects count
        activeObjects = FindObjectsOfType<GameObject>().Length;
        
        Debug.Log(GenerateMetricsReport());
    }
    
    public void RecordShot(Vector3 startPosition, Vector3 endPosition)
    {
        if (!enableMetrics) return;
        
        totalShotsFired++;
        
        // Calculate distance and angle
        Vector3 shotVector = endPosition - startPosition;
        float distance = shotVector.magnitude;
        float angle = Mathf.Atan2(shotVector.y, shotVector.x) * Mathf.Rad2Deg;
        
        shotDistances.Add(distance);
        shotAngles.Add(angle);
        
        // Update accuracy
        UpdateAccuracy();
    }
    
    public void RecordHit(bool hit)
    {
        if (!enableMetrics) return;
        
        if (hit)
        {
            totalHits++;
        }
        else
        {
            totalMisses++;
        }
        
        UpdateAccuracy();
    }
    
    void UpdateAccuracy()
    {
        if (totalShotsFired > 0)
        {
            averageShotAccuracy = (float)totalHits / totalShotsFired * 100f;
        }
    }
    
    public void RecordMatchStart()
    {
        if (!enableMetrics) return;
        
        screenStartTime = Time.time;
    }
    
    public void RecordMatchEnd(float duration)
    {
        if (!enableMetrics) return;
        
        totalTimeInMatches += duration;
        matchesCompleted++;
        
        if (matchesCompleted > 0)
        {
            averageMatchDuration = totalTimeInMatches / matchesCompleted;
        }
    }
    
    public void RecordUIScreen(string screenName)
    {
        if (!enableMetrics) return;
        
        // Record time spent in previous screen
        if (!string.IsNullOrEmpty(currentScreen))
        {
            float timeSpent = Time.time - screenStartTime;
            if (timeInScreens.ContainsKey(currentScreen))
            {
                timeInScreens[currentScreen] += timeSpent;
            }
            else
            {
                timeInScreens[currentScreen] = timeSpent;
            }
        }
        
        // Set new screen
        currentScreen = screenName;
        screenStartTime = Time.time;
    }
    
    public void RecordUIClick(string elementName)
    {
        if (!enableMetrics) return;
        
        if (uiElementClicks.ContainsKey(elementName))
        {
            uiElementClicks[elementName]++;
        }
        else
        {
            uiElementClicks[elementName] = 1;
        }
    }
    
    public void RecordCoroutineStart()
    {
        activeCoroutines++;
    }
    
    public void RecordCoroutineEnd()
    {
        activeCoroutines = Mathf.Max(0, activeCoroutines - 1);
    }
    
    string GenerateMetricsReport()
    {
        System.Text.StringBuilder report = new System.Text.StringBuilder();
        report.AppendLine("=== METRICS REPORT ===");
        report.AppendLine("Performance:");
        report.AppendLine($"  Average FPS: {averageFPS:F1}");
        report.AppendLine($"  Min FPS: {minFPS:F1}");
        report.AppendLine($"  Max FPS: {maxFPS:F1}");
        report.AppendLine($"  Memory Usage: {totalMemoryUsage / (1024 * 1024):F1} MB");
        report.AppendLine($"  Active Objects: {activeObjects}");
        report.AppendLine($"  Active Coroutines: {activeCoroutines}");
        
        report.AppendLine("\nGameplay:");
        report.AppendLine($"  Total Shots: {totalShotsFired}");
        report.AppendLine($"  Hits: {totalHits}");
        report.AppendLine($"  Misses: {totalMisses}");
        report.AppendLine($"  Accuracy: {averageShotAccuracy:F1}%");
        report.AppendLine($"  Matches Completed: {matchesCompleted}");
        report.AppendLine($"  Avg Match Duration: {averageMatchDuration:F1}s");
        
        report.AppendLine("\nPlayer Behavior:");
        if (shotDistances.Count > 0)
        {
            float avgDistance = 0;
            foreach (float dist in shotDistances) avgDistance += dist;
            avgDistance /= shotDistances.Count;
            report.AppendLine($"  Avg Shot Distance: {avgDistance:F1}");
        }
        
        if (shotAngles.Count > 0)
        {
            float avgAngle = 0;
            foreach (float angle in shotAngles) avgAngle += angle;
            avgAngle /= shotAngles.Count;
            report.AppendLine($"  Avg Shot Angle: {avgAngle:F1}°");
        }
        
        return report.ToString();
    }
    
    public string GetMetricsReport()
    {
        return GenerateMetricsReport();
    }
    
    public void ResetMetrics()
    {
        averageFPS = 0f;
        frameCount = 0;
        fpsTimer = 0f;
        minFPS = float.MaxValue;
        maxFPS = 0f;
        
        totalShotsFired = 0;
        totalHits = 0;
        totalMisses = 0;
        averageShotAccuracy = 0f;
        totalTimeInMatches = 0f;
        matchesCompleted = 0;
        averageMatchDuration = 0f;
        
        uiElementClicks.Clear();
        timeInScreens.Clear();
        shotDistances.Clear();
        shotAngles.Clear();
        
        totalMemoryUsage = 0;
        activeCoroutines = 0;
        activeObjects = 0;
    }
    
    void OnApplicationQuit()
    {
        if (enableMetrics)
        {
            Debug.Log(GenerateMetricsReport());
        }
    }
}