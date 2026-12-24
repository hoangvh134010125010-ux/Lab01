using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lab02
{
    public class ResultPopup : BasePopup
    {
        [SerializeField] private TMP_Text _scoreTxt;
        [SerializeField] private TMP_Text _highScoreTxt;
        [SerializeField] private GameObject _newRecordPanel;

        public void ShowResult(int score, int highScore, bool isNewRecord)
        {
            if (_scoreTxt != null) _scoreTxt.text = $"SCORE: {score}";
            if (_highScoreTxt != null) _highScoreTxt.text = $"BEST: {highScore}";

            if (_newRecordPanel != null)
            {
                _newRecordPanel.SetActive(isNewRecord);
                if (isNewRecord)
                {
                    _newRecordPanel.transform.DOKill();
                    _newRecordPanel.transform.localScale = Vector3.one;
                    _newRecordPanel.transform.DOPunchScale(Vector3.one * 0.2f, 0.45f, 6, 0.5f)
                        .SetUpdate(true);
                }
            }

            OpenPopup();
        }

        public void OnPressReplayBtn()
        {
            SceneTransitionManager.LoadSceneDirect(SceneManager.GetActiveScene().name);
        }

        public void OnPressHomeBtn()
        {
            SceneTransitionManager.LoadSceneDirect(SceneTransitionManager.START_SCENE);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _newRecordPanel?.transform.DOKill();
        }
    }
}