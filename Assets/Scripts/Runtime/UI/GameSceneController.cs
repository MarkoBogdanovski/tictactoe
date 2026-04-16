using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using XOTicTacToe.Core;
using XOTicTacToe.Game;

namespace XOTicTacToe.UI
{
    public sealed class GameSceneController : MonoBehaviour
    {
        private readonly TicTacToeMatch match = new TicTacToeMatch();
        private readonly Button[] cellButtons = new Button[9];
        private readonly Text[] cellTexts = new Text[9];

        private Canvas canvas;
        private RectTransform popupLayer;
        private RectTransform contentRoot;
        private RectTransform boardRoot;
        private RectTransform hudRow;
        private Text timerText;
        private Text moveText;
        private Text turnText;
        private Text overlayText;
        private Image strikeLine;
        private Vector2 lastScreenSize;
        private ThemePalette theme;
        private bool matchRecorded;

        private void Start()
        {
            theme = ThemeCatalog.Resolve(AppBootstrap.Services.Session.ThemeId);
            Build();
            StartCoroutine(ShowOverlay($"{AppBootstrap.Services.Session.PlayerOneName} starts"));
        }

        private void Update()
        {
            match.Tick(Time.deltaTime);
            timerText.text = $"Time {FormatTime(match.DurationSeconds)}";
            moveText.text = $"{AppBootstrap.Services.Session.PlayerOneName}: {match.PlayerOneMoves}  |  {AppBootstrap.Services.Session.PlayerTwoName}: {match.PlayerTwoMoves}";
            turnText.text = match.Result == MatchResult.InProgress
                ? (match.CurrentPlayer == CellState.PlayerOne ? $"{AppBootstrap.Services.Session.PlayerOneName}'s Turn" : $"{AppBootstrap.Services.Session.PlayerTwoName}'s Turn")
                : "Match Complete";

            Vector2 screenSize = new Vector2(Screen.width, Screen.height);
            if (screenSize != lastScreenSize)
            {
                lastScreenSize = screenSize;
                ApplyResponsiveLayout();
            }
        }

