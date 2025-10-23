using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class PushNotification
{
    public string id;
    public string title;
    public string message;
    public System.DateTime scheduleTime;
    public NotificationType type;
    public bool isRepeating;
    public float repeatInterval; // In hours
    public Dictionary<string, string> data;
    
    public enum NotificationType
    {
        General,
        Event,
        Reward,
        Social,
        Maintenance
    }
}

public class PushNotificationManager : MonoBehaviour
{
    [Header("Notification Settings")]
    public bool enablePushNotifications = true;
    public bool requestPermissionOnStart = true;
    public float checkInterval = 60f; // 1 minute
    
    [Header("Default Notifications")]
    public bool enableDailyReminder = true;
    public int dailyReminderHour = 18; // 6 PM
    public bool enableWeeklySummary = true;
    public DayOfWeek weeklySummaryDay = DayOfWeek.Sunday;
    public int weeklySummaryHour = 12; // Noon
    
    [Header("UI References")]
    public GameObject notificationSettingsPanel;
    public UnityEngine.UI.Toggle enableNotificationsToggle;
    public UnityEngine.UI.Toggle dailyReminderToggle;
    public UnityEngine.UI.Toggle weeklySummaryToggle;
    public UnityEngine.UI.Button testNotificationButton;
    
    private List<PushNotification> scheduledNotifications = new List<PushNotification>();
    private float lastCheckTime;
    
    public static PushNotificationManager Instance;
    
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
        lastCheckTime = Time.time;
        
        if (requestPermissionOnStart)
        {
            RequestNotificationPermission();
        }
        
