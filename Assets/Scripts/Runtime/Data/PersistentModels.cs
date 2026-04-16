using System;
using System.Collections.Generic;

namespace XOTicTacToe.Data
{
    [Serializable]
    public class PersistentGameData
    {
        public AppSettings settings = new AppSettings();
        public AggregateStats aggregateStats = new AggregateStats();
        public List<UserStatsRecord> userStats = new List<UserStatsRecord>();
        public List<LeaderboardEntry> leaderboard = new List<LeaderboardEntry>();
        public SessionPreferences session = new SessionPreferences();
        public RemoteDatabaseConfig remoteDatabase = new RemoteDatabaseConfig();
    }

    [Serializable]
    public class AppSettings
    {
        public bool musicEnabled = true;
        public bool sfxEnabled = true;
    }

    [Serializable]
    public class AggregateStats
    {
        public int totalGamesPlayed;
        public int playerOneWins;
        public int playerTwoWins;
        public int draws;
        public float totalGameDurationSeconds;

        public float AverageDurationSeconds =>
            totalGamesPlayed <= 0 ? 0f : totalGameDurationSeconds / totalGamesPlayed;
    }

    [Serializable]
    public class UserStatsRecord
    {
        public string userName;
        public int gamesPlayed;
        public int wins;
        public int draws;
        public float totalDurationSeconds;
        public int fewestMovesToWin = int.MaxValue;
        public float fastestWinSeconds = float.MaxValue;
    }

    [Serializable]
    public class LeaderboardEntry
    {
        public string winnerName;
        public string opponentName;
        public int movesToWin;
        public float durationSeconds;
        public string themeId;
        public string playedAtUtc;
    }

    [Serializable]
    public class SessionPreferences
    {
        public string playerOneName = "Player 1";
        public string playerTwoName = "Player 2";
        public string selectedThemeId = "classic";
    }

    [Serializable]
    public class RemoteDatabaseConfig
    {
        public string leaderboardEndpoint = "";
        public string apiKey = "";
        public bool pushLeaderboardEntries;
    }
}
