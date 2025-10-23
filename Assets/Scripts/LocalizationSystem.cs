using UnityEngine;
using System.Collections.Generic;
using System.IO;

[System.Serializable]
public class LanguagePack
{
    public string languageCode;
    public string languageName;
    public Dictionary<string, string> translations;
    public bool isRTL; // Right-to-left language
    
    public LanguagePack(string code, string name)
    {
        languageCode = code;
        languageName = name;
        translations = new Dictionary<string, string>();
        isRTL = false;
    }
}

public class LocalizationSystem : MonoBehaviour
{
    [Header("Localization Settings")]
    public bool enableLocalization = true;
    public string defaultLanguage = "en";
    public string currentLanguage = "en";
    public bool autoDetectSystemLanguage = true;
    public bool saveLanguagePreference = true;
    
    [Header("Language Packs")]
    public List<LanguagePack> languagePacks;
    
    [Header("UI References")]
    public UnityEngine.UI.Dropdown languageDropdown;
    
    private Dictionary<string, string> currentTranslations = new Dictionary<string, string>();
    private string languagePrefsKey = "Localization_Language";
    
    public static LocalizationSystem Instance;
    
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
        InitializeLanguages();
        LoadLanguagePreference();
        SetLanguage(currentLanguage);
        SetupUI();
    }
    
    void InitializeLanguages()
    {
        // Create default language packs
        CreateDefaultLanguagePacks();
        
        // Load custom language packs from files
        LoadCustomLanguagePacks();
    }
    
    void CreateDefaultLanguagePacks()
    {
        // English
        LanguagePack english = new LanguagePack("en", "English");
        AddDefaultTranslations(english);
        languagePacks.Add(english);
        
        // Portuguese (Brazil)
        LanguagePack portuguese = new LanguagePack("pt-BR", "Português (Brasil)");
        AddPortugueseTranslations(portuguese);
        languagePacks.Add(portuguese);
        
        // Spanish
        LanguagePack spanish = new LanguagePack("es", "Español");
        AddSpanishTranslations(spanish);
        languagePacks.Add(spanish);
        
        // French
        LanguagePack french = new LanguagePack("fr", "Français");
        AddFrenchTranslations(french);
        languagePacks.Add(french);
        
        // German
        LanguagePack german = new LanguagePack("de", "Deutsch");
        AddGermanTranslations(german);
        languagePacks.Add(german);
    }
    
    void AddDefaultTranslations(LanguagePack language)
    {
        language.translations["main_menu_play"] = "Play";
        language.translations["main_menu_settings"] = "Settings";
        language.translations["main_menu_quit"] = "Quit";
        language.translations["main_menu_store"] = "Store";
        language.translations["main_menu_inventory"] = "Inventory";
        language.translations["battle_ui_end_turn"] = "End Turn";
        language.translations["battle_ui_pause"] = "Pause";
        language.translations["battle_ui_wind"] = "Wind";
        language.translations["battle_ui_power"] = "Power";
        language.translations["battle_ui_angle"] = "Angle";
        language.translations["inventory_title"] = "Inventory";
        language.translations["store_title"] = "Store";
        language.translations["settings_title"] = "Settings";
        language.translations["settings_audio"] = "Audio";
        language.translations["settings_graphics"] = "Graphics";
        language.translations["settings_controls"] = "Controls";
        language.translations["settings_language"] = "Language";
        language.translations["settings_music"] = "Music";
        language.translations["settings_sfx"] = "Sound Effects";
        language.translations["settings_resolution"] = "Resolution";
        language.translations["settings_fullscreen"] = "Fullscreen";
        language.translations["settings_quality"] = "Quality";
        language.translations["game_win"] = "Victory!";
        language.translations["game_lose"] = "Defeat!";
        language.translations["game_draw"] = "Draw!";
        language.translations["game_pause"] = "Game Paused";
        language.translations["game_quit"] = "Quit Game?";
        language.translations["yes"] = "Yes";
        language.translations["no"] = "No";
        language.translations["ok"] = "OK";
        language.translations["cancel"] = "Cancel";
        language.translations["confirm"] = "Confirm";
        language.translations["loading"] = "Loading...";
        language.translations["connecting"] = "Connecting...";
        language.translations["error"] = "Error";
        language.translations["warning"] = "Warning";
        language.translations["success"] = "Success";
        language.translations["notification"] = "Notification";
    }
    
    void AddPortugueseTranslations(LanguagePack language)
    {
        language.translations["main_menu_play"] = "Jogar";
        language.translations["main_menu_settings"] = "Configurações";
        language.translations["main_menu_quit"] = "Sair";
        language.translations["main_menu_store"] = "Loja";
        language.translations["main_menu_inventory"] = "Inventário";
        language.translations["battle_ui_end_turn"] = "Terminar Turno";
        language.translations["battle_ui_pause"] = "Pausar";
        language.translations["battle_ui_wind"] = "Vento";
        language.translations["battle_ui_power"] = "Força";
        language.translations["battle_ui_angle"] = "Ângulo";
        language.translations["inventory_title"] = "Inventário";
        language.translations["store_title"] = "Loja";
        language.translations["settings_title"] = "Configurações";
        language.translations["settings_audio"] = "Áudio";
        language.translations["settings_graphics"] = "Gráficos";
        language.translations["settings_controls"] = "Controles";
        language.translations["settings_language"] = "Idioma";
        language.translations["settings_music"] = "Música";
        language.translations["settings_sfx"] = "Efeitos Sonoros";
        language.translations["settings_resolution"] = "Resolução";
        language.translations["settings_fullscreen"] = "Tela Cheia";
        language.translations["settings_quality"] = "Qualidade";
        language.translations["game_win"] = "Vitória!";
        language.translations["game_lose"] = "Derrota!";
        language.translations["game_draw"] = "Empate!";
        language.translations["game_pause"] = "Jogo Pausado";
        language.translations["game_quit"] = "Sair do Jogo?";
        language.translations["yes"] = "Sim";
        language.translations["no"] = "Não";
        language.translations["ok"] = "OK";
        language.translations["cancel"] = "Cancelar";
        language.translations["confirm"] = "Confirmar";
        language.translations["loading"] = "Carregando...";
        language.translations["connecting"] = "Conectando...";
        language.translations["error"] = "Erro";
        language.translations["warning"] = "Aviso";
        language.translations["success"] = "Sucesso";
        language.translations["notification"] = "Notificação";
    }
    
    void AddSpanishTranslations(LanguagePack language)
    {
        language.translations["main_menu_play"] = "Jugar";
        language.translations["main_menu_settings"] = "Configuración";
        language.translations["main_menu_quit"] = "Salir";
        language.translations["main_menu_store"] = "Tienda";
        language.translations["main_menu_inventory"] = "Inventario";
        language.translations["battle_ui_end_turn"] = "Terminar Turno";
        language.translations["battle_ui_pause"] = "Pausa";
        language.translations["battle_ui_wind"] = "Viento";
        language.translations["battle_ui_power"] = "Potencia";
        language.translations["battle_ui_angle"] = "Ángulo";
        language.translations["inventory_title"] = "Inventario";
        language.translations["store_title"] = "Tienda";
        language.translations["settings_title"] = "Configuración";
        language.translations["settings_audio"] = "Audio";
        language.translations["settings_graphics"] = "Gráficos";
        language.translations["settings_controls"] = "Controles";
        language.translations["settings_language"] = "Idioma";
        language.translations["settings_music"] = "Música";
        language.translations["settings_sfx"] = "Efectos de Sonido";
        language.translations["settings_resolution"] = "Resolución";
        language.translations["settings_fullscreen"] = "Pantalla Completa";
        language.translations["settings_quality"] = "Calidad";
        language.translations["game_win"] = "¡Victoria!";
        language.translations["game_lose"] = "¡Derrota!";
        language.translations["game_draw"] = "¡Empate!";
        language.translations["game_pause"] = "Juego en Pausa";
        language.translations["game_quit"] = "¿Salir del Juego?";
        language.translations["yes"] = "Sí";
        language.translations["no"] = "No";
        language.translations["ok"] = "OK";
        language.translations["cancel"] = "Cancelar";
        language.translations["confirm"] = "Confirmar";
        language.translations["loading"] = "Cargando...";
        language.translations["connecting"] = "Conectando...";
        language.translations["error"] = "Error";
        language.translations["warning"] = "Advertencia";
        language.translations["success"] = "Éxito";
        language.translations["notification"] = "Notificación";
    }
    
    void AddFrenchTranslations(LanguagePack language)
    {
        language.translations["main_menu_play"] = "Jouer";
        language.translations["main_menu_settings"] = "Paramètres";
        language.translations["main_menu_quit"] = "Quitter";
        language.translations["main_menu_store"] = "Magasin";
        language.translations["main_menu_inventory"] = "Inventaire";
        language.translations["battle_ui_end_turn"] = "Fin du Tour";
        language.translations["battle_ui_pause"] = "Pause";
        language.translations["battle_ui_wind"] = "Vent";
        language.translations["battle_ui_power"] = "Puissance";
        language.translations["battle_ui_angle"] = "Angle";
        language.translations["inventory_title"] = "Inventaire";
        language.translations["store_title"] = "Magasin";
        language.translations["settings_title"] = "Paramètres";
        language.translations["settings_audio"] = "Audio";
        language.translations["settings_graphics"] = "Graphismes";
        language.translations["settings_controls"] = "Contrôles";
        language.translations["settings_language"] = "Langue";
        language.translations["settings_music"] = "Musique";
        language.translations["settings_sfx"] = "Effets Sonores";
        language.translations["settings_resolution"] = "Résolution";
        language.translations["settings_fullscreen"] = "Plein Écran";
        language.translations["settings_quality"] = "Qualité";
        language.translations["game_win"] = "Victoire!";
        language.translations["game_lose"] = "Défaite!";
        language.translations["game_draw"] = "Match Nul!";
        language.translations["game_pause"] = "Jeu en Pause";
        language.translations["game_quit"] = "Quitter le Jeu?";
        language.translations["yes"] = "Oui";
        language.translations["no"] = "Non";
        language.translations["ok"] = "OK";
        language.translations["cancel"] = "Annuler";
        language.translations["confirm"] = "Confirmer";
        language.translations["loading"] = "Chargement...";
        language.translations["connecting"] = "Connexion...";
        language.translations["error"] = "Erreur";
        language.translations["warning"] = "Avertissement";
        language.translations["success"] = "Succès";
        language.translations["notification"] = "Notification";
    }
    
    void AddGermanTranslations(LanguagePack language)
    {
        language.translations["main_menu_play"] = "Spielen";
        language.translations["main_menu_settings"] = "Einstellungen";
        language.translations["main_menu_quit"] = "Beenden";
        language.translations["main_menu_store"] = "Shop";
        language.translations["main_menu_inventory"] = "Inventar";
        language.translations["battle_ui_end_turn"] = "Zug Beenden";
        language.translations["battle_ui_pause"] = "Pause";
        language.translations["battle_ui_wind"] = "Wind";
        language.translations["battle_ui_power"] = "Kraft";
        language.translations["battle_ui_angle"] = "Winkel";
        language.translations["inventory_title"] = "Inventar";
        language.translations["store_title"] = "Shop";
        language.translations["settings_title"] = "Einstellungen";
        language.translations["settings_audio"] = "Audio";
        language.translations["settings_graphics"] = "Grafik";
        language.translations["settings_controls"] = "Steuerung";
        language.translations["settings_language"] = "Sprache";
        language.translations["settings_music"] = "Musik";
        language.translations["settings_sfx"] = "Soundeffekte";
        language.translations["settings_resolution"] = "Auflösung";
        language.translations["settings_fullscreen"] = "Vollbild";
        language.translations["settings_quality"] = "Qualität";
        language.translations["game_win"] = "Sieg!";
        language.translations["game_lose"] = "Niederlage!";
        language.translations["game_draw"] = "Unentschieden!";
        language.translations["game_pause"] = "Spiel Pausiert";
        language.translations["game_quit"] = "Spiel Beenden?";
        language.translations["yes"] = "Ja";
        language.translations["no"] = "Nein";
        language.translations["ok"] = "OK";
        language.translations["cancel"] = "Abbrechen";
        language.translations["confirm"] = "Bestätigen";
        language.translations["loading"] = "Laden...";
        language.translations["connecting"] = "Verbinden...";
        language.translations["error"] = "Fehler";
        language.translations["warning"] = "Warnung";
        language.translations["success"] = "Erfolg";
        language.translations["notification"] = "Benachrichtigung";
    }
    
    void LoadCustomLanguagePacks()
    {
        // In a real implementation, this would load custom language packs from files
        // For example, from JSON files in a Languages folder
        string languagesPath = Path.Combine(Application.streamingAssetsPath, "Languages");
        if (Directory.Exists(languagesPath))
        {
            string[] jsonFiles = Directory.GetFiles(languagesPath, "*.json");
            foreach (string jsonFile in jsonFiles)
            {
                try
                {
                    string jsonContent = File.ReadAllText(jsonFile);
                    // Parse JSON and add to language packs
                    // This would require a JSON parsing library
                }
                catch (System.Exception e)
                {
                    Debug.LogError("Failed to load language pack: " + jsonFile + " - " + e.Message);
                }
            }
        }
    }
    
    void LoadLanguagePreference()
    {
        if (saveLanguagePreference)
        {
            string savedLanguage = PlayerPrefs.GetString(languagePrefsKey, "");
            if (!string.IsNullOrEmpty(savedLanguage))
            {
                currentLanguage = savedLanguage;
            }
            else if (autoDetectSystemLanguage)
            {
                currentLanguage = GetSystemLanguage();
            }
        }
        else if (autoDetectSystemLanguage)
        {
            currentLanguage = GetSystemLanguage();
        }
    }
    
    string GetSystemLanguage()
    {
        string systemLanguage = Application.systemLanguage.ToString().ToLower();
        
        // Map Unity language codes to our language codes
        switch (systemLanguage)
        {
            case "portuguese":
                return "pt-BR";
            case "spanish":
                return "es";
            case "french":
                return "fr";
            case "german":
                return "de";
            default:
                return defaultLanguage;
        }
    }
    
    public void SetLanguage(string languageCode)
    {
        if (!enableLocalization) return;
        
        LanguagePack languagePack = languagePacks.Find(lp => lp.languageCode == languageCode);
        if (languagePack != null)
        {
            currentLanguage = languageCode;
            currentTranslations = languagePack.translations;
            
            if (saveLanguagePreference)
            {
                PlayerPrefs.SetString(languagePrefsKey, languageCode);
                PlayerPrefs.Save();
            }
            
            // Notify UI system to update text
            UpdateLocalizedText();
            
            Debug.Log("Language set to: " + languagePack.languageName);
        }
        else
        {
            Debug.LogWarning("Language not found: " + languageCode);
        }
    }
    
    void UpdateLocalizedText()
    {
        // Notify all registered UI elements to update their text
        // This would typically use an event system
        GameEvents.TriggerUIScreenChanged("LanguageChanged");
    }
    
    void SetupUI()
    {
        if (languageDropdown != null)
        {
            // Populate language dropdown
            List<string> languageNames = new List<string>();
            List<string> languageCodes = new List<string>();
            
            foreach (LanguagePack pack in languagePacks)
            {
                languageNames.Add(pack.languageName);
                languageCodes.Add(pack.languageCode);
            }
            
            languageDropdown.ClearOptions();
            languageDropdown.AddOptions(languageNames);
            
            // Set current selection
            int currentIndex = languageCodes.IndexOf(currentLanguage);
            if (currentIndex >= 0)
            {
                languageDropdown.value = currentIndex;
            }
            
            // Add listener
            languageDropdown.onValueChanged.AddListener(OnLanguageChanged);
        }
    }
    
    void OnLanguageChanged(int index)
    {
        if (languageDropdown == null) return;
        
        string selectedLanguage = "";
        for (int i = 0; i < languagePacks.Count; i++)
        {
            if (i == index)
            {
                selectedLanguage = languagePacks[i].languageCode;
                break;
            }
        }
        
        if (!string.IsNullOrEmpty(selectedLanguage))
        {
            SetLanguage(selectedLanguage);
        }
    }
    
    // Translation methods
    public string GetTranslation(string key)
    {
        if (!enableLocalization) return key;
        
        if (currentTranslations.ContainsKey(key))
        {
            return currentTranslations[key];
        }
        
        // Fallback to default language
        LanguagePack defaultPack = languagePacks.Find(lp => lp.languageCode == defaultLanguage);
        if (defaultPack != null && defaultPack.translations.ContainsKey(key))
        {
            return defaultPack.translations[key];
        }
        
        // Fallback to key
        return key;
    }
    
    public string GetTranslation(string key, params object[] args)
    {
        string translation = GetTranslation(key);
        try
        {
            return string.Format(translation, args);
        }
        catch
        {
            return translation;
        }
    }
    
    // Convenience methods for common translations
    public string MainMenuPlay() { return GetTranslation("main_menu_play"); }
    public string MainMenuSettings() { return GetTranslation("main_menu_settings"); }
    public string MainMenuQuit() { return GetTranslation("main_menu_quit"); }
    public string MainMenuStore() { return GetTranslation("main_menu_store"); }
    public string MainMenuInventory() { return GetTranslation("main_menu_inventory"); }
    public string BattleEndTurn() { return GetTranslation("battle_ui_end_turn"); }
    public string BattlePause() { return GetTranslation("battle_ui_pause"); }
    public string SettingsTitle() { return GetTranslation("settings_title"); }
    public string GameWin() { return GetTranslation("game_win"); }
    public string GameLose() { return GetTranslation("game_lose"); }
    public string GameDraw() { return GetTranslation("game_draw"); }
    public string Yes() { return GetTranslation("yes"); }
    public string No() { return GetTranslation("no"); }
    public string OK() { return GetTranslation("ok"); }
    public string Cancel() { return GetTranslation("cancel"); }
    
    // Getter methods
    public List<LanguagePack> GetAvailableLanguages()
    {
        return new List<LanguagePack>(languagePacks);
    }
    
    public string GetCurrentLanguage()
    {
        return currentLanguage;
    }
    
    public bool IsLocalizationEnabled()
    {
        return enableLocalization;
    }
    
    public void SetLocalizationEnabled(bool enabled)
    {
        enableLocalization = enabled;
    }
}