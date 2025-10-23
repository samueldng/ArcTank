using UnityEngine;
using System.Collections.Generic;

public class StatisticsManager : MonoBehaviour
{
    [Header("Player Statistics")]
    public int totalMatchesPlayed = 0;
    public int totalMatchesWon = 0;
    public int totalMatchesLost = 0;
    public float totalPlayTime = 0f; // in seconds
    public int totalShotsFired = 0;
    public int totalHits = 0;
    public int totalDamageDealt = 0;
    public int totalDamageReceived = 0;
    public int totalItemsCollected = 0;
    public int totalGoldEarned = 0;
    public int totalGemsEarned = 0;
    
    [Header("Session Statistics")]
    public int sessionMatchesPlayed = 0;
    public int sessionMatchesWon = 0;
    public float sessionPlayTime = 0f;
    
    private float sessionStartTime;
    
    public static StatisticsManager Instance;
    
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
        LoadStatistics();
        sessionStartTime = Time.time;
    }
    
    void Update()
    {
        // Update play time
        totalPlayTime += Time.deltaTime;
        sessionPlayTime = Time.time - sessionStartTime;
    }
    
    void LoadStatistics()
    {
        totalMatchesPlayed = PlayerPrefs.GetInt("TotalMatchesPlayed", 0);
        totalMatchesWon = PlayerPrefs.GetInt("TotalMatchesWon", 0);
        totalMatchesLost = PlayerPrefs.GetInt("TotalMatchesLost", 0);
        totalPlayTime = PlayerPrefs.GetFloat("TotalPlayTime", 0f);
        totalShotsFired = PlayerPrefs.GetInt("TotalShotsFired", 0);
        totalHits = PlayerPrefs.GetInt("TotalHits", 0);
        totalDamageDealt = PlayerPrefs.GetInt("TotalDamageDealt", 0);
        totalDamageReceived = PlayerPrefs.GetInt("TotalDamageReceived", 0);
        totalItemsCollected = PlayerPrefs.GetInt("TotalItemsCollected", 0);
        totalGoldEarned = PlayerPrefs.GetInt("TotalGoldEarned", 0);
        totalGemsEarned = PlayerPrefs.GetInt("TotalGemsEarned", 0);
    }
    
    public void SaveStatistics()
    {
        PlayerPrefs.SetInt("TotalMatchesPlayed", totalMatchesPlayed);
        PlayerPrefs.SetInt("TotalMatchesWon", totalMatchesWon);
        PlayerPrefs.SetInt("TotalMatchesLost", totalMatchesLost);
        PlayerPrefs.SetFloat("TotalPlayTime", totalPlayTime);
        PlayerPrefs.SetInt("TotalShotsFired", totalShotsFired);
        PlayerPrefs.SetInt("TotalHits", totalHits);
        PlayerPrefs.SetInt("TotalDamageDealt", totalDamageDealt);
        PlayerPrefs.SetInt("TotalDamageReceived", totalDamageReceived);
        PlayerPrefs.SetInt("TotalItemsCollected", totalItemsCollected);
        PlayerPrefs.SetInt("TotalGoldEarned", totalGoldEarned);
        PlayerPrefs.SetInt("TotalGemsEarned", totalGemsEarned);
        PlayerPrefs.Save();
    }
    
    public void RecordMatch(bool won)
    {
        totalMatchesPlayed++;
        sessionMatchesPlayed++;
        
        if (won)
        {
            totalMatchesWon++;
            sessionMatchesWon++;
        }
        else
        {
            totalMatchesLost++;
        }
        
        SaveStatistics();
    }
    
    public void RecordShotFired()
    {
        totalShotsFired++;
        SaveStatistics();
    }
    
    public void RecordHit()
    {
        totalHits++;
        SaveStatistics();
    }
    
    public void RecordDamageDealt(int damage)
    {
        totalDamageDealt += damage;
        SaveStatistics();
    }
    
    public void RecordDamageReceived(int damage)
    {
        totalDamageReceived += damage;
        SaveStatistics();
    }
    
    public void RecordItemCollected()
    {
        totalItemsCollected++;
        SaveStatistics();
    }
    
    public void RecordCurrencyEarned(EconomyManager.CurrencyType currency, int amount)
    {
        switch (currency)
        {
            case EconomyManager.CurrencyType.Gold:
                totalGoldEarned += amount;
                break;
            case EconomyManager.CurrencyType.Gems:
                totalGemsEarned += amount;
                break;
        }
        SaveStatistics();
    }
    
    public float GetWinRate()
    {
        if (totalMatchesPlayed == 0) return 0f;
        return (float)totalMatchesWon / totalMatchesPlayed * 100f;
    }
    
    public float GetAccuracy()
    {
        if (totalShotsFired == 0) return 0f;
        return (float)totalHits / totalShotsFired * 100f;
    }
    
    public float GetAverageDamagePerMatch()
    {
        if (totalMatchesPlayed == 0) return 0f;
        return (float)totalDamageDealt / totalMatchesPlayed;
    }
    
    public float GetPlayTimeHours()
    {
        return totalPlayTime / 3600f;
    }
    
    public float GetSessionPlayTimeMinutes()
    {
        return sessionPlayTime / 60f;
    }
    
    void OnApplicationQuit()
    {
        SaveStatistics();
    }
    
    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            SaveStatistics();
        }
    }
}