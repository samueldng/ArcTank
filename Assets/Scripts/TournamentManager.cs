using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Tournament
{
    public string tournamentId;
    public string name;
    public string description;
    public TournamentType type;
    public TournamentStatus status;
    public System.DateTime startDate;
    public System.DateTime endDate;
    public int maxParticipants;
    public int currentParticipants;
    public int entryFee;
    public string entryFeeCurrency;
    public int prizePool;
    public List<TournamentPrize> prizes;
    public List<TournamentParticipant> participants;
    public TournamentBracket bracket;
    public bool isFeatured;
}

[System.Serializable]
public class TournamentPrize
{
    public int rank;
    public int prizeAmount;
    public string prizeCurrency;
    public string prizeItem;
    public int prizeItemQuantity;
}

[System.Serializable]
public class TournamentParticipant
{
    public string playerId;
    public string playerName;
    public int playerLevel;
    public int mmr;
    public System.DateTime joinDate;
    public int currentRank;
    public int wins;
    public int losses;
    public float winRate;
}

[System.Serializable]
public class TournamentBracket
{
    public List<TournamentMatch> matches;
    public int currentRound;
    public int totalRounds;
    public bool isSingleElimination;
}

[System.Serializable]
public class TournamentMatch
{
    public string matchId;
    public string player1Id;
    public string player2Id;
    public string player1Name;
    public string player2Name;
    public int round;
    public MatchStatus status;
    public string winnerId;
    public System.DateTime scheduledTime;
    public System.DateTime actualStartTime;
    public System.DateTime actualEndTime;
    public int player1Score;
    public int player2Score;
    
    public enum MatchStatus
    {
        Scheduled,
        InProgress,
        Completed,
        Cancelled
    }
}

public class TournamentManager : MonoBehaviour
{
    [Header("Tournament Settings")]
    public bool enableTournaments = true;
    public float updateInterval = 60f; // 1 minute
    public int maxActiveTournaments = 5;
    
    [Header("UI References")]
    public GameObject tournamentPanel;
    public Transform tournamentListContainer;
    public GameObject tournamentItemPrefab;
    public GameObject tournamentDetailsPanel;
    public Transform bracketContainer;
    public GameObject bracketMatchPrefab;
    
    private List<Tournament> activeTournaments = new List<Tournament>();
    private List<Tournament> completedTournaments = new List<Tournament>();
    private Tournament currentTournament;
    
    private float lastUpdateTime;
    
