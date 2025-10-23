using UnityEngine;
using UnityEngine.UI;
using System.IO;

public class ModItemUI : MonoBehaviour
{
    [Header("UI Elements")]
    public Text modNameText;
    public Text modAuthorText;
    public Text modVersionText;
    public Text modDescriptionText;
    public Text modSizeText;
    public Text modTypeText;
    public Text modStatusText;
    public Image modIcon;
    public Toggle enableToggle;
    public Button uninstallButton;
    public Button infoButton;
    public GameObject enabledIndicator;
    public GameObject disabledIndicator;
    
    private ModInfo modData;
    
    void Start()
    {
        // Set up button listeners
        if (enableToggle != null)
        {
            enableToggle.onValueChanged.AddListener(OnEnableToggleChanged);
        }
        
        if (uninstallButton != null)
        {
            uninstallButton.onClick.AddListener(OnUninstallButtonClicked);
        }
        
        if (infoButton != null)
        {
            infoButton.onClick.AddListener(OnInfoButtonClicked);
        }
    }
    
    public void Initialize(ModInfo mod)
    {
        modData = mod;
        UpdateUI();
    }
    
    void UpdateUI()
    {
        if (modData == null) return;
        
        // Update mod name
        if (modNameText != null)
        {
            modNameText.text = modData.name;
        }
        
        // Update mod author
        if (modAuthorText != null)
        {
            modAuthorText.text = "by " + modData.author;
        }
        
        // Update mod version
        if (modVersionText != null)
        {
            modVersionText.text = "v" + modData.version;
        }
        
        // Update mod description
        if (modDescriptionText != null)
        {
            modDescriptionText.text = modData.description;
        }
        
        // Update mod size
        if (modSizeText != null)
        {
            modSizeText.text = FormatBytes(modData.size);
        }
        
        // Update mod type
        if (modTypeText != null)
        {
            modTypeText.text = modData.type.ToString();
        }
        
        // Update mod status
        if (modStatusText != null)
        {
            modStatusText.text = modData.isEnabled ? "Enabled" : "Disabled";
            modStatusText.color = modData.isEnabled ? Color.green : Color.red;
        }
        
        // Update enable toggle
        if (enableToggle != null)
        {
            enableToggle.isOn = modData.isEnabled;
        }
        
        // Update indicators
        if (enabledIndicator != null)
        {
            enabledIndicator.SetActive(modData.isEnabled);
        }
        
        if (disabledIndicator != null)
        {
            disabledIndicator.SetActive(!modData.isEnabled);
        }
    }
    
    void OnEnableToggleChanged(bool enabled)
    {
        if (modData == null) return;
        
        if (enabled)
        {
            if (ModManager.Instance != null)
            {
                ModManager.Instance.EnableMod(modData);
            }
        }
        else
        {
            if (ModManager.Instance != null)
            {
                ModManager.Instance.DisableMod(modData);
            }
        }
        
        UpdateUI();
    }
    
    void OnUninstallButtonClicked()
    {
        if (modData == null) return;
        
        // Confirm uninstallation
        if (NotificationManager.Instance != null)
        {
            // In a real implementation, you might want to show a confirmation dialog
            if (ModManager.Instance != null)
            {
                ModManager.Instance.UninstallMod(modData);
            }
        }
    }
    
    void OnInfoButtonClicked()
    {
        if (modData == null) return;
        
        // Show mod details
        if (NotificationManager.Instance != null)
        {
            string infoText = $"Mod: {modData.name}\n" +
                            $"Author: {modData.author}\n" +
                            $"Version: {modData.version}\n" +
                            $"Released: {modData.releaseDate.ToString("yyyy-MM-dd")}\n" +
                            $"Size: {FormatBytes(modData.size)}\n" +
                            $"Type: {modData.type}\n" +
                            $"File: {Path.GetFileName(modData.filePath)}\n" +
                            $"Description: {modData.description}";
            
            NotificationManager.Instance.ShowNotification("Mod Info", infoText, 
                Notification.NotificationType.Info);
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
    public void AnimateSelection()
    {
        // Add animation when mod is selected
        // Could add visual effects here
    }
    
    public void HighlightMod()
    {
        // Add visual highlight for featured mods
        // Could add animation or effect here
    }
}