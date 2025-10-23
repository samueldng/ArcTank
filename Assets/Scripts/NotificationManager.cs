using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[System.Serializable]
public class Notification
{
    public string title;
    public string message;
    public float duration;
    public NotificationType type;
    public Sprite icon;
    
    public enum NotificationType
    {
        Info,
        Success,
        Warning,
        Error
    }
    
    public Notification(string title, string message, float duration, NotificationType type)
    {
        this.title = title;
        this.message = message;
        this.duration = duration;
        this.type = type;
    }
}

public class NotificationManager : MonoBehaviour
{
    [Header("UI References")]
    public Transform notificationContainer;
    public GameObject notificationPrefab;
    
    [Header("Settings")]
    public float defaultDuration = 3f;
    public int maxNotifications = 5;
    
    private Queue<Notification> notificationQueue = new Queue<Notification>();
    private List<GameObject> activeNotifications = new List<GameObject>();
    
    public static NotificationManager Instance;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void ShowNotification(string title, string message, Notification.NotificationType type = Notification.NotificationType.Info, float duration = -1)
    {
        if (duration <= 0) duration = defaultDuration;
        
        Notification notification = new Notification(title, message, duration, type);
        ShowNotification(notification);
    }
    
    public void ShowNotification(Notification notification)
    {
        // If we've reached max notifications, queue this one
        if (activeNotifications.Count >= maxNotifications)
        {
            notificationQueue.Enqueue(notification);
            return;
        }
        
        CreateNotificationUI(notification);
    }
    
    void CreateNotificationUI(Notification notification)
    {
        if (notificationPrefab == null || notificationContainer == null) return;
        
        // Create notification UI
        GameObject notificationObject = Instantiate(notificationPrefab, notificationContainer);
        activeNotifications.Add(notificationObject);
        
        // Get NotificationUI component
        NotificationUI notificationUI = notificationObject.GetComponent<NotificationUI>();
        if (notificationUI != null)
        {
            notificationUI.Initialize(notification, this);
        }
    }
    
    public void RemoveNotification(GameObject notificationObject)
    {
        if (activeNotifications.Contains(notificationObject))
        {
            activeNotifications.Remove(notificationObject);
            Destroy(notificationObject);
            
            // Show next notification in queue if available
            if (notificationQueue.Count > 0)
            {
                Notification nextNotification = notificationQueue.Dequeue();
                CreateNotificationUI(nextNotification);
            }
        }
    }
    
    // Convenience methods for different notification types
    public void ShowInfo(string title, string message, float duration = -1)
    {
        ShowNotification(title, message, Notification.NotificationType.Info, duration);
    }
    
    public void ShowSuccess(string title, string message, float duration = -1)
    {
        ShowNotification(title, message, Notification.NotificationType.Success, duration);
    }
    
    public void ShowWarning(string title, string message, float duration = -1)
    {
        ShowNotification(title, message, Notification.NotificationType.Warning, duration);
    }
    
    public void ShowError(string title, string message, float duration = -1)
    {
        ShowNotification(title, message, Notification.NotificationType.Error, duration);
    }
}