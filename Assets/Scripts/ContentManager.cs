using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

[System.Serializable]
public class ContentPackage
{
    public string id;
    public string name;
    public string description;
    public ContentType type;
    public float price;
    public string version;
    public bool isDownloaded;
    public bool isInstalled;
    public long size;
    public string downloadURL;
    public string fileName;
    public List<string> dependencies;
    public System.DateTime releaseDate;
    public bool isRequired;
    
    public enum ContentType
    {
        Map,
        Weapon,
        Skin,
        Character,
        Expansion,
        Update,
        Patch
    }
}

public class ContentManager : MonoBehaviour
{
    [Header("Content Settings")]
    public bool enableContentManager = true;
    public string contentServerURL = "https://yourgame.com/content/";
    public string contentDownloadPath = "Downloads/";
    public float checkInterval = 300f; // 5 minutes
    
    [Header("UI References")]
    public GameObject contentPanel;
    public Transform contentListContainer;
    public GameObject contentItemPrefab;
    public UnityEngine.UI.Text statusText;
    public UnityEngine.UI.Slider downloadProgressSlider;
    
    [Header("Content Packages")]
    public List<ContentPackage> availableContent;
    public List<ContentPackage> installedContent;
    
    private float lastCheckTime;
    private bool isDownloading = false;
    private string currentDownloadPackage = "";
    private float downloadProgress = 0f;
    
