using System;
using UnityEngine;

namespace Lab04
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        private const string KEY_HIGH_SCORE = "Lab04_HighScore";

        [Header("Level Settings")]
        [SerializeField] private LevelPortal _portal;
        [SerializeField] private bool _isFinalLevel;
        [SerializeField] private int _scorePerCrate = 100;
        [SerializeField] private int _clearBonus = 500;

        public event Action<int, int> onCrateProgressChanged;
        public event Action onPortalOpened;
        public event Action onLevelCompleted;

        public int TotalCrates { get; private set; }
        public int DestroyedCrates { get; private set; }
        public bool IsFinished { get; private set; }
        public bool IsFinalLevel => _isFinalLevel;
        public float ElapsedTime { get; private set; }

        private TargetCrate[] _crates;

        private void Awake()
        {
            Instance = this;
            Time.timeScale = 1f;
            IsFinished = false;
            ElapsedTime = 0f;
        }

        private void Start()
        {
            _crates = FindObjectsByType<TargetCrate>(FindObjectsSortMode.None);
            TotalCrates = _crates.Length;
            DestroyedCrates = 0;

            foreach (TargetCrate crate in _crates)
            {
                crate.onDestroyed += OnCrateDestroyedEvent;
            }

            onCrateProgressChanged?.Invoke(DestroyedCrates, TotalCrates);

            if (TotalCrates == 0 && _portal != null)
            {
                _portal.OpenPortal();
                onPortalOpened?.Invoke();
            }
        }

        private void Update()
        {
            if (!IsFinished && Time.timeScale > 0f)
            {
                ElapsedTime += Time.deltaTime;
            }
        }

        private void OnCrateDestroyedEvent(TargetCrate crate)
        {
            crate.onDestroyed -= OnCrateDestroyedEvent;

            DestroyedCrates++;
            onCrateProgressChanged?.Invoke(DestroyedCrates, TotalCrates);

            if (DestroyedCrates >= TotalCrates)
            {
                if (_portal != null)
                {
                    _portal.OpenPortal();
                }

                onPortalOpened?.Invoke();
            }
        }

        public void CompleteFinalLevel()
        {
            if (IsFinished) return;

            IsFinished = true;
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            onLevelCompleted?.Invoke();
        }

        public int CalculateFinalScore()
        {
            int timeBonus = Mathf.Max(0, Mathf.RoundToInt(300f - ElapsedTime * 5f));
            return (DestroyedCrates * _scorePerCrate) + _clearBonus + timeBonus;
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

        private void OnDestroy()
        {
            if (_crates == null) return;

            foreach (TargetCrate crate in _crates)
            {
                if (crate != null)
                {
                    crate.onDestroyed -= OnCrateDestroyedEvent;
                }
            }
        }
    }
}