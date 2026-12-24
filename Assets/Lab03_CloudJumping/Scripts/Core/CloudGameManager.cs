using System;
using UnityEngine;
namespace Lab03
{
    public class CloudGameManager : MonoBehaviour
    {
        public static CloudGameManager Instance {get; private set;}
        private const string KEY_HIGH_SCORE = "Lab03_HighScore";
        [SerializeField] private Transform _playerTransform;
        [SerializeField] private float _distanceScoreMultiplier = 2f;
        [SerializeField] private int _coinScoreValue = 25;
        [SerializeField] private float _fallLimitY = -10f;
        public event Action<int> onScoreChanged;
        public event Action<int> onCoinsChanged;
        public event Action onGameOver;
        public int Score {get; private set;}
        public int Coins {get; private set;}
        public bool IsGameOver {get; private set;}
        private float _startX;
        private float _maxDistance;
        private void Awake()
        {
            Instance = this;
            Time.timeScale = 1f;
            Score = 0;
            Coins = 0;
            IsGameOver = false;
        }
        private void Start()
        {
            if (_playerTransform == null)
            {
                PlayerStats player = FindFirstObjectByType<PlayerStats>();
                if (player != null) _playerTransform = player.transform;
            }
            if (_playerTransform != null)
            {
                _startX = _playerTransform.position.x;
            }
        }
        private void Update()
        {
            if (IsGameOver || _playerTransform == null) return;
            if (_playerTransform.position.y < _fallLimitY)
            {
                TriggerGameOver();
                return;
            }

            float currentDistance = Mathf.Max(0f, _playerTransform.position.x - _startX);
            if (currentDistance > _maxDistance)
            {
                _maxDistance = currentDistance;
                RecalculateScore();
            }
        }
        public void AddCoins(int amount)
        {
            if (IsGameOver || amount <= 0) return;
            Coins += amount;
            onCoinsChanged?.Invoke(Coins);
            RecalculateScore();
        }
        public void TriggerGameOver()
        {
            if (IsGameOver) return;
            IsGameOver = true;
            onGameOver?.Invoke();
        }
        public int GetHighScore()
        {
            return PlayerPrefs.GetInt(KEY_HIGH_SCORE, 0);
        }
        public bool TrySaveHighScore(int score)
        {
            if (score <= GetHighScore()) return false;
            PlayerPrefs.SetInt(KEY_HIGH_SCORE, score);
            PlayerPrefs.Save();
            return true;
        }
        private void RecalculateScore()
        {
            int newScore = Mathf.FloorToInt(_maxDistance * _distanceScoreMultiplier) + (Coins * _coinScoreValue);
            if (newScore != Score)
            {
                Score = newScore;
                onScoreChanged?.Invoke(Score);
            }
        }
    }
}


