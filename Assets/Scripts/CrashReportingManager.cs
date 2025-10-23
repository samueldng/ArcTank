using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

[System.Serializable]
public class CrashReport
{
    public string reportId;
    public System.DateTime timestamp;
    public string errorMessage;
    public string stackTrace;
    public string gameVersion;
    public string platform;
    public string deviceModel;
    public string deviceName;
    public int playerLevel;
    public string currentScene;
    public Dictionary<string, string> additionalData;
    public bool isSent;
}

public class CrashReportingManager : MonoBehaviour
{
    [Header("Crash Reporting Settings")]
    public bool enableCrashReporting = true;
    public bool autoSendReports = true;
    public bool saveLocalReports = true;
    public int maxLocalReports = 10;
    public string reportServerURL = "https://yourgame.com/crashreport/";
    
    [Header("UI References")]
    public GameObject crashReportPanel;
    public UnityEngine.UI.Text crashMessageText;
    public UnityEngine.UI.Button sendReportButton;
    public UnityEngine.UI.Button dontSendButton;
    public UnityEngine.UI.Toggle dontAskAgainToggle;
    
    private List<CrashReport> localReports = new List<CrashReport>();
    private bool hasUnhandledException = false;
    private string lastErrorMessage = "";
    private string lastStackTrace = "";
    
    public static CrashReportingManager Instance;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            // Set up exception handling
            if (enableCrashReporting)
            {
                Application.logMessageReceived += HandleLog;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        LoadLocalReports();
        CheckForPendingReports();
    }
    
    void HandleLog(string logString, string stackTrace, LogType type)
    {
        // Only handle errors and exceptions
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
        {
            // Don't report our own error messages
            if (logString.Contains("CrashReportingManager")) return;
            
            lastErrorMessage = logString;
            lastStackTrace = stackTrace;
            
            // For exceptions, show crash report dialog
            if (type == LogType.Exception)
            {
                hasUnhandledException = true;
                ShowCrashReportDialog();
            }
            
            // Create crash report
            CreateCrashReport(logString, stackTrace, type);
        }
    }
    
    void CreateCrashReport(string errorMessage, string stackTrace, LogType type)
    {
        CrashReport report = new CrashReport
        {
            reportId = "crash_" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + 
                      UnityEngine.Random.Range(1000, 9999),
            timestamp = System.DateTime.Now,
            errorMessage = errorMessage,
            stackTrace = stackTrace,
            gameVersion = GameConstants.GAME_VERSION,
            platform = Application.platform.ToString(),
            deviceModel = SystemInfo.deviceModel,
            deviceName = SystemInfo.deviceName,
            playerLevel = PlayerPrefs.GetInt(GameConstants.PP_PLAYER_LEVEL, 1),
            currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name,
            additionalData = new Dictionary<string, string>(),
            isSent = false
        };
        
        // Add additional context data
        report.additionalData["screen_width"] = Screen.width.ToString();
        report.additionalData["screen_height"] = Screen.height.ToString();
        report.additionalData["quality_level"] = QualitySettings.GetQualityLevel().ToString();
        report.additionalData["target_frame_rate"] = Application.targetFrameRate.ToString();
        report.additionalData["internet_reachability"] = Application.internetReachability.ToString();
        
        // Save locally if enabled
        if (saveLocalReports)
        {
            SaveLocalReport(report);
        }
        
        // Send report if auto-send is enabled
        if (autoSendReports && Application.internetReachability != NetworkReachability.NotReachable)
        {
            SendCrashReport(report);
        }
        
        Debug.Log("Crash report created: " + report.reportId);
    }
    
    void SaveLocalReport(CrashReport report)
    {
        localReports.Add(report);
        
        // Limit number of saved reports
        if (localReports.Count > maxLocalReports)
        {
            localReports.RemoveAt(0);
        }
        
        // Save to PlayerPrefs (in a real implementation, you might want to use a file)
        try
        {
            string reportsJson = JsonUtility.ToJson(new CrashReportList { reports = localReports });
            PlayerPrefs.SetString("CrashReports", reportsJson);
            PlayerPrefs.Save();
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to save crash report locally: " + e.Message);
        }
    }
    
