using UnityEngine;

public class PlayerInputHandler : MonoBehaviour
{
    [Header("Input Settings")]
    public KeyCode fireKey = KeyCode.Space;
    public KeyCode endTurnKey = KeyCode.Return;
    public KeyCode pauseKey = KeyCode.Escape;
    
    [Header("References")]
    public SlingshotController slingshotController;
    public PlayerTurnManager turnManager;
    public PlayerController playerController;
    public GameManager gameManager;
    
    void Update()
    {
        // Only handle input if it's this player's turn
        if (turnManager != null && playerController != null && 
            turnManager.IsItMyTurn(playerController))
        {
            HandlePlayerInput();
        }
        
        // Handle pause input globally
        if (Input.GetKeyDown(pauseKey))
        {
            TogglePause();
        }
    }
    
    void HandlePlayerInput()
    {
        // In a real implementation, the SlingshotController would handle touch/mouse input
        // This is just for additional keyboard controls
        
        if (Input.GetKeyDown(fireKey))
        {
            // This would typically be handled by the SlingshotController when the player releases
            // after dragging, but we can have a keyboard alternative
            Debug.Log("Fire key pressed");
        }
        
        if (Input.GetKeyDown(endTurnKey))
        {
            if (turnManager != null)
            {
                turnManager.EndTurn();
            }
        }
    }
    
    void TogglePause()
    {
        if (gameManager != null)
        {
            if (gameManager.currentState == GameManager.GameState.Playing)
            {
                gameManager.PauseGame();
            }
            else if (gameManager.currentState == GameManager.GameState.Paused)
            {
                gameManager.ResumeGame();
            }
        }
    }
}