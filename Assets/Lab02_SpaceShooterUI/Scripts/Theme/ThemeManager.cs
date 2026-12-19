using System;
using UnityEngine;

namespace Lab02
{
    public class ThemeManager : MonoBehaviour
    {
        public static ThemeManager Instance { get; private set; }

        [SerializeField] private ThemeData[] _themes;

        public event Action<ThemeData> onThemeChanged;

        public int CurrentThemeIndex { get; private set; }
        public int ThemeCount => _themes != null ? _themes.Length : 0;

        public ThemeData CurrentTheme
        {
            get
            {
                if (_themes == null || _themes.Length == 0) return null;
                return _themes[Mathf.Clamp(CurrentThemeIndex, 0, _themes.Length - 1)];
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (_themes != null && _themes.Length > 0)
            {
                CurrentThemeIndex = Mathf.Clamp(PlayerPrefs.GetInt("ThemeIndex", 0), 0, _themes.Length - 1);
            }
        }

        public void SetTheme(int themeIndex)
        {
            if (_themes == null || _themes.Length == 0) return;

            int validIndex = Mathf.Clamp(themeIndex, 0, _themes.Length - 1);
            CurrentThemeIndex = validIndex;
            PlayerPrefs.SetInt("ThemeIndex", CurrentThemeIndex);
            PlayerPrefs.Save();
            onThemeChanged?.Invoke(CurrentTheme);
        }
    }
}