    public static ContentManager Instance;
    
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
        LoadInstalledContent();
        CheckForUpdates();
    }
    
    void Update()
    {
        if (!enableContentManager) return;
        
        if (Time.time - lastCheckTime > checkInterval)
        {
            CheckForUpdates();
            lastCheckTime = Time.time;
        }
    }
    
    void LoadInstalledContent()
    {
        // In a real implementation, this would load from a manifest file or registry
        // For now, we'll create some sample content
        CreateSampleContent();
    }
    
    void CreateSampleContent()
    {
        System.DateTime now = System.DateTime.Now;
        
        // Base game content (already installed)
        ContentPackage baseGame = new ContentPackage
        {
            id = "base_game",
            name = "ArcTank Base Game",
            description = "The complete base game experience",
            type = ContentPackage.ContentType.Expansion,
            price = 0f,
            version = "1.0.0",
            isDownloaded = true,
            isInstalled = true,
            size = 500000000, // 500 MB
            releaseDate = now.AddDays(-30),
            isRequired = true,
            dependencies = new List<string>()
        };
        installedContent.Add(baseGame);
        
        // Sample downloadable content
        ContentPackage newMap = new ContentPackage
        {
            id = "map_volcano",
            name = "Volcano Map Pack",
            description = "3 new volcanic battlefields",
            type = ContentPackage.ContentType.Map,
            price = 2.99f,
            version = "1.0.0",
            isDownloaded = false,
            isInstalled = false,
            size = 50000000, // 50 MB
            downloadURL = contentServerURL + "maps/volcano.zip",
            fileName = "volcano.zip",
            releaseDate = now.AddDays(-5),
            isRequired = false,
            dependencies = new List<string> { "base_game" }
        };
        availableContent.Add(newMap);
        
        ContentPackage weaponPack = new ContentPackage
        {
            id = "weapons_laser",
            name = "Laser Weapons Pack",
            description = "3 high-tech laser weapons",
            type = ContentPackage.ContentType.Weapon,
            price = 1.99f,
            version = "1.0.0",
            isDownloaded = false,
            isInstalled = false,
            size = 30000000, // 30 MB
            downloadURL = contentServerURL + "weapons/laser.zip",
            fileName = "laser.zip",
            releaseDate = now.AddDays(-2),
            isRequired = false,
            dependencies = new List<string> { "base_game" }
        };
        availableContent.Add(weaponPack);
        
        ContentPackage skinPack = new ContentPackage
        {
            id = "skins_neon",
            name = "Neon Skin Pack",
            description = "5 neon-themed tank skins",
            type = ContentPackage.ContentType.Skin,
            price = 0.99f,
            version = "1.0.0",
            isDownloaded = true, // Already downloaded for demo
            isInstalled = false,
            size = 20000000, // 20 MB
            downloadURL = contentServerURL + "skins/neon.zip",
            fileName = "neon.zip",
            releaseDate = now.AddDays(-1),
            isRequired = false,
            dependencies = new List<string> { "base_game" }
        };
        availableContent.Add(skinPack);
    }
    
    public void CheckForUpdates()
    {
        if (!enableContentManager) return;
        
        // In a real implementation, this would check a server for new content
        Debug.Log("Checking for content updates...");
        
        // Update UI status
        if (statusText != null)
        {
            statusText.text = "Checking for updates...";
        }
        
        // Simulate network check
        Invoke("OnUpdateCheckComplete", 2f);
    }
    
    void OnUpdateCheckComplete()
    {
        if (statusText != null)
        {
            statusText.text = "Content list updated";
        }
        
        // Refresh UI
        CreateContentListUI();
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"available_content", availableContent.Count},
                {"installed_content", installedContent.Count}
            };
            AnalyticsManager.Instance.SendEvent("content_check_complete", parameters);
        }
    }
    
    void CreateContentListUI()
    {
        if (contentListContainer == null || contentItemPrefab == null) return;
        
        // Clear existing items
        foreach (Transform child in contentListContainer)
        {
            Destroy(child.gameObject);
        }
        
        // Create UI for each available content
        foreach (ContentPackage content in availableContent)
        {
            GameObject contentObject = Instantiate(contentItemPrefab, contentListContainer);
            ContentItemUI contentUI = contentObject.GetComponent<ContentItemUI>();
            
            if (contentUI != null)
            {
                contentUI.Initialize(content);
            }
        }
    }
    
    public void DownloadContent(ContentPackage content)
    {
        if (!enableContentManager || isDownloading) return;
        
        if (content.isDownloaded)
        {
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowInfo("Content", 
                    content.name + " is already downloaded");
            }
            return;
        }
        
        // Start download
        isDownloading = true;
        currentDownloadPackage = content.id;
        downloadProgress = 0f;
        
        if (statusText != null)
        {
            statusText.text = "Downloading " + content.name + "...";
        }
        
        // In a real implementation, this would download from the server
        // For now, we'll simulate the download
        StartCoroutine(SimulateDownload(content));
    }
    
    System.Collections.IEnumerator SimulateDownload(ContentPackage content)
    {
        // Simulate download progress
        while (downloadProgress < 1f)
        {
            downloadProgress += 0.02f;
            
            if (downloadProgressSlider != null)
            {
                downloadProgressSlider.value = downloadProgress;
            }
            
            yield return new WaitForSeconds(0.1f);
        }
        
        // Mark as downloaded
        content.isDownloaded = true;
        isDownloading = false;
        currentDownloadPackage = "";
        downloadProgress = 0f;
        
        if (statusText != null)
        {
            statusText.text = "Download complete: " + content.name;
        }
        
        if (downloadProgressSlider != null)
        {
            downloadProgressSlider.value = 1f;
        }
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Download Complete", 
                content.name + " downloaded successfully!");
        }
        
        // Refresh UI
        CreateContentListUI();
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"content_id", content.id},
                {"content_name", content.name},
                {"size", content.size}
            };
            AnalyticsManager.Instance.SendEvent("content_downloaded", parameters);
        }
    }
    
    public void InstallContent(ContentPackage content)
    {
        if (!enableContentManager) return;
        
        if (!content.isDownloaded)
        {
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowError("Install Error", 
                    "Please download " + content.name + " first");
            }
            return;
        }
        
        if (content.isInstalled)
        {
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowInfo("Content", 
                    content.name + " is already installed");
            }
            return;
        }
        
        // In a real implementation, this would extract and install the content
        // For now, we'll simulate the installation
        StartCoroutine(SimulateInstallation(content));
    }
    
    System.Collections.IEnumerator SimulateInstallation(ContentPackage content)
    {
        if (statusText != null)
        {
            statusText.text = "Installing " + content.name + "...";
        }
        
        // Simulate installation time
        float installProgress = 0f;
        while (installProgress < 1f)
        {
            installProgress += 0.05f;
            
            if (downloadProgressSlider != null)
            {
                downloadProgressSlider.value = installProgress;
            }
            
            yield return new WaitForSeconds(0.1f);
        }
        
        // Mark as installed
        content.isInstalled = true;
        installedContent.Add(content);
        availableContent.Remove(content);
        
        if (statusText != null)
        {
            statusText.text = "Installation complete: " + content.name;
        }
        
        if (downloadProgressSlider != null)
        {
            downloadProgressSlider.value = 1f;
        }
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Installation Complete", 
                content.name + " installed successfully!");
        }
        
        // Refresh UI
        CreateContentListUI();
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.SendEvent("content_installed", new Dictionary<string, object>
            {
                {"content_id", content.id},
                {"content_name", content.name}
            });
        }
    }
    
    public void UninstallContent(ContentPackage content)
    {
        if (!enableContentManager) return;
        
        if (!content.isInstalled)
        {
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowError("Uninstall Error", 
                    content.name + " is not installed");
            }
            return;
        }
        
        // In a real implementation, this would remove the content files
        // For now, we'll simulate the uninstallation
        content.isInstalled = false;
        content.isDownloaded = false;
        installedContent.Remove(content);
        availableContent.Add(content);
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowInfo("Uninstall Complete", 
                content.name + " uninstalled successfully");
        }
        
        // Refresh UI
        CreateContentListUI();
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.SendEvent("content_uninstalled", new Dictionary<string, object>
            {
                {"content_id", content.id},
                {"content_name", content.name}
            });
        }
    }
    
    public void PurchaseContent(ContentPackage content)
    {
        if (!enableContentManager) return;
        
        // In a real implementation, this would connect to a payment system
        // For now, we'll simulate the purchase
        
        if (EconomyManager.Instance != null && 
            EconomyManager.Instance.HasCurrency(EconomyManager.CurrencyType.Gems, (int)(content.price * 100)))
        {
            if (EconomyManager.Instance.SpendCurrency(EconomyManager.CurrencyType.Gems, (int)(content.price * 100)))
            {
                // Grant content
                content.isDownloaded = true;
                
                if (NotificationManager.Instance != null)
                {
                    NotificationManager.Instance.ShowSuccess("Purchase Complete", 
                        content.name + " purchased successfully!");
                }
                
                // Refresh UI
                CreateContentListUI();
                
                // Send analytics
                if (AnalyticsManager.Instance != null)
                {
                    AnalyticsManager.Instance.SendEvent("content_purchased", new Dictionary<string, object>
                    {
                        {"content_id", content.id},
                        {"content_name", content.name},
                        {"price", content.price}
                    });
                }
            }
        }
        else
        {
            // Not enough gems
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowError("Purchase Failed", 
                    "Not enough gems to purchase " + content.name);
            }
        }
    }
    
    public void ShowContentPanel()
    {
        if (contentPanel != null)
        {
            contentPanel.SetActive(true);
            CreateContentListUI();
        }
    }
    
    public void HideContentPanel()
    {
        if (contentPanel != null)
        {
            contentPanel.SetActive(false);
        }
    }
    
    // Getter methods
    public List<ContentPackage> GetAvailableContent()
    {
        return new List<ContentPackage>(availableContent);
    }
    
    public List<ContentPackage> GetInstalledContent()
    {
        return new List<ContentPackage>(installedContent);
    }
    
    public ContentPackage GetContentById(string id)
    {
        ContentPackage content = availableContent.Find(c => c.id == id);
        if (content == null)
        {
            content = installedContent.Find(c => c.id == id);
        }
        return content;
    }
    
    public bool IsContentInstalled(string contentId)
    {
        return installedContent.Exists(c => c.id == contentId);
    }
    
    public bool IsContentManagerEnabled()
    {
        return enableContentManager;
    }
    
    public void SetContentManagerEnabled(bool enabled)
    {
        enableContentManager = enabled;
    }
}