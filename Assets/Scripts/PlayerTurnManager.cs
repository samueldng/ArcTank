using UnityEngine;
using System.Collections.Generic;

public class PlayerTurnManager : MonoBehaviour
{
    [Header("Turn Settings")]
    public float turnTimeLimit = 30f;
    public float preparationTime = 5f;
    
    [Header("Player References")]
    public List<PlayerController> players;
    
    private int currentPlayerIndex = 0;
    private TurnState currentTurnState;
    private float turnTimer;
    
    public enum TurnState
    {
        Preparation,
        Aiming,
        Resolving,
        EndTurn
    }
    
    void Start()
    {
        // Initialize the game
        StartNewTurn();
    }
    
    void Update()
    {
        UpdateTurnTimer();
    }
    
    void UpdateTurnTimer()
    {
        turnTimer -= Time.deltaTime;
        
        // Check if turn time has expired
        if (turnTimer <= 0)
        {
            switch (currentTurnState)
            {
                case TurnState.Preparation:
                    StartAimingPhase();
                    break;
                case TurnState.Aiming:
                    ForceEndTurn();
                    break;
            }
        }
    }
    
    void StartNewTurn()
    {
        // Reset timer
        turnTimer = preparationTime;
        currentTurnState = TurnState.Preparation;
        
        // Notify all players about turn state
        foreach (PlayerController player in players)
        {
            player.OnTurnStart();
        }
        
        // Notify current player
        players[currentPlayerIndex].OnPlayerTurn();
        
        Debug.Log("Player " + (currentPlayerIndex + 1) + " turn started (Preparation Phase)");
    }
    
    public void StartAimingPhase()
    {
        // Change state
        currentTurnState = TurnState.Aiming;
        turnTimer = turnTimeLimit;
        
        // Enable controls for current player
        players[currentPlayerIndex].EnableControls(true);
        
        Debug.Log("Player " + (currentPlayerIndex + 1) + " can now aim");
    }
    
    public void EndTurn()
    {
        if (currentTurnState == TurnState.Resolving) return;
        
        currentTurnState = TurnState.EndTurn;
        
        // Disable controls for current player
        players[currentPlayerIndex].EnableControls(false);
        
        // Move to next player
        currentPlayerIndex = (currentPlayerIndex + 1) % players.Count;
        
        // Start new turn
        Invoke("StartNewTurn", 1f);
    }
    
    void ForceEndTurn()
    {
        Debug.Log("Player " + (currentPlayerIndex + 1) + " time expired!");
        EndTurn();
    }
    
    public void OnProjectileFired()
    {
        currentTurnState = TurnState.Resolving;
    }
    
    public void OnProjectileResolved()
    {
        // Check win condition here
        CheckWinCondition();
        
        // End turn after a delay
        Invoke("EndTurn", 2f);
    }
    
    void CheckWinCondition()
    {
        // Simple win condition check
        int alivePlayers = 0;
        PlayerController winner = null;
        
        foreach (PlayerController player in players)
        {
            if (player.IsAlive())
            {
                alivePlayers++;
                winner = player;
            }
        }
        
        if (alivePlayers <= 1)
        {
            if (winner != null)
            {
                Debug.Log("Player " + (players.IndexOf(winner) + 1) + " wins!");
                // Handle win condition (show victory screen, etc.)
            }
            else
            {
                Debug.Log("It's a draw!");
                // Handle draw condition
            }
        }
    }
    
    public bool IsItMyTurn(PlayerController player)
    {
        return players[currentPlayerIndex] == player;
    }
    
    public TurnState GetCurrentTurnState()
    {
        return currentTurnState;
    }
}