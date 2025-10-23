using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class NotificationUI : MonoBehaviour
{
    [Header("UI Elements")]
    public Text titleText;
    public Text messageText;
    public Image iconImage;
    public Image background;
    public Button closeButton;
    
    private Notification notification;
    private NotificationManager notificationManager;
    private float timer;
    
    void Update()
    {
        if (notification != null)
        {
            timer += Time.deltaTime;
            if (timer >= notification.duration)
            {
                CloseNotification();
            }
        }
    }
    
    public void Initialize(Notification notification, NotificationManager notificationManager)
    {
        this.notification = notification;
        this.notificationManager = notificationManager;
        this.timer = 0f;
        
        // Update UI elements
        if (titleText != null)
            titleText.text = notification.title;
            
        if (messageText != null)
            messageText.text = notification.message;
            
        if (iconImage != null && notification.icon != null)
            iconImage.sprite = notification.icon;
            
        // Set background color based on notification type
        if (background != null)
        {
            Color backgroundColor = GetBackgroundColor(notification.type);
            background.color = backgroundColor;
        }
        
        // Set up close button
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(CloseNotification);
        }
        
        // Start fade-in animation
        StartCoroutine(FadeIn());
    }
    
    Color GetBackgroundColor(Notification.NotificationType type)
    {
        switch (type)
        {
            case Notification.NotificationType.Info:
                return new Color(0.2f, 0.6f, 1f, 0.9f); // Blue
            case Notification.NotificationType.Success:
                return new Color(0.2f, 0.8f, 0.2f, 0.9f); // Green
            case Notification.NotificationType.Warning:
                return new Color(1f, 0.8f, 0.2f, 0.9f); // Yellow
            case Notification.NotificationType.Error:
                return new Color(0.8f, 0.2f, 0.2f, 0.9f); // Red
            default:
                return new Color(0.2f, 0.2f, 0.2f, 0.9f); // Gray
        }
    }
    
    IEnumerator FadeIn()
    {
        CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            float elapsedTime = 0f;
            float fadeTime = 0.3f;
            
            while (elapsedTime < fadeTime)
            {
                canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeTime);
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            
            canvasGroup.alpha = 1f;
        }
    }
    
    IEnumerator FadeOut()
    {
        CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup != null)
        {
            float elapsedTime = 0f;
            float fadeTime = 0.3f;
            
            while (elapsedTime < fadeTime)
            {
                canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeTime);
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            
            canvasGroup.alpha = 0f;
        }
        
        // Remove notification
        if (notificationManager != null)
        {
            notificationManager.RemoveNotification(gameObject);
        }
    }
    
    public void CloseNotification()
    {
        StartCoroutine(FadeOut());
    }
}