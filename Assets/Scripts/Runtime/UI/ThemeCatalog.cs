using UnityEngine;

namespace XOTicTacToe.UI
{
    public struct ThemePalette
    {
        public ThemePalette(string id, string displayName, Color backgroundA, Color backgroundB, Color playerOneColor, Color playerTwoColor)
        {
            Id = id;
            DisplayName = displayName;
            BackgroundA = backgroundA;
            BackgroundB = backgroundB;
            PlayerOneColor = playerOneColor;
            PlayerTwoColor = playerTwoColor;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public Color BackgroundA { get; }
        public Color BackgroundB { get; }
        public Color PlayerOneColor { get; }
        public Color PlayerTwoColor { get; }
    }

    public static class ThemeCatalog
    {
        public static readonly ThemePalette[] Themes =
        {
            new ThemePalette("classic", "Classic", new Color(0.06f, 0.1f, 0.18f), new Color(0.12f, 0.2f, 0.34f), new Color(0.95f, 0.42f, 0.28f), new Color(0.28f, 0.82f, 0.92f)),
            new ThemePalette("sunset", "Sunset", new Color(0.18f, 0.08f, 0.16f), new Color(0.34f, 0.12f, 0.2f), new Color(0.98f, 0.62f, 0.26f), new Color(0.95f, 0.86f, 0.44f)),
            new ThemePalette("mint", "Mint", new Color(0.06f, 0.16f, 0.14f), new Color(0.12f, 0.28f, 0.24f), new Color(0.69f, 0.96f, 0.72f), new Color(0.38f, 0.86f, 0.76f))
        };

        public static ThemePalette Resolve(string id)
        {
            foreach (ThemePalette theme in Themes)
            {
                if (theme.Id == id)
                {
                    return theme;
                }
            }

            return Themes[0];
        }
    }
}
