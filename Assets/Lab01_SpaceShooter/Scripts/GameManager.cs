using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Lab01
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public const int MAX_LIVES = 3;
        [Header("Play Arena Bounds")]
        [SerializeField] private float _minX = -8f;
        [SerializeField] private float _maxX = 8f;
        [SerializeField] private float _minZ = -4.5f;
        [SerializeField] private float _maxZ = 4.5f;
        public event Action<int> onScoreChanged;
        public event Action<int> onLivesChanged;
        public event Action onGameOver;
        public int Lives { get; private set; }
        public int Score { get; private set; }
        public bool IsGameOver { get; private set; }

        public float MinX => _minX;
        public float MaxX => _maxX;
        public float MinZ => _minZ;
        public float MaxZ => _maxZ;

        private void Awake()
        {
            Instance = this;
            Time.timeScale = 1f;
            Lives = MAX_LIVES;
            Score = 0;
            IsGameOver = false;
            LogStatus();
        }

        private void Update()
        {
            if (IsGameOver && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                RestartGame();
            }
        }
        public void AddScore(int points)
        {
            if (IsGameOver) return;
            Score += points;
            onScoreChanged?.Invoke(Score);
            LogStatus();
        }
        public void LoseLife()
        {
            if (IsGameOver) return;
            Lives --;
            onLivesChanged?.Invoke(Lives);
            LogStatus();

            if(Lives <= 0)
            {
                TriggerGameOver();
            }
        }
        private void TriggerGameOver()
        {
           IsGameOver = true;
           onGameOver?. Invoke();
            Debug.Log($"GameOver! Final Score: {Score}. Press R to Restart!!!");
        }
        private void RestartGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void LogStatus()
        {
            Debug.Log($"Score: {Score} | Lives: {Lives}");
        }

    }
}
