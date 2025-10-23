using UnityEngine;
using UnityEngine.UI;

public class BattleUIController : MonoBehaviour
{
    [Header("UI References")]
    public Text turnTimerText;
    public Text currentPlayerText;
    public Text windIndicatorText;
    public Slider powerSlider;
    public Text powerText;
    public Image weaponIcon;
    public Button endTurnButton;
    
    [Header("Player Info Panels")]
    public PlayerInfoPanel player1Panel;
    public PlayerInfoPanel player2Panel;
    
    [Header("End Game Panels")]
    public GameObject roundEndPanel;
    public GameObject gameEndPanel;
    public Text victoryText;
    
    [Header("References")]
    public PlayerTurnManager turnManager;
    public WindController windController;
    public GameManager gameManager;
    
    [System.Serializable]
    public class PlayerInfoPanel
    {
        public HealthBar healthBar;
        public Text playerNameText;
        public Image playerIcon;
        public GameObject panel;
    }
    
    void Start()
    {
        // Set up button listeners
        if (endTurnButton != null)
            endTurnButton.onClick.AddListener(EndTurn);
            
        // Hide end game panels
        if (roundEndPanel != null)
            roundEndPanel.SetActive(false);
            
        if (gameEndPanel != null)
            gameEndPanel.SetActive(false);
            
        // Start UI updates
        InvokeRepeating("UpdateUI", 0f, 0.1f);
    }
    
    void UpdateUI()
    {
        // Update turn timer
        UpdateTurnTimer();
        
        // Update wind indicator
        UpdateWindIndicator();
    }
    
    void UpdateTurnTimer()
    {
        if (turnManager != null && turnTimerText != null)
        {
            // This would need to access the actual timer from PlayerTurnManager
            // For now, we'll just display a placeholder
            // turnTimerText.text = Mathf.CeilToInt(turnManager.GetTimeLeft()).ToString();
        }
    }
    
    void UpdateWindIndicator()
    {
        if (windController != null && windIndicatorText != null)
        {
            float windStrength = windController.GetWindStrength();
            string windDirection = windStrength > 0 ? "→" : "←";
            windIndicatorText.text = "Wind: " + windDirection + " " + Mathf.Abs(windStrength).ToString("F1");
        }
    }
    
    public void UpdatePlayerHealth(int playerIndex, float health, float maxHealth)
    {
        PlayerInfoPanel panel = playerIndex == 0 ? player1Panel : player2Panel;
        
        if (panel.healthBar != null)
        {
            panel.healthBar.SetHealth(health);
        }
    }
    
    public void UpdateCurrentPlayer(string playerName)
    {
        if (currentPlayerText != null)
        {
            currentPlayerText.text = "Current Turn: " + playerName;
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
    
    public void UpdateWeaponIcon(Sprite icon)
    {
        if (weaponIcon != null && icon != null)
        {
            weaponIcon.sprite = icon;
        }
    }
    
    void EndTurn()
    {
        if (turnManager != null)
        {
            turnManager.EndTurn();
        }
    }
    
    public void ShowRoundEnd(bool player1Won)
    {
        if (roundEndPanel != null)
        {
            roundEndPanel.SetActive(true);
            
            if (victoryText != null)
            {
                victoryText.text = "Player " + (player1Won ? "1" : "2") + " wins this round!";
            }
        }
    }
    
    public void ShowGameEnd(bool player1Won)
    {
        if (gameEndPanel != null)
        {
            gameEndPanel.SetActive(true);
            
            if (victoryText != null)
            {
                victoryText.text = "Player " + (player1Won ? "1" : "2") + " wins the game!";
            }
        }
    }
    
    public void ContinueGame()
    {
        if (roundEndPanel != null)
            roundEndPanel.SetActive(false);
            
        if (gameEndPanel != null)
            gameEndPanel.SetActive(false);
    }
    
    public void ReturnToMainMenu()
    {
        if (gameManager != null)
        {
            gameManager.QuitToMainMenu();
        }
    }
}