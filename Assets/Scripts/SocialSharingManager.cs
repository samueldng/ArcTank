using UnityEngine;
using System.Collections.Generic;

public class SocialSharingManager : MonoBehaviour
{
    [Header("Sharing Settings")]
    public bool enableSocialSharing = true;
    public string gameURL = "https://yourgame.com";
    public string appStoreURL = "https://apps.apple.com/app/yourgame";
    public string playStoreURL = "https://play.google.com/store/apps/details?id=yourgame";
    
    [Header("Share Content")]
    public string defaultShareText = "Check out this awesome game!";
    public string victoryShareText = "I just won a match in ArcTank! Can you beat my score?";
    public string achievementShareText = "I unlocked a new achievement in ArcTank!";
    public string screenshotShareText = "Check out this epic moment in ArcTank!";
    
    [Header("Sharing Platforms")]
    public bool enableFacebook = true;
    public bool enableTwitter = true;
    public bool enableInstagram = true;
    public bool enableWhatsApp = true;
    public bool enableCopyLink = true;
    
    [Header("UI References")]
    public GameObject sharingPanel;
    public GameObject shareConfirmationPanel;
    
    public static SocialSharingManager Instance;
    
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
    
    public void ShareGame()
    {
        if (!enableSocialSharing) return;
        
        string shareText = defaultShareText + " " + gameURL;
        ShareContent(shareText, null);
    }
    
    public void ShareVictory(int score)
    {
        if (!enableSocialSharing) return;
        
        string shareText = string.Format(victoryShareText, score) + " " + gameURL;
        ShareContent(shareText, null);
    }
    
    public void ShareAchievement(string achievementName)
    {
        if (!enableSocialSharing) return;
        
        string shareText = achievementShareText.Replace("{achievement}", achievementName) + " " + gameURL;
        ShareContent(shareText, null);
    }
    
    public void ShareScreenshot(Texture2D screenshot)
    {
        if (!enableSocialSharing) return;
        
        string shareText = screenshotShareText + " " + gameURL;
        ShareContent(shareText, screenshot);
    }
    
    public void ShareMatchResult(bool won, int score, float matchDuration)
    {
        if (!enableSocialSharing) return;
        
        string resultText = won ? "won" : "played";
        string shareText = $"I just {resultText} a match in ArcTank! Score: {score}, Time: {matchDuration:F1}s " + gameURL;
        ShareContent(shareText, null);
    }
    
    void ShareContent(string text, Texture2D image)
    {
        // Show sharing panel
        ShowSharingPanel();
        
        // Log analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"content_length", text.Length},
                {"has_image", image != null}
            };
            AnalyticsManager.Instance.SendEvent("share_initiated", parameters);
        }
    }
    
    public void ShareToFacebook()
    {
        if (!enableFacebook) return;
        
        // In a real implementation, this would integrate with Facebook SDK
        Debug.Log("Sharing to Facebook");
        
        ShowShareConfirmation("Facebook");
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.SendEvent("share_facebook");
        }
    }
    
    public void ShareToTwitter()
    {
        if (!enableTwitter) return;
        
        // In a real implementation, this would integrate with Twitter API
        Debug.Log("Sharing to Twitter");
        
        ShowShareConfirmation("Twitter");
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.SendEvent("share_twitter");
        }
    }
    
    public void ShareToInstagram()
    {
        if (!enableInstagram) return;
        
        // In a real implementation, this would integrate with Instagram API
        Debug.Log("Sharing to Instagram");
        
        ShowShareConfirmation("Instagram");
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.SendEvent("share_instagram");
        }
    }
    
    public void ShareToWhatsApp()
    {
        if (!enableWhatsApp) return;
        
        // In a real implementation, this would integrate with WhatsApp
        Debug.Log("Sharing to WhatsApp");
        
        ShowShareConfirmation("WhatsApp");
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.SendEvent("share_whatsapp");
        }
    }
    
    public void CopyShareLink()
    {
        if (!enableCopyLink) return;
        
        string link = gameURL;
        CopyToClipboard(link);
        
        ShowShareConfirmation("Link Copied");
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.SendEvent("share_copy_link");
        }
    }
    
    void CopyToClipboard(string text)
    {
        #if UNITY_WEBGL
        // WebGL doesn't support clipboard operations
        Debug.Log("Copying to clipboard: " + text);
        #else
        GUIUtility.systemCopyBuffer = text;
        #endif
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Copied", "Link copied to clipboard!");
        }
    }
    
    void ShowSharingPanel()
    {
        if (sharingPanel != null)
        {
            sharingPanel.SetActive(true);
        }
    }
    
    public void HideSharingPanel()
    {
        if (sharingPanel != null)
        {
            sharingPanel.SetActive(false);
        }
    }
    
    void ShowShareConfirmation(string platform)
    {
        if (shareConfirmationPanel != null)
        {
            shareConfirmationPanel.SetActive(true);
            
            // Hide after delay
            Invoke("HideShareConfirmation", 2f);
        }
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Shared", "Content shared to " + platform);
        }
    }
    
    void HideShareConfirmation()
    {
        if (shareConfirmationPanel != null)
        {
            shareConfirmationPanel.SetActive(false);
        }
        
        HideSharingPanel();
    }
    
    public void RateGame()
    {
        string url = "";
        
        #if UNITY_ANDROID
        url = playStoreURL;
        #elif UNITY_IOS
        url = appStoreURL;
        #else
        url = gameURL;
        #endif
        
        if (!string.IsNullOrEmpty(url))
        {
            Application.OpenURL(url);
            
            // Send analytics
            if (AnalyticsManager.Instance != null)
            {
                AnalyticsManager.Instance.SendEvent("rate_game_clicked");
            }
        }
    }
    
    public void JoinCommunity()
    {
        string communityURL = "https://discord.gg/yourgame"; // Example Discord URL
        Application.OpenURL(communityURL);
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.SendEvent("join_community_clicked");
        }
    }
    
    public bool IsSocialSharingEnabled()
    {
        return enableSocialSharing;
    }
    
    public void SetSocialSharingEnabled(bool enabled)
    {
        enableSocialSharing = enabled;
    }
}