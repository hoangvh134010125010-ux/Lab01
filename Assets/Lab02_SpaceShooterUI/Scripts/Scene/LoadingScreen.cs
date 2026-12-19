using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Lab02
{
    public class LoadingScreen : MonoBehaviour
    {
        [SerializeField] private Image _progressFill;
        [SerializeField] private TMP_Text _progressTxt;
        [SerializeField] private RectTransform _spinnerIcon;
        [SerializeField] private float _minLoadDuration = 1.5f;

        private void Start()
        {
            Time.timeScale = 1f;

            if (_spinnerIcon != null)
            {
                _spinnerIcon.DORotate(new Vector3(0f, 0f, -360f), 1.2f, RotateMode.FastBeyond360)
                    .SetEase(Ease.Linear)
                    .SetLoops(-1, LoopType.Restart)
                    .SetUpdate(true);
            }

            StartCoroutine(LoadSceneRoutine());
        }

        private IEnumerator LoadSceneRoutine()
        {
            string targetScene = SceneTransitionManager.TARGET_SCENE;
            AsyncOperation loadOperation = SceneManager.LoadSceneAsync(targetScene);
            if (loadOperation == null) yield break;

            loadOperation.allowSceneActivation = false;

            float elapsedTime = 0f;
            float displayProgress = 0f;

            while (!loadOperation.isDone)
            {
                elapsedTime += Time.unscaledDeltaTime;

                float realProgress = Mathf.Clamp01(loadOperation.progress / 0.9f);
                float minTimeProgress = Mathf.Clamp01(elapsedTime / _minLoadDuration);
                float targetProgress = Mathf.Min(realProgress, minTimeProgress);

                displayProgress = Mathf.MoveTowards(displayProgress, targetProgress, Time.unscaledDeltaTime * 1.5f);
                UpdateProgressUI(displayProgress);

                if (realProgress >= 1f && minTimeProgress >= 1f && displayProgress >= 0.999f)
                {
                    loadOperation.allowSceneActivation = true;
                }

                yield return null;
            }
        }

        private void UpdateProgressUI(float progress)
        {
            if (_progressFill != null) _progressFill.fillAmount = progress;
            if (_progressTxt != null) _progressTxt.text = $"{Mathf.RoundToInt(progress * 100f)}%";
        }

        private void OnDestroy()
        {
            _spinnerIcon?.DOKill();
        }
    }
}