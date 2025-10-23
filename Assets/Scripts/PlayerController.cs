using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Player Stats")]
    public float maxHealth = 100f;
    public float currentHealth;
    
    [Header("References")]
    public SlingshotController slingshot;
    public PlayerTurnManager turnManager;
    
    [Header("UI")]
    public GameObject playerUI;
    
    private bool isMyTurn = false;
    private bool isAlive = true;
    
    void Start()
    {
        currentHealth = maxHealth;
        UpdateUI();
    }
    
    void Update()
    {
        if (isMyTurn && turnManager.GetCurrentTurnState() == PlayerTurnManager.TurnState.Aiming)
        {
            // Player can control during their turn
            // Control is handled by SlingshotController
        }
    }
    
    public void OnTurnStart()
    {
        // Called when any player's turn starts
        isMyTurn = false;
        if (playerUI) playerUI.SetActive(false);
    }
    
    public void OnPlayerTurn()
    {
        // Called when it's this player's turn
        isMyTurn = true;
        if (playerUI) playerUI.SetActive(true);
        
        // Start preparation phase
        // This could include animations, UI updates, etc.
    }
    
    public void EnableControls(bool enable)
    {
        // Enable or disable player controls
        if (slingshot != null)
        {
            // In a more complete implementation, we would enable/disable the slingshot controls
            // For now, we'll just log the action
            Debug.Log("Player controls " + (enable ? "enabled" : "disabled"));
        }
    }
    
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);
        
        UpdateUI();
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    void Die()
    {
        isAlive = false;
        Debug.Log("Player " + gameObject.name + " has been eliminated!");
        
        // Play death animation/effects
        // Disable controls
        EnableControls(false);
        
        // Notify turn manager
        // turnManager.OnPlayerEliminated(this);
    }
    
    public bool IsAlive()
    {
        return isAlive;
    }
    
    void UpdateUI()
    {
        // Update health bar, ammo count, etc.
        // This would typically interface with UI elements
        if (playerUI != null)
        {
            // Example: Update health bar fill amount
            // healthBar.fillAmount = currentHealth / maxHealth;
        }
    }
    
    public void OnProjectileFired()
    {
        // Notify turn manager that projectile was fired
        if (turnManager != null)
        {
            turnManager.OnProjectileFired();
        }
    }
}