using UnityEngine;
using UnityEngine.UI;

public class ContentItemUI : MonoBehaviour
{
    [Header("UI Elements")]
    public Text contentNameText;
    public Text contentDescriptionText;
    public Text contentTypeText;
    public Text contentPriceText;
    public Text contentVersionText;
    public Text contentSizeText;
    public Image contentIcon;
    public Button downloadButton;
    public Button installButton;
    public Button uninstallButton;
    public Button purchaseButton;
    public Button playButton;
    public GameObject downloadedIndicator;
    public GameObject installedIndicator;
    public GameObject requiredIndicator;
    public Slider progressSlider;
    public Text progressText;
    
    private ContentPackage contentData;
    
    void Start()
    {
        // Set up button listeners
        if (downloadButton != null)
        {
            downloadButton.onClick.AddListener(OnDownloadButtonClicked);
        }
        
        if (installButton != null)
        {
            installButton.onClick.AddListener(OnInstallButtonClicked);
        }
        
        if (uninstallButton != null)
        {
            uninstallButton.onClick.AddListener(OnUninstallButtonClicked);
        }
        
        if (purchaseButton != null)
        {
            purchaseButton.onClick.AddListener(OnPurchaseButtonClicked);
        }
        
        if (playButton != null)
        {
            playButton.onClick.AddListener(OnPlayButtonClicked);
        }
    }
    
    public void Initialize(ContentPackage content)
    {
        contentData = content;
        UpdateUI();
    }
    
    void UpdateUI()
    {
        if (contentData == null) return;
        
        // Update content name
        if (contentNameText != null)
        {
            contentNameText.text = contentData.name;
        }
        
        // Update content description
        if (contentDescriptionText != null)
        {
            contentDescriptionText.text = contentData.description;
        }
        
        // Update content type
        if (contentTypeText != null)
        {
            contentTypeText.text = contentData.type.ToString();
        }
        
        // Update content price
        if (contentPriceText != null)
        {
            if (contentData.price <= 0)
            {
                contentPriceText.text = "Free";
                contentPriceText.color = Color.green;
            }
            else
            {
                contentPriceText.text = "$" + contentData.price.ToString("F2");
                contentPriceText.color = Color.white;
            }
        }
        
        // Update content version
        if (contentVersionText != null)
        {
            contentVersionText.text = "v" + contentData.version;
        }
        
        // Update content size
        if (contentSizeText != null)
        {
            contentSizeText.text = FormatBytes(contentData.size);
        }
        
        // Update indicators
        if (downloadedIndicator != null)
        {
            downloadedIndicator.SetActive(contentData.isDownloaded);
        }
        
        if (installedIndicator != null)
        {
            installedIndicator.SetActive(contentData.isInstalled);
        }
        
        if (requiredIndicator != null)
        {
            requiredIndicator.SetActive(contentData.isRequired);
        }
        
        // Update button states
        UpdateButtonStates();
    }
    
    void UpdateButtonStates()
    {
        // Download button
        if (downloadButton != null)
        {
            downloadButton.gameObject.SetActive(!contentData.isDownloaded && !contentData.isInstalled);
            downloadButton.interactable = !contentData.isDownloaded && !contentData.isInstalled;
        }
        
        // Install button
        if (installButton != null)
        {
            installButton.gameObject.SetActive(contentData.isDownloaded && !contentData.isInstalled);
            installButton.interactable = contentData.isDownloaded && !contentData.isInstalled;
        }
        
        // Uninstall button
        if (uninstallButton != null)
        {
            uninstallButton.gameObject.SetActive(contentData.isInstalled && !contentData.isRequired);
            uninstallButton.interactable = contentData.isInstalled && !contentData.isRequired;
        }
        
        // Purchase button
        if (purchaseButton != null)
        {
            purchaseButton.gameObject.SetActive(contentData.price > 0 && !contentData.isDownloaded);
            purchaseButton.interactable = contentData.price > 0 && !contentData.isDownloaded;
        }
        
        // Play button
        if (playButton != null)
        {
            playButton.gameObject.SetActive(contentData.isInstalled);
            playButton.interactable = contentData.isInstalled;
        }
    }
    
    void OnDownloadButtonClicked()
    {
        if (contentData == null) return;
        
        if (ContentManager.Instance != null)
        {
            ContentManager.Instance.DownloadContent(contentData);
        }
    }
    
    void OnInstallButtonClicked()
    {
        if (contentData == null) return;
        
        if (ContentManager.Instance != null)
        {
            ContentManager.Instance.InstallContent(contentData);
        }
    }
    
    void OnUninstallButtonClicked()
    {
        if (contentData == null) return;
        
        if (ContentManager.Instance != null)
        {
            ContentManager.Instance.UninstallContent(contentData);
        }
    }
    
    void OnPurchaseButtonClicked()
    {
        if (contentData == null) return;
        
        if (ContentManager.Instance != null)
        {
            ContentManager.Instance.PurchaseContent(contentData);
        }
    }
    
    void OnPlayButtonClicked()
    {
        if (contentData == null) return;
        
        // In a real implementation, this would launch content-specific gameplay
        Debug.Log("Playing content: " + contentData.name);
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Content", 
                "Launching " + contentData.name + "...");
        }
    }
    
    string FormatBytes(long bytes)
    {
        string[] suffixes = { "B", "KB", "MB", "GB", "TB" };
        int counter = 0;
        decimal number = (decimal)bytes;
        while (Math.Round(number / 1024) >= 1)
        {
            number = number / 1024;
            counter++;
        }
        return string.Format("{0:n1}{1}", number, suffixes[counter]);
    }
    
    // Animation methods
    public void AnimateDownload()
    {
        // Add animation during download
        if (progressSlider != null)
        {
            // Could add visual effects here
        }
    }
    
    public void AnimateInstall()
    {
        // Add animation during installation
        if (progressSlider != null)
        {
            // Could add visual effects here
        }
    }
    
    public void HighlightContent()
    {
        // Add visual highlight for featured content
        // Could add animation or effect here
    }
}