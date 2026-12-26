using System;
using Lab02;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lab04
{
    public class WeaponHolder : MonoBehaviour
    {
        [Header("Weapons")]
        [SerializeField] private WeaponView[] _weaponViews;
        [SerializeField] private Camera _playerCamera;
        [SerializeField] private LayerMask _aimMask = ~0;
        [SerializeField] private float _maxAimDistance = 120f;

        public event Action<WeaponSO, int> onWeaponChanged;

        public WeaponSO CurrentWeapon =>
            (_weaponViews != null && _weaponViews.Length > 0) ? _weaponViews[_currentIndex].WeaponData : null;
        public int CurrentIndex => _currentIndex;

        private int _currentIndex;
        private float _nextFireTime;

        private void Start()
        {
            if (_playerCamera == null)
            {
                _playerCamera = Camera.main;
            }

            SelectWeapon(0);
        }

        private void Update()
        {
            if (Time.timeScale == 0f || Cursor.lockState != CursorLockMode.Locked) return;
            if (LevelManager.Instance != null && LevelManager.Instance.IsFinished) return;

            HandleWeaponSwitch();
            HandleShooting();
        }

        private void HandleWeaponSwitch()
        {
            if (_weaponViews == null || _weaponViews.Length == 0) return;

            if (Keyboard.current != null)
            {
                if (Keyboard.current.digit1Key.wasPressedThisFrame) SelectWeapon(0);
                else if (Keyboard.current.digit2Key.wasPressedThisFrame) SelectWeapon(1);
                else if (Keyboard.current.digit3Key.wasPressedThisFrame) SelectWeapon(2);
            }

            if (Mouse.current != null)
            {
                float scrollY = Mouse.current.scroll.ReadValue().y;
                if (scrollY > 0.05f)
                {
                    SelectWeapon((_currentIndex + 1) % _weaponViews.Length);
                }
                else if (scrollY < -0.05f)
                {
                    SelectWeapon((_currentIndex - 1 + _weaponViews.Length) % _weaponViews.Length);
                }
            }
        }

        private void HandleShooting()
        {
            if (Mouse.current == null || _weaponViews == null || _weaponViews.Length == 0) return;

            WeaponView activeView = _weaponViews[_currentIndex];
            WeaponSO weapon = activeView.WeaponData;
            if (weapon == null) return;

            bool wantsToFire = weapon.IsAutomatic
                ? Mouse.current.leftButton.isPressed
                : Mouse.current.leftButton.wasPressedThisFrame;

            if (wantsToFire && Time.time >= _nextFireTime)
            {
                _nextFireTime = Time.time + weapon.FireInterval;
                FireWeapon(activeView, weapon);
            }
        }

        private void FireWeapon(WeaponView activeView, WeaponSO weapon)
        {
            Transform muzzle = activeView.Muzzle != null ? activeView.Muzzle : transform;
            Vector3 targetPoint = GetCrosshairWorldPoint();
            Vector3 shootDirection = (targetPoint - muzzle.position).normalized;

            if (weapon.BulletPrefab != null && PoolManager.Instance != null)
            {
                GameObject bulletObj = PoolManager.Instance.Spawn(
                    weapon.BulletPrefab,
                    muzzle.position,
                    Quaternion.LookRotation(shootDirection)
                );

                if (bulletObj != null && bulletObj.TryGetComponent(out BulletProjectile projectile))
                {
                    projectile.Initialize(weapon, shootDirection);
                }
            }

            if (weapon.MuzzleFlashPrefab != null && PoolManager.Instance != null)
            {
                PoolManager.Instance.Spawn(weapon.MuzzleFlashPrefab, muzzle.position, muzzle.rotation);
            }

            activeView.PlayRecoil();

            if (weapon.ShootClip != null)
            {
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlaySfx(weapon.ShootClip);
                }
                else
                {
                    AudioSource.PlayClipAtPoint(weapon.ShootClip, muzzle.position);
                }
            }
        }

        private Vector3 GetCrosshairWorldPoint()
        {
            if (_playerCamera == null)
            {
                return transform.position + transform.forward * _maxAimDistance;
            }

            Ray centerRay = _playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(centerRay, out RaycastHit hit, _maxAimDistance, _aimMask, QueryTriggerInteraction.Ignore))
            {
                return hit.point;
            }

            return centerRay.GetPoint(_maxAimDistance);
        }

        public void SelectWeapon(int index)
        {
            if (_weaponViews == null || _weaponViews.Length == 0) return;
            if (index < 0 || index >= _weaponViews.Length) return;

            _currentIndex = index;

            for (int i = 0; i < _weaponViews.Length; i++)
            {
                if (_weaponViews[i] != null)
                {
                    _weaponViews[i].gameObject.SetActive(i == _currentIndex);
                }
            }

            onWeaponChanged?.Invoke(CurrentWeapon, _currentIndex);
        }
    }
}