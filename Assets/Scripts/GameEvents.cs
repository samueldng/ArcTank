using UnityEngine;
using System.Collections.Generic;

public class GameEvents : MonoBehaviour
{
    public static GameEvents Instance;
    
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
    
    // Player Events
    public delegate void PlayerHealthChangedDelegate(int playerIndex, float health, float maxHealth);
    public static event PlayerHealthChangedDelegate OnPlayerHealthChanged;
    
    public delegate void PlayerDiedDelegate(int playerIndex);
    public static event PlayerDiedDelegate OnPlayerDied;
    
    public delegate void PlayerSpawnedDelegate(int playerIndex, Vector3 position);
    public static event PlayerSpawnedDelegate OnPlayerSpawned;
    
    // Combat Events
    public delegate void ProjectileFiredDelegate(Vector3 position, Vector3 force);
    public static event ProjectileFiredDelegate OnProjectileFired;
    
    public delegate void ProjectileHitDelegate(Vector3 position, float damage);
    public static event ProjectileHitDelegate OnProjectileHit;
    
    public delegate void ExplosionDelegate(Vector3 position, float radius, float damage);
    public static event ExplosionDelegate OnExplosion;
    
    // Turn Events
    public delegate void TurnStartedDelegate(int playerIndex);
    public static event TurnStartedDelegate OnTurnStarted;
    
    public delegate void TurnEndedDelegate(int playerIndex);
    public static event TurnEndedDelegate OnTurnEnded;
    
    public delegate void RoundEndedDelegate(int winnerIndex);
    public static event RoundEndedDelegate OnRoundEnded;
    
    // Game Events
    public delegate void GameStartedDelegate();
    public static event GameStartedDelegate OnGameStarted;
    
    public delegate void GameEndedDelegate(int winnerIndex);
    public static event GameEndedDelegate OnGameEnded;
    
    public delegate void MatchResultDelegate(bool playerWon);
    public static event MatchResultDelegate OnMatchResult;
    
    // Economy Events
    public delegate void CurrencyChangedDelegate(EconomyManager.CurrencyType currency, int amount);
    public static event CurrencyChangedDelegate OnCurrencyChanged;
    
    public delegate void ItemPurchasedDelegate(string itemId, int quantity);
    public static event ItemPurchasedDelegate OnItemPurchased;
    
    public delegate void ItemSoldDelegate(string itemId, int quantity);
    public static event ItemSoldDelegate OnItemSold;
    
    // UI Events
    public delegate void NotificationDelegate(string title, string message, Notification.NotificationType type);
    public static event NotificationDelegate OnNotification;
    
    public delegate void UIScreenChangedDelegate(string screenName);
    public static event UIScreenChangedDelegate OnUIScreenChanged;
    
    // Achievement Events
    public delegate void AchievementUnlockedDelegate(string achievementId);
    public static event AchievementUnlockedDelegate OnAchievementUnlocked;
    
    // Statistics Events
    public delegate void StatisticIncrementedDelegate(string statName, int amount);
    public static event StatisticIncrementedDelegate OnStatisticIncremented;
    
    // Player Events
    public static void TriggerPlayerHealthChanged(int playerIndex, float health, float maxHealth)
    {
        OnPlayerHealthChanged?.Invoke(playerIndex, health, maxHealth);
    }
    
    public static void TriggerPlayerDied(int playerIndex)
    {
        OnPlayerDied?.Invoke(playerIndex);
    }
    
    public static void TriggerPlayerSpawned(int playerIndex, Vector3 position)
    {
        OnPlayerSpawned?.Invoke(playerIndex, position);
    }
    
    // Combat Events
    public static void TriggerProjectileFired(Vector3 position, Vector3 force)
    {
        OnProjectileFired?.Invoke(position, force);
    }
    
    public static void TriggerProjectileHit(Vector3 position, float damage)
    {
        OnProjectileHit?.Invoke(position, damage);
    }
    
    public static void TriggerExplosion(Vector3 position, float radius, float damage)
    {
        OnExplosion?.Invoke(position, radius, damage);
    }
    
    // Turn Events
    public static void TriggerTurnStarted(int playerIndex)
    {
        OnTurnStarted?.Invoke(playerIndex);
    }
    
    public static void TriggerTurnEnded(int playerIndex)
    {
        OnTurnEnded?.Invoke(playerIndex);
    }
    
    public static void TriggerRoundEnded(int winnerIndex)
    {
        OnRoundEnded?.Invoke(winnerIndex);
    }
    
    // Game Events
    public static void TriggerGameStarted()
    {
        OnGameStarted?.Invoke();
    }
    
    public static void TriggerGameEnded(int winnerIndex)
    {
        OnGameEnded?.Invoke(winnerIndex);
    }
    
    public static void TriggerMatchResult(bool playerWon)
    {
        OnMatchResult?.Invoke(playerWon);
    }
    
    // Economy Events
    public static void TriggerCurrencyChanged(EconomyManager.CurrencyType currency, int amount)
    {
        OnCurrencyChanged?.Invoke(currency, amount);
    }
    
    public static void TriggerItemPurchased(string itemId, int quantity)
    {
        OnItemPurchased?.Invoke(itemId, quantity);
    }
    
    public static void TriggerItemSold(string itemId, int quantity)
    {
        OnItemSold?.Invoke(itemId, quantity);
    }
    
    // UI Events
    public static void TriggerNotification(string title, string message, Notification.NotificationType type)
    {
        OnNotification?.Invoke(title, message, type);
    }
    
    public static void TriggerUIScreenChanged(string screenName)
    {
        OnUIScreenChanged?.Invoke(screenName);
    }
    
    // Achievement Events
    public static void TriggerAchievementUnlocked(string achievementId)
    {
        OnAchievementUnlocked?.Invoke(achievementId);
    }
    
    // Statistics Events
    public static void TriggerStatisticIncremented(string statName, int amount)
    {
        OnStatisticIncremented?.Invoke(statName, amount);
    }
}