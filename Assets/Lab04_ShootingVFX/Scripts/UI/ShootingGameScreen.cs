using DG.Tweening;
using Lab02;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lab04
{
    public class ShootingGameScreen : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private FirstPersonController _playerController;
        [SerializeField] private WeaponHolder _weaponHolder;

        [Header("HUD")]
        [SerializeField] private GameObject _crosshairObj;
        [SerializeField] private TMP_Text _weaponTxt;
        [SerializeField] private TMP_Text _crateProgressTxt;
        [SerializeField] private TMP_Text _statusTxt;

        [Header("Popups")]
        [SerializeField] private PausePopup _pausePopup;
        [SerializeField] private ResultPopup _resultPopup;

        private bool _isPaused;

        private void Start()
        {
            if (_playerController == null) _playerController = FindFirstObjectByType<FirstPersonController>();
            if (_weaponHolder == null) _weaponHolder = FindFirstObjectByType<WeaponHolder>();

            if (_pausePopup != null)
            {
                _pausePopup.gameObject.SetActive(false);
                _pausePopup.onResumed += OnPopupResumedEvent;
            }

            if (_resultPopup != null)
            {
                _resultPopup.gameObject.SetActive(false);
            }

            if (_statusTxt != null)
            {
                _statusTxt.gameObject.SetActive(false);
            }

            if (_weaponHolder != null)
            {
                _weaponHolder.onWeaponChanged += OnWeaponChangedEvent;
                if (_weaponHolder.CurrentWeapon != null)
                {
                    UpdateWeaponUI(_weaponHolder.CurrentWeapon, _weaponHolder.CurrentIndex);
                }
            }

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.onCrateProgressChanged += OnCrateProgressChangedEvent;
                LevelManager.Instance.onPortalOpened += OnPortalOpenedEvent;
                LevelManager.Instance.onLevelCompleted += OnLevelCompletedEvent;

                UpdateCrateProgressUI(LevelManager.Instance.DestroyedCrates, LevelManager.Instance.TotalCrates, false);
            }
        }

        private void Update()
        {
            if (LevelManager.Instance != null && LevelManager.Instance.IsFinished) return;

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (_isPaused)
                {
                    _pausePopup?.OnPressResumeBtn();
                }
                else
                {
                    OpenPausePopup();
                }
            }
        }

        private void OpenPausePopup()
        {
            _isPaused = true;
            Time.timeScale = 0f;
            _playerController?.SetCursorLocked(false);

            if (_crosshairObj != null) _crosshairObj.SetActive(false);
            _pausePopup?.OpenPopup();
        }

        private void OnPopupResumedEvent()
        {
            _isPaused = false;
            _playerController?.SetCursorLocked(true);

            if (_crosshairObj != null) _crosshairObj.SetActive(true);
        }

        private void OnWeaponChangedEvent(WeaponSO weapon, int index)
        {
            UpdateWeaponUI(weapon, index);
        }

        private void OnCrateProgressChangedEvent(int destroyed, int total)
        {
            UpdateCrateProgressUI(destroyed, total, true);
        }

        private void OnPortalOpenedEvent()
        {
            if (_statusTxt == null) return;

            _statusTxt.gameObject.SetActive(true);
            _statusTxt.text = "PORTAL OPENED! ENTER TO ADVANCE";
            _statusTxt.transform.DOKill();
            _statusTxt.transform.localScale = Vector3.one;
            _statusTxt.transform.DOPunchScale(Vector3.one * 0.2f, 0.4f, 6, 0.5f);
        }

        private void OnLevelCompletedEvent()
        {
            if (_crosshairObj != null) _crosshairObj.SetActive(false);
            if (_resultPopup == null || LevelManager.Instance == null) return;

            int finalScore = LevelManager.Instance.CalculateFinalScore();
            bool isNewRecord = LevelManager.Instance.TrySaveHighScore(finalScore);
            int highScore = LevelManager.Instance.GetHighScore();

            _resultPopup.ShowResult(finalScore, highScore, isNewRecord);
        }

        private void UpdateWeaponUI(WeaponSO weapon, int index)
        {
            if (_weaponTxt == null || weapon == null) return;

            _weaponTxt.text = $"[{index + 1}] {weapon.WeaponName.ToUpper()}";
            _weaponTxt.transform.DOKill();
            _weaponTxt.transform.localScale = Vector3.one;
            _weaponTxt.transform.DOPunchScale(Vector3.one * 0.15f, 0.2f, 4, 0.5f);
        }

        private void UpdateCrateProgressUI(int destroyed, int total, bool shouldAnimate)
        {
            if (_crateProgressTxt == null) return;

            _crateProgressTxt.text = $"CRATES: {destroyed}/{total}";
            if (shouldAnimate)
            {
                _crateProgressTxt.transform.DOKill();
                _crateProgressTxt.transform.localScale = Vector3.one;
                _crateProgressTxt.transform.DOPunchScale(Vector3.one * 0.2f, 0.2f, 4, 0.5f);
            }
        }

        private void OnDestroy()
        {
            if (_weaponHolder != null)
            {
                _weaponHolder.onWeaponChanged -= OnWeaponChangedEvent;
            }

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.onCrateProgressChanged -= OnCrateProgressChangedEvent;
                LevelManager.Instance.onPortalOpened -= OnPortalOpenedEvent;
                LevelManager.Instance.onLevelCompleted -= OnLevelCompletedEvent;
            }

            if (_pausePopup != null)
            {
                _pausePopup.onResumed -= OnPopupResumedEvent;
            }

            _weaponTxt?.transform.DOKill();
            _crateProgressTxt?.transform.DOKill();
            _statusTxt?.transform.DOKill();
        }
    }
}