using TMPro;
using UnityEngine;

namespace Lab02
{
    public class SettingPopup : BasePopup
    {
        [SerializeField] private TMP_Text _musicStateTxt;
        [SerializeField] private TMP_Text _themeNameTxt;

        public override void OpenPopup()
        {
            base.OpenPopup();
            RefreshUI();
        }

        public void OnPressThemeBtn(int themeIndex)
        {
            if (ThemeManager.Instance == null) return;

            ThemeManager.Instance.SetTheme(themeIndex);
            RefreshUI();
        }

        public void OnPressMusicBtn()
        {
            if (AudioManager.Instance == null) return;

            AudioManager.Instance.ToggleMusic();
            RefreshUI();
        }

        public void OnPressCloseBtn()
        {
            ClosePopup();
        }

        private void RefreshUI()
        {
            if (_musicStateTxt != null && AudioManager.Instance != null)
            {
                _musicStateTxt.text = AudioManager.Instance.IsMusicEnabled ? "MUSIC: ON" : "MUSIC: OFF";
            }

            if (_themeNameTxt != null && ThemeManager.Instance != null && ThemeManager.Instance.CurrentTheme != null)
            {
                _themeNameTxt.text = $"THEME: {ThemeManager.Instance.CurrentTheme.ThemeName}";
            }
        }
    }
}