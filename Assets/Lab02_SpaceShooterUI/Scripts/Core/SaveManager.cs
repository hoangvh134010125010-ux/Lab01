using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
namespace Lab02
{
    public static class SaveManager
    {
        private const string KEY_HIGH_SCORE = "Lab02_HighScore";
        private const string KEY_THEME_INDEX = "Lab02_ThemeIndex";
        private const string KEY_MUSIC_ENABLED = "Lab02_MusicEnabled";

        public static int GetHighScore()
        {
            return PlayerPrefs.GetInt(KEY_HIGH_SCORE, 0);
        }
        public static bool TrySaveHighScore(int score)
        {
            if (score <= GetHighScore()) return false;
            
            PlayerPrefs.SetInt(KEY_HIGH_SCORE, score);
            PlayerPrefs.Save();
            return true;
        }
        public static int GetThemeIndex()
        {
            return PlayerPrefs.GetInt(KEY_THEME_INDEX, 0);
        }
        public static void SaveThemeIndex(int themeIndex)
        {
            PlayerPrefs.SetInt(KEY_THEME_INDEX, themeIndex);
            PlayerPrefs.Save();
        }
        public static bool GetMusicEnabled()
        {
            return PlayerPrefs.GetInt(KEY_MUSIC_ENABLED, 1) == 1;
        }
        public static void SaveMusicEnabled(bool isEnabled)
        {
            PlayerPrefs.SetInt(KEY_MUSIC_ENABLED, isEnabled ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}
