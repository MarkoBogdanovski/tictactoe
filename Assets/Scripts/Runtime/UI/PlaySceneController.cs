using System;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using XOTicTacToe.Core;
using XOTicTacToe.Data;
using XOTicTacToe.Services;

namespace XOTicTacToe.UI
{
    public sealed class PlaySceneController : MonoBehaviour
    {
        private Canvas canvas;
        private RectTransform popupLayer;
        private ThemePalette selectedTheme;

        private void Start()
        {
            selectedTheme = ThemeCatalog.Resolve(AppBootstrap.Services.Session.ThemeId);
            Build();
        }

        private void Build()
        {
            canvas = UIFactory.CreateRootCanvas("PlayCanvas");
            popupLayer = UIFactory.CreatePanel(canvas.transform, "Popups", Color.clear, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            UIFactory.CreatePanel(canvas.transform, "Background", selectedTheme.BackgroundA, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            UIFactory.CreatePanel(canvas.transform, "GlowLeft", new Color(1f, 0.54f, 0.26f, 0.24f), new Vector2(-0.1f, 0.35f), new Vector2(0.45f, 0.9f), Vector2.zero, Vector2.zero);
            UIFactory.CreatePanel(canvas.transform, "GlowRight", new Color(0.24f, 0.86f, 1f, 0.18f), new Vector2(0.55f, 0.1f), new Vector2(1.1f, 0.65f), Vector2.zero, Vector2.zero);

            RectTransform content = UIFactory.CreatePanel(canvas.transform, "Content", Color.clear, new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.92f), Vector2.zero, Vector2.zero);
            VerticalLayoutGroup layout = UIFactory.AddVerticalLayout(content.gameObject, 28f, TextAnchor.MiddleCenter);
            layout.padding = new RectOffset(30, 30, 80, 80);

            Text title = UIFactory.CreateText(content, "Title", "TIC TAC TOE", 92, Color.white, TextAnchor.MiddleCenter);
            UIFactory.SetSize(title.rectTransform, 0f, 120f);
            Text subtitle = UIFactory.CreateText(content, "Subtitle", "Local multiplayer, persistent stats, theme selection, rankings, and profile-based score tracking.", 34, new Color(1f, 1f, 1f, 0.78f), TextAnchor.MiddleCenter);
            UIFactory.SetSize(subtitle.rectTransform, 0f, 120f);

            CreateMenuButton(content, "Play", new Color(0.95f, 0.42f, 0.28f), ShowThemePopup);
            CreateMenuButton(content, "Stats", new Color(0.2f, 0.56f, 0.91f), ShowStatsPopup);
            CreateMenuButton(content, "Settings", new Color(0.22f, 0.74f, 0.48f), ShowSettingsPopup);
            CreateMenuButton(content, "Exit", new Color(0.48f, 0.22f, 0.24f), ShowExitPopup);

            Text summary = UIFactory.CreateText(content, "Summary", $"{AppBootstrap.Services.Session.PlayerOneName} vs {AppBootstrap.Services.Session.PlayerTwoName}  |  Theme: {selectedTheme.DisplayName}", 28, new Color(1f, 1f, 1f, 0.62f), TextAnchor.MiddleCenter);
            UIFactory.SetSize(summary.rectTransform, 0f, 44f);
        }

        private void CreateMenuButton(Transform parent, string label, Color color, Action onClick)
        {
            Button button = UIFactory.CreateButton(parent, $"{label}Button", label, color, Color.white, () =>
            {
                AppBootstrap.Services.Audio.PlayButton();
                onClick?.Invoke();
            });
            UIFactory.SetSize(button.GetComponent<RectTransform>(), 0f, 130f);
        }

        private void ShowThemePopup()
        {
            PopupHandle popup = CreatePopup("Choose Theme", "Select the board theme and edit the local player names before starting.");
            GameServices services = AppBootstrap.Services;

            VerticalLayoutGroup layout = UIFactory.AddVerticalLayout(popup.Content.gameObject, 20f, TextAnchor.UpperCenter);
            layout.padding = new RectOffset(20, 20, 20, 20);

            InputField playerOneField = UIFactory.CreateInputField(popup.Content, "Player 1", services.Session.PlayerOneName);
            UIFactory.SetSize(playerOneField.GetComponent<RectTransform>(), 0f, 110f);
            InputField playerTwoField = UIFactory.CreateInputField(popup.Content, "Player 2", services.Session.PlayerTwoName);
            UIFactory.SetSize(playerTwoField.GetComponent<RectTransform>(), 0f, 110f);

            RectTransform themeRow = UIFactory.CreatePanel(popup.Content, "ThemeRow", Color.clear, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            HorizontalLayoutGroup themeLayout = UIFactory.AddHorizontalLayout(themeRow.gameObject, 16f);
            foreach (ThemePalette theme in ThemeCatalog.Themes)
            {
                Button button = UIFactory.CreateButton(themeRow, theme.DisplayName, theme.DisplayName, theme.BackgroundB, Color.white, () => selectedTheme = theme);
                UIFactory.SetSize(button.GetComponent<RectTransform>(), 220f, 130f);
            }

            RectTransform actionRow = UIFactory.CreatePanel(popup.Content, "Actions", Color.clear, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            HorizontalLayoutGroup actionLayout = UIFactory.AddHorizontalLayout(actionRow.gameObject, 18f);
            Button cancelButton = UIFactory.CreateButton(actionRow, "Cancel", "Cancel", new Color(1f, 1f, 1f, 0.12f), Color.white, popup.Close);
            Button startButton = UIFactory.CreateButton(actionRow, "Start", "Start Match", selectedTheme.PlayerOneColor, selectedTheme.BackgroundA, () =>
            {
                services.UpdateSession(playerOneField.text, playerTwoField.text, selectedTheme.Id);
                SceneManager.LoadScene("GameScene");
            });
            UIFactory.SetSize(cancelButton.GetComponent<RectTransform>(), 220f, 110f);
            UIFactory.SetSize(startButton.GetComponent<RectTransform>(), 320f, 110f);
        }

        private void ShowStatsPopup()
        {
            PopupHandle popup = CreatePopup("Statistics", "Overall play metrics plus the fewest-moves winners leaderboard.");
            AggregateStats stats = AppBootstrap.Services.GetAggregateStats();

            VerticalLayoutGroup layout = UIFactory.AddVerticalLayout(popup.Content.gameObject, 14f, TextAnchor.UpperLeft);
            layout.padding = new RectOffset(24, 24, 24, 24);
            AddInfoRow(popup.Content, $"Total Games Played: {stats.totalGamesPlayed}");
            AddInfoRow(popup.Content, $"Player 1 Wins: {stats.playerOneWins}");
            AddInfoRow(popup.Content, $"Player 2 Wins: {stats.playerTwoWins}");
            AddInfoRow(popup.Content, $"Draws: {stats.draws}");
            AddInfoRow(popup.Content, $"Average Game Duration: {FormatTime(stats.AverageDurationSeconds)}");
            AddInfoRow(popup.Content, "Fewest-Move Rankings:");

            LeaderboardEntry[] entries = AppBootstrap.Services.GetTopLeaderboardEntries(5).ToArray();
            if (entries.Length == 0)
            {
                AddInfoRow(popup.Content, "No leaderboard entries yet.");
            }

            foreach (LeaderboardEntry entry in entries)
            {
                AddInfoRow(popup.Content, $"{entry.winnerName} beat {entry.opponentName} in {entry.movesToWin} moves ({FormatTime(entry.durationSeconds)})");
            }
        }

        private void ShowSettingsPopup()
        {
            PopupHandle popup = CreatePopup("Settings", "Enable or disable background music and sound effects.");
            VerticalLayoutGroup layout = UIFactory.AddVerticalLayout(popup.Content.gameObject, 24f, TextAnchor.UpperLeft);
            layout.padding = new RectOffset(24, 24, 24, 24);

            GameServices services = AppBootstrap.Services;
            UIFactory.CreateToggle(popup.Content, "MusicToggle", "Background Music", services.Data.settings.musicEnabled, services.SetMusicEnabled);
            UIFactory.CreateToggle(popup.Content, "SfxToggle", "Sound Effects", services.Data.settings.sfxEnabled, services.SetSfxEnabled);
        }

        private void ShowExitPopup()
        {
            PopupHandle popup = CreatePopup("Exit Game", "Quit the application?");
            RectTransform row = UIFactory.CreatePanel(popup.Content, "Actions", Color.clear, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            HorizontalLayoutGroup layout = UIFactory.AddHorizontalLayout(row.gameObject, 18f);
            Button stayButton = UIFactory.CreateButton(row, "Stay", "Stay", new Color(1f, 1f, 1f, 0.12f), Color.white, popup.Close);
            Button quitButton = UIFactory.CreateButton(row, "Quit", "Quit", new Color(0.95f, 0.42f, 0.28f), Color.white, () =>
            {
                Application.Quit();
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#endif
            });
            UIFactory.SetSize(stayButton.GetComponent<RectTransform>(), 220f, 110f);
            UIFactory.SetSize(quitButton.GetComponent<RectTransform>(), 220f, 110f);
        }

        private PopupHandle CreatePopup(string title, string message)
        {
            AppBootstrap.Services.Audio.PlayPopup();

            RectTransform dimmer = UIFactory.CreatePanel(popupLayer, "Dimmer", new Color(0f, 0f, 0f, 0.68f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            CanvasGroup dimGroup = dimmer.gameObject.AddComponent<CanvasGroup>();
            dimGroup.alpha = 0f;

            RectTransform card = UIFactory.CreatePanel(dimmer, "Card", new Color(0.08f, 0.12f, 0.2f, 0.98f), new Vector2(0.14f, 0.18f), new Vector2(0.86f, 0.82f), Vector2.zero, Vector2.zero);
            card.localScale = new Vector3(0.86f, 0.86f, 1f);

            RectTransform header = UIFactory.CreatePanel(card, "Header", Color.clear, new Vector2(0f, 0.82f), new Vector2(1f, 1f), new Vector2(24f, -20f), new Vector2(-24f, -24f));
            UIFactory.CreateText(header, "Title", title, 54, Color.white, TextAnchor.UpperLeft);
            RectTransform body = UIFactory.CreatePanel(card, "Body", Color.clear, new Vector2(0f, 0f), new Vector2(1f, 0.82f), new Vector2(24f, 24f), new Vector2(-24f, -18f));
            Text messageText = UIFactory.CreateText(body, "Message", message, 30, new Color(1f, 1f, 1f, 0.78f), TextAnchor.UpperLeft);
            UIFactory.SetSize(messageText.rectTransform, 0f, 96f);

            MiniTween.FadeCanvasGroup(this, dimGroup, 0f, 1f, 0.18f);
            MiniTween.ScaleTo(this, card, card.localScale, Vector3.one, 0.2f);

            return new PopupHandle(body, () =>
            {
                MiniTween.FadeCanvasGroup(this, dimGroup, dimGroup.alpha, 0f, 0.14f, onComplete: () => Destroy(dimmer.gameObject));
            });
        }

        private void AddInfoRow(Transform parent, string text)
        {
            Text row = UIFactory.CreateText(parent, "Info", text, 30, Color.white, TextAnchor.MiddleLeft);
            UIFactory.SetSize(row.rectTransform, 0f, 42f);
        }

        private static string FormatTime(float seconds)
        {
            TimeSpan span = TimeSpan.FromSeconds(seconds);
            return $"{span.Minutes:00}:{span.Seconds:00}";
        }

        private struct PopupHandle
        {
            public PopupHandle(RectTransform content, Action close)
            {
                Content = content;
                Close = close;
            }

            public RectTransform Content { get; }
            public Action Close { get; }
        }
    }
}
