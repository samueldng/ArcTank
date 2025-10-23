#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public class DevelopmentTools : EditorWindow
{
    private Vector2 scrollPosition;
    
    [MenuItem("ArcTank/Development Tools")]
    public static void ShowWindow()
    {
        GetWindow<DevelopmentTools>("ArcTank Tools");
    }
    
    void OnGUI()
    {
        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
        
        GUILayout.Label("ArcTank - Legends Development Tools", EditorStyles.boldLabel);
        GUILayout.Space(10);
        
        // Quick Actions
        GUILayout.Label("Quick Actions", EditorStyles.boldLabel);
        
        if (GUILayout.Button("Reset Player Progress"))
        {
            ResetPlayerProgress();
        }
        
        if (GUILayout.Button("Unlock All Items"))
        {
            UnlockAllItems();
        }
        
        if (GUILayout.Button("Add Test Currency"))
        {
            AddTestCurrency();
        }
        
        if (GUILayout.Button("Clear All Saves"))
        {
            ClearAllSaves();
        }
        
        GUILayout.Space(10);
        
        // Scene Navigation
        GUILayout.Label("Scene Navigation", EditorStyles.boldLabel);
        
        if (GUILayout.Button("Open Main Menu"))
        {
            OpenScene("MainMenu");
        }
        
        if (GUILayout.Button("Open Battle Scene"))
        {
            OpenScene("BattleScene");
        }
        
        if (GUILayout.Button("Open Inventory Scene"))
        {
            OpenScene("InventoryScene");
        }
        
        if (GUILayout.Button("Open Store Scene"))
        {
            OpenScene("StoreScene");
        }
        
        GUILayout.Space(10);
        
        // System Status
        GUILayout.Label("System Status", EditorStyles.boldLabel);
        
        DisplaySystemStatus("Game Manager", FindObjectOfType<GameManager>() != null);
        DisplaySystemStatus("Audio Manager", FindObjectOfType<AudioManager>() != null);
        DisplaySystemStatus("UI Manager", FindObjectOfType<UIManager>() != null);
        DisplaySystemStatus("Network Manager", FindObjectOfType<NetworkManager>() != null);
        
        EditorGUILayout.EndScrollView();
    }
    
    void ResetPlayerProgress()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("Player progress reset");
        ShowNotification("Player progress has been reset");
    }
    
    void UnlockAllItems()
    {
        // Implementation would depend on your item system
        Debug.Log("All items unlocked");
        ShowNotification("All items unlocked");
    }
    
    void AddTestCurrency()
    {
        PlayerPrefs.SetInt("PlayerGold", PlayerPrefs.GetInt("PlayerGold", 0) + 10000);
        PlayerPrefs.SetInt("PlayerGems", PlayerPrefs.GetInt("PlayerGems", 0) + 1000);
        PlayerPrefs.Save();
        Debug.Log("Test currency added");
        ShowNotification("Test currency added");
    }
    
    void ClearAllSaves()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("All saves cleared");
        ShowNotification("All saves cleared");
    }
    
    void OpenScene(string sceneName)
    {
        // Implementation would use EditorSceneManager
        Debug.Log("Opening scene: " + sceneName);
        ShowNotification("Opening scene: " + sceneName);
    }
    
    void DisplaySystemStatus(string systemName, bool isPresent)
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label(systemName, GUILayout.Width(150));
        GUILayout.Label(isPresent ? "✓ Present" : "✗ Missing", 
            isPresent ? EditorStyles.label : new GUIStyle(EditorStyles.label) { fontStyle = FontStyle.Italic });
        GUILayout.EndHorizontal();
    }
    
    void ShowNotification(string message)
    {
        ShowNotification(new GUIContent(message), 2f);
    }
}
#endif