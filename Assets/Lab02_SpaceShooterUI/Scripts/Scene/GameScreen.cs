using System.Collections;
using DG.Tweening;
using Lab01;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lab02
{
    public class GameScreen : MonoBehaviour
    {
        [Header("HUD")]
        [SerializeField] private Image _healthFill;
        [SerializeField] private TMP_Text _scoreTxt;
        [SerializeField] private TMP_Text _timeTxt;

        [Header("Popups")]
        [SerializeField] private PausePopup _pausePopup;
        [SerializeField] private ResultPopup _resultPopup;

        [Header("Timing")]
        [SerializeField] private float _resultDelay = 0.5f;

        private float _elapsedTime;
        private int _lastDisplayedSecond = -1;
        private bool _isPaused;

        private void Start()
        {
            if (_pausePopup != null)
            {
                _pausePopup.gameObject.SetActive(false);
                _pausePopup.onResumed += OnPopupResumedEvent;
            }

            if (_resultPopup != null)
            {
                _resultPopup.gameObject.SetActive(false);
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.onScoreChanged += OnScoreChangedEvent;
                GameManager.Instance.onLivesChanged += OnLivesChangedEvent;
                GameManager.Instance.onGameOver += OnGameOverEvent;

                UpdateScoreUI(GameManager.Instance.Score, false);
                UpdateHealthUI(GameManager.Instance.Lives);
            }

            UpdateTimeUI(0);
        }

        private void Update()
        {
            if (_isPaused) return;
            if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

            _elapsedTime += Time.deltaTime;
            int currentSecond = Mathf.FloorToInt(_elapsedTime);
            if (currentSecond != _lastDisplayedSecond)
            {
                UpdateTimeUI(currentSecond);
            }
        }

        private void OnScoreChangedEvent(int score)
        {
            UpdateScoreUI(score, true);
        }

        private void OnLivesChangedEvent(int lives)
        {
            UpdateHealthUI(lives);
        }

        private void OnGameOverEvent()
        {
            StartCoroutine(ShowResultRoutine());
        }

        private void OnPopupResumedEvent()
        {
            _isPaused = false;
        }

        private IEnumerator ShowResultRoutine()
        {
            yield return new WaitForSecondsRealtime(_resultDelay);

            if (_resultPopup == null) yield break;

            int finalScore = GameManager.Instance != null ? GameManager.Instance.Score : 0;
            bool isNewRecord = SaveManager.TrySaveHighScore(finalScore);
            _resultPopup.ShowResult(finalScore, SaveManager.GetHighScore(), isNewRecord);
        }

        private void UpdateScoreUI(int score, bool shouldAnimate)
        {
            if (_scoreTxt == null) return;

            _scoreTxt.text = $"SCORE: {score}";
            if (shouldAnimate)
            {
                _scoreTxt.transform.DOKill(true);
                _scoreTxt.transform.localScale = Vector3.one;
                _scoreTxt.transform.DOPunchScale(Vector3.one * 0.25f, 0.2f, 5, 0.5f);
            }
        }

        private void UpdateHealthUI(int lives)
        {
            if (_healthFill == null) return;

            float fillRatio = Mathf.Clamp01((float)lives / GameManager.MAX_LIVES);
            _healthFill.DOKill();
            _healthFill.DOFillAmount(fillRatio, 0.2f).SetUpdate(true);
        }

        private void UpdateTimeUI(int totalSeconds)
        {
            _lastDisplayedSecond = totalSeconds;
            if (_timeTxt == null) return;

            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            _timeTxt.text = $"{minutes:00}:{seconds:00}";
        }

        public void OnPressPauseBtn()
        {
            if (_isPaused) return;
            if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

            _isPaused = true;
            Time.timeScale = 0f;

            if (_pausePopup != null)
            {
                _pausePopup.OpenPopup();
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.onScoreChanged -= OnScoreChangedEvent;
                GameManager.Instance.onLivesChanged -= OnLivesChangedEvent;
                GameManager.Instance.onGameOver -= OnGameOverEvent;
            }

            if (_pausePopup != null)
            {
                _pausePopup.onResumed -= OnPopupResumedEvent;
            }

            _scoreTxt?.transform.DOKill();
            _healthFill?.DOKill();
        }
    }
}