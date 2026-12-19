using System;
using UnityEngine;

namespace Lab02
{
    public class PausePopup : BasePopup
    {
        public event Action onResumed;

        public void OnPressResumeBtn()
        {
            Time.timeScale = 1f;
            ClosePopup();
            onResumed?.Invoke();
        }

        public void OnPressReplayBtn()
        {
            SceneTransitionManager.LoadSceneDirect(SceneTransitionManager.GAME_SCENE);
        }

        public void OnPressHomeBtn()
        {
            SceneTransitionManager.LoadSceneDirect(SceneTransitionManager.START_SCENE);
        }
    }
}