    void LoadLocalReports()
    {
        try
        {
            string reportsJson = PlayerPrefs.GetString("CrashReports", "");
            if (!string.IsNullOrEmpty(reportsJson))
            {
                CrashReportList reportList = JsonUtility.FromJson<CrashReportList>(reportsJson);
                if (reportList != null && reportList.reports != null)
                {
                    localReports = reportList.reports;
                    
                    // Filter out already sent reports
                    localReports.RemoveAll(r => r.isSent);
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to load crash reports: " + e.Message);
        }
    }
    
    void CheckForPendingReports()
    {
        // Send any unsent reports if we have internet connection
        if (Application.internetReachability != NetworkReachability.NotReachable)
        {
            foreach (CrashReport report in localReports)
            {
                if (!report.isSent)
                {
                    SendCrashReport(report);
                }
            }
        }
    }
    
    void SendCrashReport(CrashReport report)
    {
        // In a real implementation, this would send the report to a server
        // For now, we'll simulate the sending
        StartCoroutine(SimulateReportSending(report));
    }
    
    System.Collections.IEnumerator SimulateReportSending(CrashReport report)
    {
        // Simulate network delay
        yield return new WaitForSeconds(Random.Range(0.5f, 2f));
        
        // Simulate success/failure
        bool success = Random.Range(0, 100) > 5; // 95% success rate
        
        if (success)
        {
            report.isSent = true;
            Debug.Log("Crash report sent successfully: " + report.reportId);
            
            // Update local storage
            SaveLocalReports();
            
            // Send analytics
            if (AnalyticsManager.Instance != null)
            {
                Dictionary<string, object> parameters = new Dictionary<string, object>
                {
                    {"report_id", report.reportId},
                    {"error_type", report.errorMessage.Contains("Exception") ? "Exception" : "Error"},
                    {"is_sent", true}
                };
                AnalyticsManager.Instance.SendEvent("crash_report_sent", parameters);
            }
        }
        else
        {
            Debug.LogWarning("Failed to send crash report: " + report.reportId);
            
            // Send analytics
            if (AnalyticsManager.Instance != null)
            {
                Dictionary<string, object> parameters = new Dictionary<string, object>
                {
                    {"report_id", report.reportId},
                    {"error_type", report.errorMessage.Contains("Exception") ? "Exception" : "Error"},
                    {"is_sent", false}
                };
                AnalyticsManager.Instance.SendEvent("crash_report_failed", parameters);
            }
        }
    }
    
    void ShowCrashReportDialog()
    {
        if (crashReportPanel != null)
        {
            crashReportPanel.SetActive(true);
            
            if (crashMessageText != null)
            {
                crashMessageText.text = "The game has encountered an unexpected error. " +
                                      "Would you like to send a crash report to help us fix this issue?";
            }
        }
    }
    
    public void SendReportButtonClicked()
    {
        if (hasUnhandledException)
        {
            // Create and send report for the last error
            CreateCrashReport(lastErrorMessage, lastStackTrace, LogType.Exception);
            
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowSuccess("Crash Report", 
                    "Thank you for sending the crash report. We'll look into this issue.");
            }
        }
        
        HideCrashReportDialog();
    }
    
    public void DontSendButtonClicked()
    {
        bool dontAskAgain = dontAskAgainToggle != null ? dontAskAgainToggle.isOn : false;
        
        if (dontAskAgain)
        {
            PlayerPrefs.SetInt("CrashReporting_AskToSend", 0);
            PlayerPrefs.Save();
        }
        
        HideCrashReportDialog();
    }
    
    void HideCrashReportDialog()
    {
        if (crashReportPanel != null)
        {
            crashReportPanel.SetActive(false);
        }
        
        hasUnhandledException = false;
        lastErrorMessage = "";
        lastStackTrace = "";
    }
    
    // Public methods for manual crash reporting
    public void ReportError(string errorMessage, string context = "")
    {
        if (!enableCrashReporting) return;
        
        string fullMessage = context + ": " + errorMessage;
        CreateCrashReport(fullMessage, "", LogType.Error);
    }
    
    public void ReportWarning(string warningMessage, string context = "")
    {
        if (!enableCrashReporting) return;
        
        string fullMessage = context + ": " + warningMessage;
        CreateCrashReport(fullMessage, "", LogType.Warning);
    }
    
    // Getter methods
    public List<CrashReport> GetLocalReports()
    {
        return new List<CrashReport>(localReports);
    }
    
    public int GetUnsentReportCount()
    {
        return localReports.FindAll(r => !r.isSent).Count;
    }
    
    public bool IsCrashReportingEnabled()
    {
        return enableCrashReporting;
    }
    
    public void SetCrashReportingEnabled(bool enabled)
    {
        if (enabled && !enableCrashReporting)
        {
            Application.logMessageReceived += HandleLog;
        }
        else if (!enabled && enableCrashReporting)
        {
            Application.logMessageReceived -= HandleLog;
        }
        
        enableCrashReporting = enabled;
    }
}

[System.Serializable]
public class CrashReportList
{
    public List<CrashReport> reports;
}