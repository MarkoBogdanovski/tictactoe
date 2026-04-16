using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using XOTicTacToe.Data;
using XOTicTacToe.Game;

namespace XOTicTacToe.Services
{
    public sealed class GameServices
    {
        private LeaderboardEntry pendingLeaderboardEntry;

        public PersistentGameData Data { get; }
        public PersistenceService Persistence { get; }
        public SessionState Session { get; }
        public AudioService Audio { get; }

        public GameServices(MonoBehaviour coroutineHost)
        {
            Persistence = new PersistenceService();
            Data = Persistence.Load();
            Session = new SessionState(Data.session.playerOneName, Data.session.playerTwoName, Data.session.selectedThemeId);
            Audio = new AudioService(coroutineHost, Data.settings);
        }

        public AggregateStats GetAggregateStats() => Data.aggregateStats;

        public IEnumerable<LeaderboardEntry> GetTopLeaderboardEntries(int count)
        {
            return Data.leaderboard
                .OrderBy(entry => entry.movesToWin)
                .ThenBy(entry => entry.durationSeconds)
                .Take(count);
        }

        public void UpdateSession(string playerOneName, string playerTwoName, string themeId)
        {
            Session.PlayerOneName = string.IsNullOrWhiteSpace(playerOneName) ? "Player 1" : playerOneName.Trim();
            Session.PlayerTwoName = string.IsNullOrWhiteSpace(playerTwoName) ? "Player 2" : playerTwoName.Trim();
            Session.ThemeId = string.IsNullOrWhiteSpace(themeId) ? "classic" : themeId.Trim();

            Data.session.playerOneName = Session.PlayerOneName;
            Data.session.playerTwoName = Session.PlayerTwoName;
            Data.session.selectedThemeId = Session.ThemeId;
            Save();
        }

        public void SetMusicEnabled(bool enabled)
        {
            Data.settings.musicEnabled = enabled;
            Audio.ApplySettings(Data.settings);
            Save();
        }

        public void SetSfxEnabled(bool enabled)
        {
            Data.settings.sfxEnabled = enabled;
            Audio.ApplySettings(Data.settings);
            Save();
        }

        public void RecordMatch(MatchResult result, float durationSeconds, int playerOneMoves, int playerTwoMoves)
        {
            Data.aggregateStats.totalGamesPlayed++;
            Data.aggregateStats.totalGameDurationSeconds += durationSeconds;

            switch (result)
            {
                case MatchResult.PlayerOneWin:
                    Data.aggregateStats.playerOneWins++;
                    RegisterUserMatch(Session.PlayerOneName, true, false, durationSeconds, playerOneMoves);
                    RegisterUserMatch(Session.PlayerTwoName, false, false, durationSeconds, 0);
                    AddLeaderboardEntry(Session.PlayerOneName, Session.PlayerTwoName, playerOneMoves, durationSeconds);
                    break;
                case MatchResult.PlayerTwoWin:
                    Data.aggregateStats.playerTwoWins++;
                    RegisterUserMatch(Session.PlayerOneName, false, false, durationSeconds, 0);
                    RegisterUserMatch(Session.PlayerTwoName, true, false, durationSeconds, playerTwoMoves);
                    AddLeaderboardEntry(Session.PlayerTwoName, Session.PlayerOneName, playerTwoMoves, durationSeconds);
                    break;
                case MatchResult.Draw:
                    Data.aggregateStats.draws++;
                    RegisterUserMatch(Session.PlayerOneName, false, true, durationSeconds, 0);
                    RegisterUserMatch(Session.PlayerTwoName, false, true, durationSeconds, 0);
                    break;
            }

            Save();
        }

        public void Save()
        {
            Persistence.Save(Data);
        }

        private void RegisterUserMatch(string userName, bool won, bool draw, float durationSeconds, int movesToWin)
        {
            UserStatsRecord record = Data.userStats.FirstOrDefault(entry => string.Equals(entry.userName, userName, StringComparison.OrdinalIgnoreCase));
            if (record == null)
            {
                record = new UserStatsRecord { userName = userName };
                Data.userStats.Add(record);
            }

            record.gamesPlayed++;
            record.totalDurationSeconds += durationSeconds;

            if (won)
            {
                record.wins++;
                record.fewestMovesToWin = Mathf.Min(record.fewestMovesToWin, movesToWin);
                record.fastestWinSeconds = Mathf.Min(record.fastestWinSeconds, durationSeconds);
            }

            if (draw)
            {
                record.draws++;
            }
        }

        private void AddLeaderboardEntry(string winnerName, string opponentName, int movesToWin, float durationSeconds)
        {
            LeaderboardEntry entry = new LeaderboardEntry
            {
                winnerName = winnerName,
                opponentName = opponentName,
                movesToWin = movesToWin,
                durationSeconds = durationSeconds,
                themeId = Session.ThemeId,
                playedAtUtc = DateTime.UtcNow.ToString("O")
            };

            Data.leaderboard.Add(entry);
            Data.leaderboard = Data.leaderboard
                .OrderBy(item => item.movesToWin)
                .ThenBy(item => item.durationSeconds)
                .Take(25)
                .ToList();
            pendingLeaderboardEntry = entry;
        }

        public IEnumerator TryPushLatestLeaderboardEntry()
        {
            if (!Data.remoteDatabase.pushLeaderboardEntries || string.IsNullOrWhiteSpace(Data.remoteDatabase.leaderboardEndpoint) || pendingLeaderboardEntry == null)
            {
                yield break;
            }

            byte[] payload = System.Text.Encoding.UTF8.GetBytes(JsonUtility.ToJson(pendingLeaderboardEntry));
            using (UnityWebRequest request = new UnityWebRequest(Data.remoteDatabase.leaderboardEndpoint, UnityWebRequest.kHttpVerbPOST))
            {
                request.uploadHandler = new UploadHandlerRaw(payload);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                if (!string.IsNullOrWhiteSpace(Data.remoteDatabase.apiKey))
                {
                    request.SetRequestHeader("x-api-key", Data.remoteDatabase.apiKey);
                }

                yield return request.SendWebRequest();
            }

            pendingLeaderboardEntry = null;
        }
    }

    public sealed class SessionState
    {
        public SessionState(string playerOneName, string playerTwoName, string themeId)
        {
            PlayerOneName = playerOneName;
            PlayerTwoName = playerTwoName;
            ThemeId = themeId;
        }

        public string PlayerOneName { get; set; }
        public string PlayerTwoName { get; set; }
        public string ThemeId { get; set; }
    }
}
