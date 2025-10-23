using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class PerformanceManager : MonoBehaviour
{
    [Header("Performance Monitoring")]
    public bool enablePerformanceMonitoring = true;
    public float updateInterval = 1f;
    public bool showPerformanceUI = false;
    
    [Header("Performance Thresholds")]
    public float targetFPS = 60f;
    public float lowFPSThreshold = 30f;
    public float criticalFPSThreshold = 15f;
    public int maxParticleCount = 1000;
    public int maxActiveObjects = 1000;
    
    [Header("Adaptive Settings")]
    public bool enableAdaptiveQuality = true;
    public float adaptationDelay = 5f;
    public int framesToAverage = 10;
    
    [Header("UI References")]
    public GameObject performancePanel;
    public Text fpsText;
    public Text memoryText;
    public Text objectsText;
    public Text particlesText;
    public Text qualityText;
    public Image fpsBar;
    
    [Header("Debug")]
    public bool showDebugInfo = false;
    
    private float lastUpdate;
    private float averageFPS;
    private int frameCount;
    private float fpsTimer;
    private List<float> fpsHistory = new List<float>();
    
    private int currentQualityLevel;
    private bool isAdapting = false;
    private float lastAdaptationTime;
    
    private int particleCount;
    private int activeObjectCount;
    private long memoryUsage;
    
    public static PerformanceManager Instance;
    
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
        currentQualityLevel = QualitySettings.GetQualityLevel();
        lastUpdate = Time.time;
        lastAdaptationTime = Time.time;
    }
    
    void Update()
    {
        if (!enablePerformanceMonitoring) return;
        
        // Track FPS
        TrackFPS();
        
        // Update performance metrics periodically
        if (Time.time - lastUpdate > updateInterval)
        {
            UpdatePerformanceMetrics();
            lastUpdate = Time.time;
        }
        
        // Adapt quality settings if enabled
        if (enableAdaptiveQuality && Time.time - lastAdaptationTime > adaptationDelay)
        {
            AdaptQualitySettings();
            lastAdaptationTime = Time.time;
        }
        
        // Update UI if visible
        if (showPerformanceUI && performancePanel != null && performancePanel.activeSelf)
        {
            UpdatePerformanceUI();
        }
    }
    
    void TrackFPS()
    {
        frameCount++;
        fpsTimer += Time.unscaledDeltaTime;
        
        if (fpsTimer >= 1.0f)
        {
            float currentFPS = frameCount / fpsTimer;
            
            // Add to history
            fpsHistory.Add(currentFPS);
            if (fpsHistory.Count > framesToAverage)
            {
                fpsHistory.RemoveAt(0);
            }
            
            // Calculate average
            float sum = 0;
            foreach (float fps in fpsHistory)
            {
                sum += fps;
            }
            averageFPS = sum / fpsHistory.Count;
            
            frameCount = 0;
            fpsTimer = 0f;
        }
    }
    
    void UpdatePerformanceMetrics()
    {
        // Count particles
        ParticleSystem[] particleSystems = FindObjectsOfType<ParticleSystem>();
        particleCount = 0;
        foreach (ParticleSystem ps in particleSystems)
        {
            if (ps.isPlaying)
            {
                particleCount += ps.particleCount;
            }
        }
        
        // Count active objects
        activeObjectCount = FindObjectsOfType<GameObject>().Length;
        
        // Get memory usage
        memoryUsage = System.GC.GetTotalMemory(false);
        
        // Debug info
        if (showDebugInfo)
        {
            Debug.Log($"Performance: {averageFPS:F1} FPS, {memoryUsage / (1024 * 1024):F1} MB, {activeObjectCount} objects, {particleCount} particles");
        }
    }
    
    void AdaptQualitySettings()
    {
        if (isAdapting || fpsHistory.Count < framesToAverage) return;
        
        isAdapting = true;
        
        // Check if we need to adjust quality
        if (averageFPS < criticalFPSThreshold && currentQualityLevel > 0)
        {
            // Critical performance - reduce quality significantly
            currentQualityLevel = Mathf.Max(0, currentQualityLevel - 2);
            QualitySettings.SetQualityLevel(currentQualityLevel);
            
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowWarning("Performance", 
                    "Critical performance detected. Quality settings reduced.");
            }
            
            Debug.Log("Critical performance - Quality reduced to level " + currentQualityLevel);
        }
        else if (averageFPS < lowFPSThreshold && currentQualityLevel > 0)
        {
            // Low performance - reduce quality
            currentQualityLevel = Mathf.Max(0, currentQualityLevel - 1);
            QualitySettings.SetQualityLevel(currentQualityLevel);
            
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowInfo("Performance", 
                    "Low performance detected. Quality settings reduced.");
            }
            
            Debug.Log("Low performance - Quality reduced to level " + currentQualityLevel);
        }
        else if (averageFPS > targetFPS * 0.9f && currentQualityLevel < QualitySettings.names.Length - 1)
        {
            // Good performance - can we increase quality?
            if (particleCount < maxParticleCount && activeObjectCount < maxActiveObjects)
            {
                currentQualityLevel = Mathf.Min(QualitySettings.names.Length - 1, currentQualityLevel + 1);
                QualitySettings.SetQualityLevel(currentQualityLevel);
                
                Debug.Log("Good performance - Quality increased to level " + currentQualityLevel);
            }
        }
        
        isAdapting = false;
    }
    
    void UpdatePerformanceUI()
    {
        if (fpsText != null)
        {
            fpsText.text = $"FPS: {averageFPS:F1}";
        }
        
        if (memoryText != null)
        {
            memoryText.text = $"Memory: {memoryUsage / (1024 * 1024):F1} MB";
        }
        
        if (objectsText != null)
        {
            objectsText.text = $"Objects: {activeObjectCount}";
        }
        
        if (particlesText != null)
        {
            particlesText.text = $"Particles: {particleCount}";
        }
        
        if (qualityText != null)
        {
            qualityText.text = $"Quality: {QualitySettings.names[currentQualityLevel]}";
        }
        
        if (fpsBar != null)
        {
            // Update FPS bar color based on performance
            float fpsRatio = averageFPS / targetFPS;
            if (fpsRatio < 0.5f)
            {
                fpsBar.color = Color.red;
            }
            else if (fpsRatio < 0.8f)
            {
                fpsBar.color = Color.yellow;
            }
            else
            {
                fpsBar.color = Color.green;
            }
            
            fpsBar.fillAmount = Mathf.Clamp01(fpsRatio);
        }
    }
    
    public void ShowPerformancePanel()
    {
        if (performancePanel != null)
        {
            performancePanel.SetActive(true);
        }
    }
    
    public void HidePerformancePanel()
    {
        if (performancePanel != null)
        {
            performancePanel.SetActive(false);
        }
    }
    
    public void TogglePerformancePanel()
    {
        if (performancePanel != null)
        {
            performancePanel.SetActive(!performancePanel.activeSelf);
        }
    }
    
    // Performance optimization methods
    public void OptimizeParticles()
    {
        ParticleSystem[] particleSystems = FindObjectsOfType<ParticleSystem>();
        foreach (ParticleSystem ps in particleSystems)
        {
            // Reduce particle count if over limit
            if (ps.particleCount > maxParticleCount / 10)
            {
                var main = ps.main;
                main.maxParticles = Mathf.Min(main.maxParticles, maxParticleCount / 10);
            }
        }
    }
    
    public void ReduceDrawDistance()
    {
        // Reduce camera draw distance
        Camera[] cameras = FindObjectsOfType<Camera>();
        foreach (Camera cam in cameras)
        {
            if (cam.farClipPlane > 100f)
            {
                cam.farClipPlane = 100f;
            }
        }
    }
    
    public void DisableNonEssentialEffects()
    {
        // Disable non-essential visual effects
        // This would depend on your specific effects system
        Debug.Log("Non-essential effects disabled for performance");
    }
    
    // Getter methods
    public float GetAverageFPS()
    {
        return averageFPS;
    }
    
    public int GetParticleCount()
    {
        return particleCount;
    }
    
    public int GetActiveObjectCount()
    {
        return activeObjectCount;
    }
    
    public long GetMemoryUsage()
    {
        return memoryUsage;
    }
    
    public int GetQualityLevel()
    {
        return currentQualityLevel;
    }
    
    public bool IsPerformanceMonitoringEnabled()
    {
        return enablePerformanceMonitoring;
    }
    
    public void SetPerformanceMonitoringEnabled(bool enabled)
    {
        enablePerformanceMonitoring = enabled;
    }
    
    public bool IsAdaptiveQualityEnabled()
    {
        return enableAdaptiveQuality;
    }
    
    public void SetAdaptiveQualityEnabled(bool enabled)
    {
        enableAdaptiveQuality = enabled;
    }
}