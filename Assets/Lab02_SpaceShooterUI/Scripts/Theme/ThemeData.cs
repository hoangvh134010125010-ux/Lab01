using UnityEngine;

namespace Lab02
{
    [System.Serializable]
    public class ThemeData
    {
        public string ThemeName = "Cyber Blue";
        public Color BackgroundColor = new Color(0.05f, 0.08f, 0.16f, 1f);
        public Color PanelColor = new Color(0.10f, 0.15f, 0.28f, 0.96f);
        public Color PrimaryButtonColor = new Color(0.18f, 0.56f, 0.96f, 1f);
        public Color AccentColor = new Color(0.20f, 0.90f, 0.85f, 1f);
        public Color TextPrimaryColor = Color.white;
        public Color TextSecondaryColor = new Color(0.75f, 0.85f, 0.95f, 1f);
    }
}