    public static TournamentManager Instance;
    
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
        lastUpdateTime = Time.time;
        LoadTournaments();
    }
    
    void Update()
    {
        if (!enableTournaments) return;
        
        if (Time.time - lastUpdateTime > updateInterval)
        {
            UpdateTournaments();
            lastUpdateTime = Time.time;
        }
    }
    
    void LoadTournaments()
    {
        // In a real implementation, this would load from a server
        // For now, we'll create sample tournaments
        CreateSampleTournaments();
    }
    
    void CreateSampleTournaments()
    {
        System.DateTime now = System.DateTime.Now;
        
        // Weekly tournament
        Tournament weeklyTournament = new Tournament
        {
            tournamentId = "weekly_" + now.ToString("yyyyMMdd"),
            name = "Weekly Championship",
            description = "Weekly tournament for all players",
            type = TournamentType.Weekly,
            status = TournamentStatus.Open,
            startDate = now.AddDays(1),
            endDate = now.AddDays(8),
            maxParticipants = 32,
            currentParticipants = 15,
            entryFee = 100,
            entryFeeCurrency = "Gold",
            prizePool = 5000,
            isFeatured = true,
            participants = new List<TournamentParticipant>(),
            prizes = new List<TournamentPrize>()
        };
        
        // Add sample prizes
        weeklyTournament.prizes.Add(new TournamentPrize
        {
            rank = 1,
            prizeAmount = 2000,
            prizeCurrency = "Gold"
        });
        
        weeklyTournament.prizes.Add(new TournamentPrize
        {
            rank = 2,
            prizeAmount = 1000,
            prizeCurrency = "Gold"
        });
        
        weeklyTournament.prizes.Add(new TournamentPrize
        {
            rank = 3,
            prizeAmount = 500,
            prizeCurrency = "Gold"
        });
        
        activeTournaments.Add(weeklyTournament);
        
        // Monthly tournament
        Tournament monthlyTournament = new Tournament
        {
            tournamentId = "monthly_" + now.ToString("yyyyMM"),
            name = "Monthly Grand Prix",
            description = "Monthly premium tournament",
            type = TournamentType.Monthly,
            status = TournamentStatus.Open,
            startDate = now.AddDays(7),
            endDate = now.AddDays(37),
            maxParticipants = 64,
            currentParticipants = 8,
            entryFee = 500,
            entryFeeCurrency = "Gold",
            prizePool = 20000,
            isFeatured = true,
            participants = new List<TournamentParticipant>(),
            prizes = new List<TournamentPrize>()
        };
        
        // Add sample prizes
        monthlyTournament.prizes.Add(new TournamentPrize
        {
            rank = 1,
            prizeAmount = 8000,
            prizeCurrency = "Gold",
            prizeItem = "weapon_legendary",
            prizeItemQuantity = 1
        });
        
        monthlyTournament.prizes.Add(new TournamentPrize
        {
            rank = 2,
            prizeAmount = 4000,
            prizeCurrency = "Gold"
        });
        
        monthlyTournament.prizes.Add(new TournamentPrize
        {
            rank = 3,
            prizeAmount = 2000,
            prizeCurrency = "Gold"
        });
        
        activeTournaments.Add(monthlyTournament);
    }
    
    void UpdateTournaments()
    {
        System.DateTime now = System.DateTime.Now;
        
        // Check for tournament status changes
        foreach (Tournament tournament in activeTournaments)
        {
            if (now >= tournament.startDate && tournament.status == TournamentStatus.Open)
            {
                tournament.status = TournamentStatus.InProgress;
                if (NotificationManager.Instance != null)
                {
                    NotificationManager.Instance.ShowInfo("Tournament", 
                        tournament.name + " has started!");
                }
            }
            else if (now >= tournament.endDate && tournament.status != TournamentStatus.Completed)
            {
                CompleteTournament(tournament);
            }
        }
        
        // Refresh UI
        CreateTournamentListUI();
    }
    
    void CompleteTournament(Tournament tournament)
    {
        tournament.status = TournamentStatus.Completed;
        completedTournaments.Add(tournament);
        activeTournaments.Remove(tournament);
        
        // Determine winners and distribute prizes
        DistributePrizes(tournament);
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Tournament", 
                tournament.name + " has ended! Check your rewards.");
        }
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"tournament_id", tournament.tournamentId},
                {"tournament_name", tournament.name},
                {"participants", tournament.currentParticipants}
            };
            AnalyticsManager.Instance.SendEvent("tournament_completed", parameters);
        }
    }
    
    void DistributePrizes(Tournament tournament)
    {
        // Sort participants by rank
        tournament.participants.Sort((a, b) => a.currentRank.CompareTo(b.currentRank));
        
        // Distribute prizes
        foreach (TournamentPrize prize in tournament.prizes)
        {
            if (prize.rank <= tournament.participants.Count)
            {
                TournamentParticipant winner = tournament.participants[prize.rank - 1];
                
                // Grant currency prizes
                if (prize.prizeAmount > 0 && EconomyManager.Instance != null)
                {
                    EconomyManager.CurrencyType currency = prize.prizeCurrency == "Gems" ? 
                        EconomyManager.CurrencyType.Gems : EconomyManager.CurrencyType.Gold;
                    EconomyManager.Instance.AddCurrency(currency, prize.prizeAmount);
                }
                
                // Grant item prizes
                if (!string.IsNullOrEmpty(prize.prizeItem) && ItemSystem.Instance != null)
                {
                    ItemSystem.Instance.AddItem(prize.prizeItem, prize.prizeItemQuantity);
                }
                
                if (NotificationManager.Instance != null)
                {
                    string prizeText = "";
                    if (prize.prizeAmount > 0)
                    {
                        prizeText += prize.prizeAmount + " " + prize.prizeCurrency;
                    }
                    if (!string.IsNullOrEmpty(prize.prizeItem))
                    {
                        if (prizeText.Length > 0) prizeText += " + ";
                        prizeText += prize.prizeItemQuantity + "x " + prize.prizeItem;
                    }
                    
                    NotificationManager.Instance.ShowSuccess("Tournament Prize", 
                        "Congratulations! You won " + prizeText + " for rank #" + prize.rank);
                }
            }
        }
    }
    
    public void JoinTournament(Tournament tournament)
    {
        if (!enableTournaments) return;
        
        // Check if tournament is joinable
        if (tournament.status != TournamentStatus.Open)
        {
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowError("Tournament", 
                    "This tournament is not currently accepting entries.");
            }
            return;
        }
        
        // Check if player already joined
        string playerId = SystemInfo.deviceUniqueIdentifier;
        if (tournament.participants.Exists(p => p.playerId == playerId))
        {
            if (NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowInfo("Tournament", 
                    "You are already registered for this tournament.");
            }
            return;
        }
        
        // Check entry fee
        if (tournament.entryFee > 0)
        {
            EconomyManager.CurrencyType currency = tournament.entryFeeCurrency == "Gems" ? 
                EconomyManager.CurrencyType.Gems : EconomyManager.CurrencyType.Gold;
            
            if (EconomyManager.Instance == null || 
                !EconomyManager.Instance.HasCurrency(currency, tournament.entryFee))
            {
                if (NotificationManager.Instance != null)
                {
                    NotificationManager.Instance.ShowError("Tournament", 
                        "Not enough " + tournament.entryFeeCurrency + " to enter this tournament.");
                }
                return;
            }
            
            // Charge entry fee
            EconomyManager.Instance.SpendCurrency(currency, tournament.entryFee);
        }
        
        // Add player to tournament
        TournamentParticipant participant = new TournamentParticipant
        {
            playerId = playerId,
            playerName = PlayerPrefs.GetString(GameConstants.PP_PLAYER_NAME, "Player"),
            playerLevel = PlayerPrefs.GetInt(GameConstants.PP_PLAYER_LEVEL, 1),
            mmr = 1000, // Default MMR
            joinDate = System.DateTime.Now,
            currentRank = 0,
            wins = 0,
            losses = 0,
            winRate = 0f
        };
        
        tournament.participants.Add(participant);
        tournament.currentParticipants++;
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowSuccess("Tournament", 
                "Successfully registered for " + tournament.name + "!");
        }
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"tournament_id", tournament.tournamentId},
                {"tournament_name", tournament.name},
                {"entry_fee", tournament.entryFee},
                {"entry_currency", tournament.entryFeeCurrency}
            };
            AnalyticsManager.Instance.SendEvent("tournament_joined", parameters);
        }
    }
    
    void CreateTournamentListUI()
    {
        if (tournamentListContainer == null || tournamentItemPrefab == null) return;
        
        // Clear existing items
        foreach (Transform child in tournamentListContainer)
        {
            Destroy(child.gameObject);
        }
        
        // Create UI for each tournament
        foreach (Tournament tournament in activeTournaments)
        {
            GameObject tournamentObject = Instantiate(tournamentItemPrefab, tournamentListContainer);
            TournamentItemUI tournamentUI = tournamentObject.GetComponent<TournamentItemUI>();
            
            if (tournamentUI != null)
            {
                tournamentUI.Initialize(tournament);
            }
        }
    }
    
    public void ShowTournamentPanel()
    {
        if (tournamentPanel != null)
        {
            tournamentPanel.SetActive(true);
            CreateTournamentListUI();
        }
    }
    
    public void HideTournamentPanel()
    {
        if (tournamentPanel != null)
        {
            tournamentPanel.SetActive(false);
        }
    }
    
    public void ShowTournamentDetails(Tournament tournament)
    {
        currentTournament = tournament;
        
        if (tournamentDetailsPanel != null)
        {
            tournamentDetailsPanel.SetActive(true);
            CreateBracketUI();
        }
    }
    
    public void HideTournamentDetails()
    {
        if (tournamentDetailsPanel != null)
        {
            tournamentDetailsPanel.SetActive(false);
        }
        currentTournament = null;
    }
    
    void CreateBracketUI()
    {
        if (bracketContainer == null || bracketMatchPrefab == null || currentTournament == null) return;
        
        // Clear existing matches
        foreach (Transform child in bracketContainer)
        {
            Destroy(child.gameObject);
        }
        
        // Create sample bracket for demo
        if (currentTournament.bracket == null)
        {
            currentTournament.bracket = new TournamentBracket
            {
                matches = new List<TournamentMatch>(),
                currentRound = 1,
                totalRounds = 3,
                isSingleElimination = true
            };
            
            // Create sample matches
            for (int i = 0; i < 4; i++)
            {
                TournamentMatch match = new TournamentMatch
                {
                    matchId = "match_" + i,
                    player1Name = "Player " + (i * 2 + 1),
                    player2Name = "Player " + (i * 2 + 2),
                    round = 1,
                    status = TournamentMatch.MatchStatus.Scheduled,
                    scheduledTime = System.DateTime.Now.AddHours(i + 1)
                };
                currentTournament.bracket.matches.Add(match);
            }
        }
        
        // Create UI for each match
        foreach (TournamentMatch match in currentTournament.bracket.matches)
        {
            GameObject matchObject = Instantiate(bracketMatchPrefab, bracketContainer);
            TournamentMatchUI matchUI = matchObject.GetComponent<TournamentMatchUI>();
            
            if (matchUI != null)
            {
                matchUI.Initialize(match);
            }
        }
    }
    
    // Getter methods
    public List<Tournament> GetActiveTournaments()
    {
        return new List<Tournament>(activeTournaments);
    }
    
    public List<Tournament> GetCompletedTournaments()
    {
        return new List<Tournament>(completedTournaments);
    }
    
    public Tournament GetTournamentById(string id)
    {
        Tournament tournament = activeTournaments.Find(t => t.tournamentId == id);
        if (tournament == null)
        {
            tournament = completedTournaments.Find(t => t.tournamentId == id);
        }
        return tournament;
    }
    
    public bool IsPlayerInTournament(Tournament tournament)
    {
        string playerId = SystemInfo.deviceUniqueIdentifier;
        return tournament.participants.Exists(p => p.playerId == playerId);
    }
    
    public bool AreTournamentsEnabled()
    {
        return enableTournaments;
    }
    
    public void SetTournamentsEnabled(bool enabled)
    {
        enableTournaments = enabled;
    }
}

public enum TournamentType
{
    Daily,
    Weekly,
    Monthly,
    Special,
    Seasonal
}

public enum TournamentStatus
{
    Upcoming,
    Open,
    InProgress,
    Completed,
    Cancelled
}