        SetupDefaultNotifications();
        SetupUI();
    }
    
    void Update()
    {
        if (!enablePushNotifications) return;
        
        if (Time.time - lastCheckTime > checkInterval)
        {
            CheckScheduledNotifications();
            lastCheckTime = Time.time;
        }
    }
    
    void RequestNotificationPermission()
    {
        // In a real implementation, this would request permission from the OS
        // For mobile platforms, you would use platform-specific code
        Debug.Log("Requesting notification permission...");
        
        // Simulate permission granted
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowInfo("Notifications", 
                "Push notifications enabled");
        }
    }
    
    void SetupDefaultNotifications()
    {
        if (enableDailyReminder)
        {
            ScheduleDailyReminder();
        }
        
        if (enableWeeklySummary)
        {
            ScheduleWeeklySummary();
        }
    }
    
    void ScheduleDailyReminder()
    {
        System.DateTime now = System.DateTime.Now;
        System.DateTime reminderTime = new System.DateTime(now.Year, now.Month, now.Day, 
                                                         dailyReminderHour, 0, 0);
        
        // If today's reminder time has passed, schedule for tomorrow
        if (reminderTime <= now)
        {
            reminderTime = reminderTime.AddDays(1);
        }
        
        PushNotification dailyReminder = new PushNotification
        {
            id = "daily_reminder",
            title = "ArcTank Daily Reminder",
            message = "Don't forget to play today! New rewards are waiting for you.",
            scheduleTime = reminderTime,
            type = PushNotification.NotificationType.General,
            isRepeating = true,
            repeatInterval = 24f,
            data = new Dictionary<string, string>()
        };
        
        ScheduleNotification(dailyReminder);
    }
    
    void ScheduleWeeklySummary()
    {
        System.DateTime now = System.DateTime.Now;
        System.DateTime summaryTime = now;
        
        // Find next occurrence of the specified day
        while (summaryTime.DayOfWeek != weeklySummaryDay)
        {
            summaryTime = summaryTime.AddDays(1);
        }
        
        summaryTime = new System.DateTime(summaryTime.Year, summaryTime.Month, summaryTime.Day,
                                        weeklySummaryHour, 0, 0);
        
        // If this week's summary time has passed, schedule for next week
        if (summaryTime <= now)
        {
            summaryTime = summaryTime.AddDays(7);
        }
        
        PushNotification weeklySummary = new PushNotification
        {
            id = "weekly_summary",
            title = "ArcTank Weekly Summary",
            message = "Check out your weekly progress and new achievements!",
            scheduleTime = summaryTime,
            type = PushNotification.NotificationType.General,
            isRepeating = true,
            repeatInterval = 24f * 7f, // Weekly
            data = new Dictionary<string, string>()
        };
        
        ScheduleNotification(weeklySummary);
    }
    
    public void ScheduleNotification(PushNotification notification)
    {
        if (!enablePushNotifications) return;
        
        // Remove existing notification with same ID
        scheduledNotifications.RemoveAll(n => n.id == notification.id);
        
        // Add new notification
        scheduledNotifications.Add(notification);
        
        Debug.Log("Scheduled notification: " + notification.title + " for " + notification.scheduleTime);
    }
    
    void CheckScheduledNotifications()
    {
        System.DateTime now = System.DateTime.Now;
        List<PushNotification> notificationsToRemove = new List<PushNotification>();
        
        foreach (PushNotification notification in scheduledNotifications)
        {
            if (now >= notification.scheduleTime)
            {
                // Show notification
                ShowLocalNotification(notification);
                
                // Handle repeating notifications
                if (notification.isRepeating)
                {
                    // Schedule next occurrence
                    notification.scheduleTime = notification.scheduleTime.AddHours(notification.repeatInterval);
                }
                else
                {
                    // Remove non-repeating notifications
                    notificationsToRemove.Add(notification);
                }
            }
        }
        
        // Remove processed notifications
        foreach (PushNotification notification in notificationsToRemove)
        {
            scheduledNotifications.Remove(notification);
        }
    }
    
    void ShowLocalNotification(PushNotification notification)
    {
        // In a real implementation, this would show a local notification
        // For now, we'll use the in-game notification system
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowNotification(
                notification.title, 
                notification.message, 
                Notification.NotificationType.Info);
        }
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"notification_id", notification.id},
                {"notification_type", notification.type.ToString()}
            };
            AnalyticsManager.Instance.SendEvent("notification_shown", parameters);
        }
    }
    
    void SetupUI()
    {
        // Setup toggles
        if (enableNotificationsToggle != null)
        {
            enableNotificationsToggle.isOn = enablePushNotifications;
            enableNotificationsToggle.onValueChanged.AddListener(OnEnableNotificationsChanged);
        }
        
        if (dailyReminderToggle != null)
        {
            dailyReminderToggle.isOn = enableDailyReminder;
            dailyReminderToggle.onValueChanged.AddListener(OnDailyReminderChanged);
        }
        
        if (weeklySummaryToggle != null)
        {
            weeklySummaryToggle.isOn = enableWeeklySummary;
            weeklySummaryToggle.onValueChanged.AddListener(OnWeeklySummaryChanged);
        }
        
        // Setup test button
        if (testNotificationButton != null)
        {
            testNotificationButton.onClick.AddListener(SendTestNotification);
        }
    }
    
    void OnEnableNotificationsChanged(bool enabled)
    {
        enablePushNotifications = enabled;
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowInfo("Notifications", 
                enabled ? "Push notifications enabled" : "Push notifications disabled");
        }
    }
    
    void OnDailyReminderChanged(bool enabled)
    {
        enableDailyReminder = enabled;
        if (enabled)
        {
            ScheduleDailyReminder();
        }
        else
        {
            scheduledNotifications.RemoveAll(n => n.id == "daily_reminder");
        }
    }
    
    void OnWeeklySummaryChanged(bool enabled)
    {
        enableWeeklySummary = enabled;
        if (enabled)
        {
            ScheduleWeeklySummary();
        }
        else
        {
            scheduledNotifications.RemoveAll(n => n.id == "weekly_summary");
        }
    }
    
    public void SendTestNotification()
    {
        PushNotification testNotification = new PushNotification
        {
            id = "test_" + System.DateTime.Now.Ticks,
            title = "Test Notification",
            message = "This is a test notification from ArcTank!",
            scheduleTime = System.DateTime.Now.AddSeconds(5),
            type = PushNotification.NotificationType.General,
            isRepeating = false,
            data = new Dictionary<string, string>()
        };
        
        ScheduleNotification(testNotification);
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Test", 
                "Test notification scheduled. You'll see it in 5 seconds.");
        }
    }
    
    public void ShowNotificationSettings()
    {
        if (notificationSettingsPanel != null)
        {
            notificationSettingsPanel.SetActive(true);
        }
    }
    
    public void HideNotificationSettings()
    {
        if (notificationSettingsPanel != null)
        {
            notificationSettingsPanel.SetActive(false);
        }
    }
    
    // Event-based notifications
    public void ScheduleEventNotification(string eventId, string eventName, System.DateTime eventTime)
    {
        PushNotification eventNotification = new PushNotification
        {
            id = "event_" + eventId,
            title = "Event Starting Soon",
            message = eventName + " is starting in 30 minutes!",
            scheduleTime = eventTime.AddMinutes(-30),
            type = PushNotification.NotificationType.Event,
            isRepeating = false,
            data = new Dictionary<string, string> { { "event_id", eventId } }
        };
        
        ScheduleNotification(eventNotification);
    }
    
    public void ScheduleRewardNotification(string rewardId, string rewardName, System.DateTime rewardTime)
    {
        PushNotification rewardNotification = new PushNotification
        {
            id = "reward_" + rewardId,
            title = "Reward Available",
            message = "Your " + rewardName + " reward is ready to claim!",
            scheduleTime = rewardTime,
            type = PushNotification.NotificationType.Reward,
            isRepeating = false,
            data = new Dictionary<string, string> { { "reward_id", rewardId } }
        };
        
        ScheduleNotification(rewardNotification);
    }
    
    // Getter methods
    public List<PushNotification> GetScheduledNotifications()
    {
        return new List<PushNotification>(scheduledNotifications);
    }
    
    public bool ArePushNotificationsEnabled()
    {
        return enablePushNotifications;
    }
    
    public void SetPushNotificationsEnabled(bool enabled)
    {
        enablePushNotifications = enabled;
    }
}