        private void Build()
        {
            canvas = UIFactory.CreateRootCanvas("GameCanvas");
            popupLayer = UIFactory.CreatePanel(canvas.transform, "Popups", Color.clear, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            UIFactory.CreatePanel(canvas.transform, "Background", theme.BackgroundA, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            UIFactory.CreatePanel(canvas.transform, "GlowLeft", new Color(theme.PlayerOneColor.r, theme.PlayerOneColor.g, theme.PlayerOneColor.b, 0.18f), new Vector2(-0.1f, 0.4f), new Vector2(0.42f, 1.05f), Vector2.zero, Vector2.zero);
            UIFactory.CreatePanel(canvas.transform, "GlowRight", new Color(theme.PlayerTwoColor.r, theme.PlayerTwoColor.g, theme.PlayerTwoColor.b, 0.18f), new Vector2(0.58f, -0.05f), new Vector2(1.1f, 0.6f), Vector2.zero, Vector2.zero);

            contentRoot = UIFactory.CreatePanel(canvas.transform, "Content", Color.clear, new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.95f), Vector2.zero, Vector2.zero);

            hudRow = UIFactory.CreatePanel(contentRoot, "Hud", new Color(1f, 1f, 1f, 0.08f), new Vector2(0f, 0.86f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
            HorizontalLayoutGroup hudLayout = UIFactory.AddHorizontalLayout(hudRow.gameObject, 16f);
            hudLayout.padding = new RectOffset(22, 22, 22, 22);
            timerText = UIFactory.CreateText(hudRow, "Timer", "Time 00:00", 30, Color.white, TextAnchor.MiddleLeft);
            moveText = UIFactory.CreateText(hudRow, "Moves", "", 30, Color.white, TextAnchor.MiddleCenter);
            turnText = UIFactory.CreateText(hudRow, "Turn", "", 30, Color.white, TextAnchor.MiddleRight);
            Button settingsButton = UIFactory.CreateButton(hudRow, "Settings", "Settings", new Color(1f, 1f, 1f, 0.12f), Color.white, ShowSettingsPopup);
            UIFactory.SetSize(settingsButton.GetComponent<RectTransform>(), 220f, 90f);

            boardRoot = UIFactory.CreatePanel(contentRoot, "Board", new Color(1f, 1f, 1f, 0.08f), new Vector2(0.1f, 0.18f), new Vector2(0.9f, 0.8f), Vector2.zero, Vector2.zero);
            GridLayoutGroup grid = boardRoot.gameObject.AddComponent<GridLayoutGroup>();
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 3;
            grid.spacing = new Vector2(18f, 18f);
            grid.padding = new RectOffset(22, 22, 22, 22);

            for (int i = 0; i < 9; i++)
            {
                int index = i;
                Button button = UIFactory.CreateButton(boardRoot, $"Cell{i}", "", new Color(1f, 1f, 1f, 0.12f), Color.white, () => OnCellClicked(index));
                Text text = button.GetComponentInChildren<Text>();
                text.fontSize = 120;
                text.resizeTextForBestFit = false;
                cellButtons[i] = button;
                cellTexts[i] = text;
            }

            strikeLine = UIFactory.CreatePanel(contentRoot, "Strike", theme.PlayerOneColor, new Vector2(0f, 0f), new Vector2(0f, 0f), Vector2.zero, Vector2.zero).GetComponent<Image>();
            strikeLine.gameObject.SetActive(false);
            strikeLine.rectTransform.pivot = new Vector2(0f, 0.5f);

            RectTransform overlay = UIFactory.CreatePanel(canvas.transform, "Overlay", Color.clear, new Vector2(0.2f, 0.4f), new Vector2(0.8f, 0.6f), Vector2.zero, Vector2.zero);
            CanvasGroup overlayGroup = overlay.gameObject.AddComponent<CanvasGroup>();
            overlayGroup.alpha = 0f;
            overlayText = UIFactory.CreateText(overlay, "OverlayLabel", "", 72, Color.white, TextAnchor.MiddleCenter);
            overlayText.resizeTextForBestFit = true;
            overlayText.resizeTextMaxSize = 72;
            overlayText.resizeTextMinSize = 34;

            lastScreenSize = new Vector2(Screen.width, Screen.height);
            ApplyResponsiveLayout();
        }

        private void ApplyResponsiveLayout()
        {
            bool landscape = Screen.width > Screen.height;
            if (landscape)
            {
                hudRow.anchorMin = new Vector2(0f, 0f);
                hudRow.anchorMax = new Vector2(0.34f, 1f);
                hudRow.offsetMax = new Vector2(-18f, 0f);
                boardRoot.anchorMin = new Vector2(0.38f, 0.1f);
                boardRoot.anchorMax = new Vector2(0.98f, 0.9f);
            }
            else
            {
                hudRow.anchorMin = new Vector2(0f, 0.86f);
                hudRow.anchorMax = new Vector2(1f, 1f);
                hudRow.offsetMax = Vector2.zero;
                boardRoot.anchorMin = new Vector2(0.08f, 0.18f);
                boardRoot.anchorMax = new Vector2(0.92f, 0.8f);
            }

            float estimatedWidth = contentRoot.rect.width * (boardRoot.anchorMax.x - boardRoot.anchorMin.x);
            float width = Mathf.Max(450f, estimatedWidth - 44f);
            float cellSize = (width - 36f) / 3f;
            boardRoot.GetComponent<GridLayoutGroup>().cellSize = new Vector2(cellSize, cellSize);
            LayoutRebuilder.ForceRebuildLayoutImmediate(contentRoot);
        }

        private void OnCellClicked(int index)
        {
            if (!match.TryPlaceMark(index))
            {
                return;
            }

            AppBootstrap.Services.Audio.PlayPlace();
            CellState placed = match.GetCell(index);
            cellTexts[index].text = placed == CellState.PlayerOne ? "X" : "O";
            cellTexts[index].color = placed == CellState.PlayerOne ? theme.PlayerOneColor : theme.PlayerTwoColor;
            MiniTween.ScaleTo(this, cellButtons[index].GetComponent<RectTransform>(), new Vector3(0.72f, 0.72f, 1f), Vector3.one, 0.18f);

            if (match.Result == MatchResult.InProgress)
            {
                return;
            }

            if (match.Result != MatchResult.Draw)
            {
                ShowWinningStrike();
            }

            if (!matchRecorded)
            {
                matchRecorded = true;
                AppBootstrap.Services.RecordMatch(match.Result, match.DurationSeconds, match.PlayerOneMoves, match.PlayerTwoMoves);
                StartCoroutine(AppBootstrap.Services.TryPushLatestLeaderboardEntry());
            }

            StartCoroutine(ShowOverlay(GetResultText()));
            StartCoroutine(ShowGameOverPopup());
        }

        private void ShowWinningStrike()
        {
            AppBootstrap.Services.Audio.PlayWin();
            strikeLine.gameObject.SetActive(true);
            strikeLine.color = match.Result == MatchResult.PlayerOneWin ? theme.PlayerOneColor : theme.PlayerTwoColor;

            for (int i = 0; i < 3; i++)
            {
                cellButtons[match.GetWinningCellIndex(i)].GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.24f);
            }

            Vector2 start = GetCellCenter(match.GetWinningCellIndex(0));
            Vector2 end = GetCellCenter(match.GetWinningCellIndex(2));
            Vector2 delta = end - start;
            float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;

            RectTransform rect = strikeLine.rectTransform;
            rect.anchoredPosition = start;
            rect.localRotation = Quaternion.Euler(0f, 0f, angle);
            rect.sizeDelta = new Vector2(0f, 14f);
            MiniTween.FillSize(this, rect, new Vector2(0f, 14f), new Vector2(delta.magnitude, 14f), 0.28f);
        }

        private Vector2 GetCellCenter(int index)
        {
            RectTransform rect = cellButtons[index].GetComponent<RectTransform>();
            Vector3[] corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            Vector3 centerWorld = (corners[0] + corners[2]) * 0.5f;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(contentRoot, RectTransformUtility.WorldToScreenPoint(null, centerWorld), null, out Vector2 localPoint);
            return localPoint;
        }

        private IEnumerator ShowOverlay(string message)
        {
            overlayText.text = message;
            CanvasGroup group = overlayText.GetComponentInParent<CanvasGroup>();
            MiniTween.FadeCanvasGroup(this, group, group.alpha, 1f, 0.14f);
            yield return new WaitForSecondsRealtime(0.9f);
            MiniTween.FadeCanvasGroup(this, group, 1f, 0f, 0.22f);
        }

        private IEnumerator ShowGameOverPopup()
        {
            yield return new WaitForSecondsRealtime(0.35f);
            AppBootstrap.Services.Audio.PlayPopup();

            RectTransform dimmer = UIFactory.CreatePanel(popupLayer, "GameOverDimmer", new Color(0f, 0f, 0f, 0.72f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            CanvasGroup group = dimmer.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;

            RectTransform card = UIFactory.CreatePanel(dimmer, "Card", new Color(0.08f, 0.12f, 0.2f, 0.98f), new Vector2(0.16f, 0.28f), new Vector2(0.84f, 0.72f), Vector2.zero, Vector2.zero);
            card.localScale = new Vector3(0.88f, 0.88f, 1f);
            VerticalLayoutGroup layout = UIFactory.AddVerticalLayout(card.gameObject, 18f, TextAnchor.UpperCenter);
            layout.padding = new RectOffset(24, 24, 28, 28);

            Text result = UIFactory.CreateText(card, "Result", GetResultText(), 58, Color.white, TextAnchor.MiddleCenter);
            UIFactory.SetSize(result.rectTransform, 0f, 90f);
            Text duration = UIFactory.CreateText(card, "Duration", $"Match Duration: {FormatTime(match.DurationSeconds)}", 34, new Color(1f, 1f, 1f, 0.75f), TextAnchor.MiddleCenter);
            UIFactory.SetSize(duration.rectTransform, 0f, 56f);
            Text ranking = UIFactory.CreateText(card, "Ranking", GetRankingSummary(), 30, new Color(1f, 1f, 1f, 0.72f), TextAnchor.MiddleCenter);
            UIFactory.SetSize(ranking.rectTransform, 0f, 86f);

            RectTransform row = UIFactory.CreatePanel(card, "Actions", Color.clear, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            HorizontalLayoutGroup actionLayout = UIFactory.AddHorizontalLayout(row.gameObject, 18f);
            Button retryButton = UIFactory.CreateButton(row, "Retry", "Retry", theme.PlayerOneColor, theme.BackgroundA, () => SceneManager.LoadScene("GameScene"));
            Button exitButton = UIFactory.CreateButton(row, "Exit", "Exit", new Color(1f, 1f, 1f, 0.12f), Color.white, () => SceneManager.LoadScene("PlayScene"));
            UIFactory.SetSize(retryButton.GetComponent<RectTransform>(), 240f, 110f);
            UIFactory.SetSize(exitButton.GetComponent<RectTransform>(), 240f, 110f);

            MiniTween.FadeCanvasGroup(this, group, 0f, 1f, 0.18f);
            MiniTween.ScaleTo(this, card, card.localScale, Vector3.one, 0.2f);
        }

        private string GetRankingSummary()
        {
            if (match.Result == MatchResult.Draw)
            {
                return "No ranking update on draws.";
            }

            int winnerMoves = match.Result == MatchResult.PlayerOneWin ? match.PlayerOneMoves : match.PlayerTwoMoves;
            return $"Recorded ranking entry: {winnerMoves} moves to win. Best wins are sorted by fewest moves, then speed.";
        }

        private void ShowSettingsPopup()
        {
            AppBootstrap.Services.Audio.PlayPopup();
            RectTransform dimmer = UIFactory.CreatePanel(popupLayer, "SettingsDimmer", new Color(0f, 0f, 0f, 0.68f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            RectTransform card = UIFactory.CreatePanel(dimmer, "Card", new Color(0.08f, 0.12f, 0.2f, 0.98f), new Vector2(0.16f, 0.26f), new Vector2(0.84f, 0.74f), Vector2.zero, Vector2.zero);
            VerticalLayoutGroup layout = UIFactory.AddVerticalLayout(card.gameObject, 22f, TextAnchor.UpperLeft);
            layout.padding = new RectOffset(24, 24, 24, 24);

            UIFactory.CreateText(card, "Title", "Settings", 54, Color.white, TextAnchor.MiddleLeft);
            UIFactory.CreateToggle(card, "Music", "Background Music", AppBootstrap.Services.Data.settings.musicEnabled, AppBootstrap.Services.SetMusicEnabled);
            UIFactory.CreateToggle(card, "Sfx", "Sound Effects", AppBootstrap.Services.Data.settings.sfxEnabled, AppBootstrap.Services.SetSfxEnabled);
            Button close = UIFactory.CreateButton(card, "Close", "Close", new Color(1f, 1f, 1f, 0.12f), Color.white, () => Destroy(dimmer.gameObject));
            UIFactory.SetSize(close.GetComponent<RectTransform>(), 220f, 100f);
        }

        private string GetResultText()
        {
            return match.Result switch
            {
                MatchResult.PlayerOneWin => $"{AppBootstrap.Services.Session.PlayerOneName} Wins",
                MatchResult.PlayerTwoWin => $"{AppBootstrap.Services.Session.PlayerTwoName} Wins",
                MatchResult.Draw => "Draw",
                _ => string.Empty
            };
        }

        private static string FormatTime(float seconds)
        {
            TimeSpan span = TimeSpan.FromSeconds(seconds);
            return $"{span.Minutes:00}:{span.Seconds:00}";
        }
    }
}
