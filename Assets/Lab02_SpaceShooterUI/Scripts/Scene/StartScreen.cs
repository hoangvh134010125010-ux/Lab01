using TMPro;
using UnityEngine;

namespace Lab02
{
    public class StartScreen : MonoBehaviour
    {
        [SerializeField] private TMP_Text _highScoreTxt;
        [SerializeField] private SettingPopup _settingPopup;

        private void Start()
        {
            Time.timeScale = 1f;

            if (_settingPopup != null)
            {
                _settingPopup.gameObject.SetActive(false);
            }

            if (_highScoreTxt != null)
            {
                _highScoreTxt.text = $"BEST: {SaveManager.GetHighScore()}";
            }
        }

        public void OnPressPlayBtn()
        {
            SceneTransitionManager.LoadSceneWithLoading(SceneTransitionManager.GAME_SCENE);
        }

        public void OnPressSettingsBtn()
        {
            if (_settingPopup != null)
            {
                _settingPopup.OpenPopup();
            }
        }
    }
}