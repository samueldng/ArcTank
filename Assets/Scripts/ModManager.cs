using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

[System.Serializable]
public class ModInfo
{
    public string modId;
    public string name;
    public string description;
    public string author;
    public string version;
    public System.DateTime releaseDate;
    public long size;
    public string filePath;
    public bool isEnabled;
    public List<string> dependencies;
    public List<ModAsset> assets;
    public ModType type;
    
    public enum ModType
    {
        Skin,
        Weapon,
        Map,
        Sound,
        Script,
        Plugin,
        Other
    }
}

[System.Serializable]
public class ModAsset
{
    public string assetPath;
    public string assetType;
    public string originalAssetPath;
    public bool isOverride;
}

public class ModManager : MonoBehaviour
{
    [Header("Mod Settings")]
    public bool enableMods = true;
    public bool autoLoadMods = true;
    public string modsFolder = "Mods";
    public int maxMods = 50;
    public bool verifyModIntegrity = true;
    
    [Header("UI References")]
    public GameObject modManagerPanel;
    public Transform modListContainer;
    public GameObject modItemPrefab;
    public UnityEngine.UI.Button refreshButton;
    public UnityEngine.UI.Button installModButton;
    public UnityEngine.UI.Text statusText;
    
    private List<ModInfo> installedMods = new List<ModInfo>();
    private List<ModInfo> activeMods = new List<ModInfo>();
    private string modsPath;
    
    public static ModManager Instance;
    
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
        modsPath = Path.Combine(Application.persistentDataPath, modsFolder);
        
        if (autoLoadMods)
        {
            LoadInstalledMods();
        }
        
