using UnityEngine;
using System.Collections.Generic;
using System.Globalization;

[System.Serializable]
public class Language
{
    public string languageCode;
    public string languageName;
    public Dictionary<string, string> translations;
    
    public Language(string code, string name)
    {
        languageCode = code;
        languageName = name;
        translations = new Dictionary<string, string>();
    }
}

public class LocalizationManager : MonoBehaviour
{
    [Header("Localization Settings")]
    public string defaultLanguage = "en";
    public string currentLanguage;
    
    private Dictionary<string, Language> languages = new Dictionary<string, Language>();
    private Dictionary<string, string> currentTranslations = new Dictionary<string, string>();
    
    public static LocalizationManager Instance;
    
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
        SetLanguage(GetSystemLanguage());
    }
    
    void InitializeLanguages()
    {
        // English
        Language english = new Language("en", "English");
        english.translations.Add("main_menu_play", "Play");
        english.translations.Add("main_menu_settings", "Settings");
        english.translations.Add("main_menu_quit", "Quit");
        english.translations.Add("battle_end_turn", "End Turn");
        english.translations.Add("battle_pause", "Pause");
        english.translations.Add("inventory_title", "Inventory");
        english.translations.Add("store_title", "Store");
        english.translations.Add("settings_title", "Settings");
        english.translations.Add("settings_music", "Music");
        english.translations.Add("settings_sfx", "Sound Effects");
        english.translations.Add("settings_language", "Language");
        english.translations.Add("game_win", "Victory!");
        english.translations.Add("game_lose", "Defeat!");
        english.translations.Add("game_draw", "Draw!");
        languages.Add("en", english);
        
        // Portuguese (Brazil)
        Language portuguese = new Language("pt-BR", "Português (Brasil)");
        portuguese.translations.Add("main_menu_play", "Jogar");
        portuguese.translations.Add("main_menu_settings", "Configurações");
        portuguese.translations.Add("main_menu_quit", "Sair");
        portuguese.translations.Add("battle_end_turn", "Terminar Turno");
        portuguese.translations.Add("battle_pause", "Pausar");
        portuguese.translations.Add("inventory_title", "Inventário");
        portuguese.translations.Add("store_title", "Loja");
        portuguese.translations.Add("settings_title", "Configurações");
        portuguese.translations.Add("settings_music", "Música");
        portuguese.translations.Add("settings_sfx", "Efeitos Sonoros");
        portuguese.translations.Add("settings_language", "Idioma");
        portuguese.translations.Add("game_win", "Vitória!");
        portuguese.translations.Add("game_lose", "Derrota!");
        portuguese.translations.Add("game_draw", "Empate!");
        languages.Add("pt-BR", portuguese);
        
        // Add more languages as needed
    }
    
    string GetSystemLanguage()
    {
        CultureInfo culture = CultureInfo.CurrentCulture;
        string languageCode = culture.Name;
        
        // Check if we have this language
        if (languages.ContainsKey(languageCode))
        {
            return languageCode;
        }
        
        // Try just the language part
        string baseLanguage = culture.TwoLetterISOLanguageName;
        if (languages.ContainsKey(baseLanguage))
        {
            return baseLanguage;
        }
        
        // Default to English
        return defaultLanguage;
    }
    
    public void SetLanguage(string languageCode)
    {
        if (languages.ContainsKey(languageCode))
        {
            currentLanguage = languageCode;
            currentTranslations = languages[languageCode].translations;
            PlayerPrefs.SetString("Language", languageCode);
            Debug.Log("Language set to: " + languageCode);
        }
        else
        {
            Debug.LogWarning("Language not supported: " + languageCode);
        }
    }
    
    public string GetTranslation(string key)
    {
        if (currentTranslations.ContainsKey(key))
        {
            return currentTranslations[key];
        }
        
        // Return key if translation not found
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
    
    public List<string> GetAvailableLanguages()
    {
        List<string> languageCodes = new List<string>();
        foreach (var lang in languages)
        {
            languageCodes.Add(lang.Key);
        }
        return languageCodes;
    }
    
    public string GetLanguageName(string languageCode)
    {
        if (languages.ContainsKey(languageCode))
        {
            return languages[languageCode].languageName;
        }
        return languageCode;
    }
    
    // Convenience methods for common translations
    public string MainMenuPlay() { return GetTranslation("main_menu_play"); }
    public string MainMenuSettings() { return GetTranslation("main_menu_settings"); }
    public string MainMenuQuit() { return GetTranslation("main_menu_quit"); }
    public string BattleEndTurn() { return GetTranslation("battle_end_turn"); }
    public string BattlePause() { return GetTranslation("battle_pause"); }
    public string InventoryTitle() { return GetTranslation("inventory_title"); }
    public string StoreTitle() { return GetTranslation("store_title"); }
    public string SettingsTitle() { return GetTranslation("settings_title"); }
    public string SettingsMusic() { return GetTranslation("settings_music"); }
    public string SettingsSFX() { return GetTranslation("settings_sfx"); }
    public string SettingsLanguage() { return GetTranslation("settings_language"); }
    public string GameWin() { return GetTranslation("game_win"); }
    public string GameLose() { return GetTranslation("game_lose"); }
    public string GameDraw() { return GetTranslation("game_draw"); }
}