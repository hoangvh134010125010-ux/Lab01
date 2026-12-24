using System.Collections;
using DG.Tweening;
using Lab02;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lab03
{
    public class CloudGameScreen : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerStats _playerStats;

        [Header("HUD")]
        [SerializeField] private Image _healthFill;
        [SerializeField] private TMP_Text _healthTxt;
        [SerializeField] private Image _energyFill;
        [SerializeField] private TMP_Text _energyTxt;
        [SerializeField] private TMP_Text _scoreTxt;
        [SerializeField] private TMP_Text _coinTxt;

        [Header("Popups")]
        [SerializeField] private PausePopup _pausePopup;
        [SerializeField] private ResultPopup _resultPopup;

        [Header("Timing")]
        [SerializeField] private float _resultDelay = 0.4f;

        private bool _isPaused;

        private void Start()
        {
            if (_playerStats == null)
            {
                _playerStats = FindFirstObjectByType<PlayerStats>();
            }

            if (_pausePopup != null)
            {
                _pausePopup.gameObject.SetActive(false);
                _pausePopup.onResumed += OnPopupResumedEvent;
            }

            if (_resultPopup != null)
            {
                _resultPopup.gameObject.SetActive(false);
            }

            if (_playerStats != null)
            {
                _playerStats.onHpChanged += OnHpChangedEvent;
                _playerStats.onEnergyChanged += OnEnergyChangedEvent;

                UpdateHealthUI(_playerStats.CurrentHp, _playerStats.MaxHp);
                UpdateEnergyUI(_playerStats.CurrentEnergy, _playerStats.MaxEnergy);
            }

            if (CloudGameManager.Instance != null)
            {
                CloudGameManager.Instance.onScoreChanged += OnScoreChangedEvent;
                CloudGameManager.Instance.onCoinsChanged += OnCoinsChangedEvent;
                CloudGameManager.Instance.onGameOver += OnGameOverEvent;

                UpdateScoreUI(CloudGameManager.Instance.Score, false);
                UpdateCoinUI(CloudGameManager.Instance.Coins);
            }
        }

        private void OnHpChangedEvent(int currentHp, int maxHp)
        {
            UpdateHealthUI(currentHp, maxHp);
        }

        private void OnEnergyChangedEvent(float currentEnergy, float maxEnergy)
        {
            UpdateEnergyUI(currentEnergy, maxEnergy);
        }

        private void OnScoreChangedEvent(int score)
        {
            UpdateScoreUI(score, true);
        }

        private void OnCoinsChangedEvent(int coins)
        {
            UpdateCoinUI(coins);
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

            if (_resultPopup == null || CloudGameManager.Instance == null) yield break;

            int finalScore = CloudGameManager.Instance.Score;
            bool isNewRecord = CloudGameManager.Instance.TrySaveHighScore(finalScore);
            int highScore = CloudGameManager.Instance.GetHighScore();

            _resultPopup.ShowResult(finalScore, highScore, isNewRecord);
        }

        private void UpdateHealthUI(int currentHp, int maxHp)
        {
            float ratio = maxHp > 0 ? Mathf.Clamp01((float)currentHp / maxHp) : 0f;
            if (_healthFill != null)
            {
                _healthFill.DOKill();
                _healthFill.DOFillAmount(ratio, 0.2f).SetUpdate(true);
            }

            if (_healthTxt != null)
            {
                _healthTxt.text = $"{currentHp}/{maxHp}";
            }
        }

        private void UpdateEnergyUI(float currentEnergy, float maxEnergy)
        {
            float ratio = maxEnergy > 0f ? Mathf.Clamp01(currentEnergy / maxEnergy) : 0f;
            if (_energyFill != null)
            {
                _energyFill.DOKill();
                _energyFill.DOFillAmount(ratio, 0.2f).SetUpdate(true);
            }

            if (_energyTxt != null)
            {
                _energyTxt.text = $"{Mathf.RoundToInt(currentEnergy)}/{Mathf.RoundToInt(maxEnergy)}";
            }
        }

        private void UpdateScoreUI(int score, bool shouldAnimate)
        {
            if (_scoreTxt == null) return;

            _scoreTxt.text = $"SCORE: {score}";
            if (shouldAnimate)
            {
                _scoreTxt.transform.DOKill(true);
                _scoreTxt.transform.localScale = Vector3.one;
                _scoreTxt.transform.DOPunchScale(Vector3.one * 0.18f, 0.2f, 4, 0.5f);
            }
        }

        private void UpdateCoinUI(int coins)
        {
            if (_coinTxt != null)
            {
                _coinTxt.text = $"COINS: {coins}";
            }
        }

        public void OnPressPauseBtn()
        {
            if (_isPaused) return;
            if (CloudGameManager.Instance != null && CloudGameManager.Instance.IsGameOver) return;

            _isPaused = true;
            Time.timeScale = 0f;

            if (_pausePopup != null)
            {
                _pausePopup.OpenPopup();
            }
        }

        private void OnDestroy()
        {
            if (_playerStats != null)
            {
                _playerStats.onHpChanged -= OnHpChangedEvent;
                _playerStats.onEnergyChanged -= OnEnergyChangedEvent;
            }

            if (CloudGameManager.Instance != null)
            {
                CloudGameManager.Instance.onScoreChanged -= OnScoreChangedEvent;
                CloudGameManager.Instance.onCoinsChanged -= OnCoinsChangedEvent;
                CloudGameManager.Instance.onGameOver -= OnGameOverEvent;
            }

            if (_pausePopup != null)
            {
                _pausePopup.onResumed -= OnPopupResumedEvent;
            }

            _healthFill?.DOKill();
            _energyFill?.DOKill();
            _scoreTxt?.transform.DOKill();
        }
    }
}