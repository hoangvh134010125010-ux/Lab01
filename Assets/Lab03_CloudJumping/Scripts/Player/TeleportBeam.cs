using System.Collections;
using Lab02;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Lab03
{
    [RequireComponent(typeof(PlayerStats))]
    [RequireComponent(typeof(PlayerMover))]
    public class TeleportBeam : MonoBehaviour
    {
        [Header("Raycast & Teleport")]
        [SerializeField] private Transform _rayOrigin;
        [SerializeField] private float _maxRange = 14f;
        [SerializeField] private float _energyCost = 25f;
        [SerializeField] private float _teleportOffsetY = 1.1f;
        [SerializeField] private LayerMask _cloudMask;

        [Header("Beam Visual & Audio")]
        [SerializeField] private LineRenderer _beamLine;
        [SerializeField] private float _beamDuration = 0.18f;
        [SerializeField] private AudioClip _teleportClip;

        private PlayerStats _stats;
        private PlayerMover _mover;
        private Camera _mainCamera;
        private Coroutine _beamRoutine;

        private void Awake()
        {
            _stats = GetComponent<PlayerStats>();
            _mover = GetComponent<PlayerMover>();
            _mainCamera = Camera.main;

            if (_beamLine != null)
            {
                _beamLine.positionCount = 2;
                _beamLine.enabled = false;
            }
        }

        private void Update()
        {
            if (Time.timeScale == 0f) return;
            if (CloudGameManager.Instance != null && CloudGameManager.Instance.IsGameOver) return;

            bool isKeyPressed = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
            bool isRightClick = Mouse.current != null
                && Mouse.current.rightButton.wasPressedThisFrame
                && (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject());

            if (isKeyPressed || isRightClick)
            {
                TryCastTeleportBeam();
            }
        }

        private void TryCastTeleportBeam()
        {
            if (!_stats.HasEnoughEnergy(_energyCost)) return;

            Vector3 origin = _rayOrigin != null ? _rayOrigin.position : transform.position;
            Vector3 direction = GetAimDirection(origin);

            if (Physics.Raycast(origin, direction, out RaycastHit hit, _maxRange, _cloudMask))
            {
                if (!_stats.TryUseEnergy(_energyCost)) return;

                ShowBeam(origin, hit.point);

                Vector3 landingPos = new Vector3(
                    hit.point.x,
                    hit.collider.bounds.max.y + _teleportOffsetY,
                    transform.position.z
                );

                transform.position = landingPos;
                _mover.ResetVelocity();
                PlayTeleportSound();
            }
            else
            {
                ShowBeam(origin, origin + direction * _maxRange);
            }
        }

        private Vector3 GetAimDirection(Vector3 origin)
        {
            if (Mouse.current != null && _mainCamera != null)
            {
                Ray cameraRay = _mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
                Plane playPlane = new Plane(Vector3.forward, new Vector3(0f, 0f, transform.position.z));

                if (playPlane.Raycast(cameraRay, out float enter))
                {
                    Vector3 mouseWorldPos = cameraRay.GetPoint(enter);
                    Vector3 aimDir = mouseWorldPos - origin;
                    aimDir.z = 0f;
                    if (aimDir.sqrMagnitude > 0.01f)
                    {
                        return aimDir.normalized;
                    }
                }
            }

            return new Vector3(_mover.FacingDirection, 0f, 0f);
        }

        private void ShowBeam(Vector3 startPos, Vector3 endPos)
        {
            if (_beamLine == null) return;

            if (_beamRoutine != null)
            {
                StopCoroutine(_beamRoutine);
            }

            _beamRoutine = StartCoroutine(BeamDisplayRoutine(startPos, endPos));
        }

        private IEnumerator BeamDisplayRoutine(Vector3 startPos, Vector3 endPos)
        {
            _beamLine.SetPosition(0, startPos);
            _beamLine.SetPosition(1, endPos);
            _beamLine.enabled = true;

            yield return new WaitForSeconds(_beamDuration);

            _beamLine.enabled = false;
            _beamRoutine = null;
        }

        private void PlayTeleportSound()
        {
            if (_teleportClip == null) return;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySfx(_teleportClip);
            }
            else
            {
                AudioSource.PlayClipAtPoint(_teleportClip, transform.position);
            }
        }
    }
}