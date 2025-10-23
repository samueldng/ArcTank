using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject battleUIPanel;
    public GameObject inventoryPanel;
    public GameObject storePanel;
    public GameObject settingsPanel;
    public GameObject pausePanel;
    
    [Header("Battle UI")]
    public Text turnTimerText;
    public Text currentPlayerText;
    public Text windIndicatorText;
    public Slider powerSlider;
    public Text powerText;
    public Image weaponIcon;
    
    [Header("Player Info")]
    public List<PlayerUIInfo> playerUIInfos;
    
    [System.Serializable]
    public class PlayerUIInfo
    {
        public HealthBar healthBar;
        public Text playerNameText;
        public Image playerIcon;
        public GameObject playerPanel;
    }
    
    public static UIManager Instance;
    
    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        ShowMainMenu();
    }
    
    public void ShowMainMenu()
    {
        SetPanelActive(mainMenuPanel, true);
        SetPanelActive(battleUIPanel, false);
        SetPanelActive(inventoryPanel, false);
        SetPanelActive(storePanel, false);
        SetPanelActive(settingsPanel, false);
        SetPanelActive(pausePanel, false);
    }
    
    public void ShowBattleUI()
    {
        SetPanelActive(mainMenuPanel, false);
        SetPanelActive(battleUIPanel, true);
        SetPanelActive(inventoryPanel, false);
        SetPanelActive(storePanel, false);
        SetPanelActive(settingsPanel, false);
        SetPanelActive(pausePanel, false);
    }
    
    public void ShowInventory()
    {
        SetPanelActive(mainMenuPanel, false);
        SetPanelActive(battleUIPanel, false);
        SetPanelActive(inventoryPanel, true);
        SetPanelActive(storePanel, false);
        SetPanelActive(settingsPanel, false);
        SetPanelActive(pausePanel, false);
    }
    
    public void ShowStore()
    {
        SetPanelActive(mainMenuPanel, false);
        SetPanelActive(battleUIPanel, false);
        SetPanelActive(inventoryPanel, false);
        SetPanelActive(storePanel, true);
        SetPanelActive(settingsPanel, false);
        SetPanelActive(pausePanel, false);
    }
    
    public void ShowSettings()
    {
        SetPanelActive(mainMenuPanel, false);
        SetPanelActive(battleUIPanel, false);
        SetPanelActive(inventoryPanel, false);
        SetPanelActive(storePanel, false);
        SetPanelActive(settingsPanel, true);
        SetPanelActive(pausePanel, false);
    }
    
    public void ShowPauseMenu()
    {
        SetPanelActive(pausePanel, true);
    }
    
    public void HidePauseMenu()
    {
        SetPanelActive(pausePanel, false);
    }
    
    void SetPanelActive(GameObject panel, bool active)
    {
        if (panel != null)
        {
            panel.SetActive(active);
        }
    }
    
    public void UpdateTurnTimer(float timeLeft, float totalTime)
    {
        if (turnTimerText != null)
        {
            turnTimerText.text = Mathf.CeilToInt(timeLeft).ToString();
        }
    }
    
    public void UpdateCurrentPlayer(string playerName)
    {
        if (currentPlayerText != null)
        {
            currentPlayerText.text = "Current Turn: " + playerName;
        }
    }
    
    public void UpdateWindIndicator(float windStrength)
    {
        if (windIndicatorText != null)
        {
            string windDirection = windStrength > 0 ? "→" : "←";
            windIndicatorText.text = "Wind: " + windDirection + " " + Mathf.Abs(windStrength).ToString("F1");
        }
    }
    
    public void UpdatePowerIndicator(float power, float maxPower)
    {
        if (powerSlider != null)
        {
            powerSlider.value = power / maxPower;
        }
        
        if (powerText != null)
        {
            powerText.text = Mathf.RoundToInt(power).ToString();
        }
    }
    
    public void UpdatePlayerHealth(int playerIndex, float health, float maxHealth)
    {
        if (playerIndex >= 0 && playerIndex < playerUIInfos.Count)
        {
            PlayerUIInfo playerInfo = playerUIInfos[playerIndex];
            if (playerInfo.healthBar != null)
            {
                playerInfo.healthBar.SetHealth(health);
            }
        }
    }
    
    public void UpdateWeaponIcon(Sprite icon)
    {
        if (weaponIcon != null && icon != null)
        {
            weaponIcon.sprite = icon;
        }
    }
}