        SetupUI();
    }
    
    void SetupUI()
    {
        if (refreshButton != null)
        {
            refreshButton.onClick.AddListener(RefreshModList);
        }
        
        if (installModButton != null)
        {
            installModButton.onClick.AddListener(InstallModFromFile);
        }
    }
    
    public void LoadInstalledMods()
    {
        if (!enableMods) return;
        
        // Create mods folder if it doesn't exist
        if (!Directory.Exists(modsPath))
        {
            Directory.CreateDirectory(modsPath);
        }
        
        // Clear existing lists
        installedMods.Clear();
        activeMods.Clear();
        
        // Load all mod files
        string[] modFiles = Directory.GetFiles(modsPath, "*.zip");
        foreach (string modFile in modFiles)
        {
            try
            {
                ModInfo mod = LoadModInfo(modFile);
                if (mod != null)
                {
                    installedMods.Add(mod);
                    
                    if (mod.isEnabled)
                    {
                        activeMods.Add(mod);
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError("Failed to load mod: " + modFile + " - " + e.Message);
            }
        }
        
        // Sort by name
        installedMods.Sort((a, b) => a.name.CompareTo(b.name));
        activeMods.Sort((a, b) => a.name.CompareTo(b.name));
        
        Debug.Log("Loaded " + installedMods.Count + " mods");
        
        // Create UI
        CreateModListUI();
    }
    
    ModInfo LoadModInfo(string modFilePath)
    {
        // In a real implementation, this would read mod info from the zip file
        // For now, we'll create sample mod info
        string fileName = Path.GetFileNameWithoutExtension(modFilePath);
        
        ModInfo mod = new ModInfo
        {
            modId = "mod_" + fileName.ToLower().Replace(" ", "_"),
            name = fileName,
            description = "User-created mod content",
            author = "Unknown Author",
            version = "1.0.0",
            releaseDate = File.GetCreationTime(modFilePath),
            size = new FileInfo(modFilePath).Length,
            filePath = modFilePath,
            isEnabled = PlayerPrefs.GetInt("Mod_" + fileName + "_Enabled", 0) == 1,
            dependencies = new List<string>(),
            assets = new List<ModAsset>(),
            type = ModInfo.ModType.Other
        };
        
        return mod;
    }
    
    void CreateModListUI()
    {
        if (modListContainer == null || modItemPrefab == null) return;
        
        // Clear existing items
        foreach (Transform child in modListContainer)
        {
            Destroy(child.gameObject);
        }
        
        // Create UI for each mod
        foreach (ModInfo mod in installedMods)
        {
            GameObject modObject = Instantiate(modItemPrefab, modListContainer);
            ModItemUI modUI = modObject.GetComponent<ModItemUI>();
            
            if (modUI != null)
            {
                modUI.Initialize(mod);
            }
        }
    }
    
    public void RefreshModList()
    {
        LoadInstalledMods();
        
        if (statusText != null)
        {
            statusText.text = "Mod list refreshed. Found " + installedMods.Count + " mods.";
        }
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowInfo("Mods", 
                "Mod list refreshed. Found " + installedMods.Count + " mods.");
        }
    }
    
    public void InstallModFromFile()
    {
        if (!enableMods) return;
        
        // In a real implementation, this would open a file dialog
        // For now, we'll simulate installing a mod
        SimulateModInstallation();
    }
    
    void SimulateModInstallation()
    {
        // Create a sample mod file
        string sampleModName = "SampleMod_" + System.DateTime.Now.ToString("yyyyMMddHHmmss");
        string sampleModPath = Path.Combine(modsPath, sampleModName + ".zip");
        
        // Create an empty zip file for demo purposes
        try
        {
            using (FileStream fs = File.Create(sampleModPath))
            {
                // Create a minimal zip structure
                byte[] zipHeader = { 0x50, 0x4B, 0x05, 0x06, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
                fs.Write(zipHeader, 0, zipHeader.Length);
            }
            
            // Load the new mod
            ModInfo newMod = LoadModInfo(sampleModPath);
            if (newMod != null)
            {
                installedMods.Add(newMod);
                CreateModListUI();
                
                if (NotificationManager.Instance != null)
                {
                    NotificationManager.Instance.ShowSuccess("Mod Installed", 
                        "Sample mod installed successfully!");
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to create sample mod: " + e.Message);
            
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowError("Mod Installation", 
                    "Failed to install sample mod.");
            }
        }
    }
    
    public void EnableMod(ModInfo mod)
    {
        if (!enableMods) return;
        
        mod.isEnabled = true;
        PlayerPrefs.SetInt("Mod_" + Path.GetFileNameWithoutExtension(mod.filePath) + "_Enabled", 1);
        PlayerPrefs.Save();
        
        if (!activeMods.Contains(mod))
        {
            activeMods.Add(mod);
        }
        
        // Apply mod
        ApplyMod(mod);
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Mod Enabled", 
                mod.name + " has been enabled.");
        }
    }
    
    public void DisableMod(ModInfo mod)
    {
        if (!enableMods) return;
        
        mod.isEnabled = false;
        PlayerPrefs.SetInt("Mod_" + Path.GetFileNameWithoutExtension(mod.filePath) + "_Enabled", 0);
        PlayerPrefs.Save();
        
        activeMods.Remove(mod);
        
        // Remove mod
        RemoveMod(mod);
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowInfo("Mod Disabled", 
                mod.name + " has been disabled.");
        }
    }
    
    public void UninstallMod(ModInfo mod)
    {
        if (!enableMods) return;
        
        // Remove from lists
        installedMods.Remove(mod);
        activeMods.Remove(mod);
        
        // Delete mod file
        if (File.Exists(mod.filePath))
        {
            try
            {
                File.Delete(mod.filePath);
            }
            catch (System.Exception e)
            {
                Debug.LogError("Failed to delete mod file: " + e.Message);
            }
        }
        
        // Remove from PlayerPrefs
        PlayerPrefs.DeleteKey("Mod_" + Path.GetFileNameWithoutExtension(mod.filePath) + "_Enabled");
        PlayerPrefs.Save();
        
        // Refresh UI
        CreateModListUI();
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowInfo("Mod Uninstalled", 
                mod.name + " has been uninstalled.");
        }
    }
    
    void ApplyMod(ModInfo mod)
    {
        // In a real implementation, this would apply the mod assets
        // For now, we'll just log it
        Debug.Log("Applying mod: " + mod.name);
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"mod_id", mod.modId},
                {"mod_name", mod.name},
                {"mod_type", mod.type.ToString()}
            };
            AnalyticsManager.Instance.SendEvent("mod_enabled", parameters);
        }
    }
    
    void RemoveMod(ModInfo mod)
    {
        // In a real implementation, this would remove the mod assets
        // For now, we'll just log it
        Debug.Log("Removing mod: " + mod.name);
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"mod_id", mod.modId},
                {"mod_name", mod.name},
                {"mod_type", mod.type.ToString()}
            };
            AnalyticsManager.Instance.SendEvent("mod_disabled", parameters);
        }
    }
    
    public void ShowModManagerPanel()
    {
        if (modManagerPanel != null)
        {
            modManagerPanel.SetActive(true);
            CreateModListUI();
        }
    }
    
    public void HideModManagerPanel()
    {
        if (modManagerPanel != null)
        {
            modManagerPanel.SetActive(false);
        }
    }
    
    // Getter methods
    public List<ModInfo> GetInstalledMods()
    {
        return new List<ModInfo>(installedMods);
    }
    
    public List<ModInfo> GetActiveMods()
    {
        return new List<ModInfo>(activeMods);
    }
    
    public ModInfo GetModById(string modId)
    {
        return installedMods.Find(m => m.modId == modId);
    }
    
    public bool IsModActive(string modId)
    {
        return activeMods.Exists(m => m.modId == modId);
    }
    
    public bool AreModsEnabled()
    {
        return enableMods;
    }
    
    public void SetModsEnabled(bool enabled)
    {
        enableMods = enabled;
    }
}