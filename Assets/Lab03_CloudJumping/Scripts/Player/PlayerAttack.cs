using System.Collections.Generic;
using DG.Tweening;
using Lab02;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Lab03
{
    public class PlayerAttack : MonoBehaviour
    {
        [Header("Attack Settings")]
        [SerializeField] private Transform _attackPoint;
        [SerializeField] private float _attackRadius = 1.2f;
        [SerializeField] private int _attackDamage = 1;
        [SerializeField] private float _attackCooldown = 0.35f;
        [SerializeField] private LayerMask _monsterMask;

        [Header("Staff Visual & Audio")]
        [SerializeField] private Transform _staffPivot;
        [SerializeField] private float _swingAngle = 80f;
        [SerializeField] private float _swingDuration = 0.12f;
        [SerializeField] private AudioClip _swingClip;

        private float _nextAttackTime;
        private Vector3 _staffRestEuler;

        private void Awake()
        {
            if (_staffPivot != null)
            {
                _staffRestEuler = _staffPivot.localEulerAngles;
            }
        }

        private void Update()
        {
            if (Time.timeScale == 0f) return;
            if (CloudGameManager.Instance != null && CloudGameManager.Instance.IsGameOver) return;
            if (Time.time < _nextAttackTime) return;

            bool isKeyPressed = Keyboard.current != null && Keyboard.current.jKey.wasPressedThisFrame;
            bool isMousePressed = Mouse.current != null
                && Mouse.current.leftButton.wasPressedThisFrame
                && (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject());

            if (isKeyPressed || isMousePressed)
            {
                PerformAttack();
            }
        }

        private void PerformAttack()
        {
            _nextAttackTime = Time.time + _attackCooldown;
            PlaySwingAnimation();
            PlaySwingSound();

            if (_attackPoint == null) return;

            Collider[] hits = Physics.OverlapSphere(_attackPoint.position, _attackRadius, _monsterMask);
            HashSet<IDamageable> damagedTargets = new();

            foreach (Collider hit in hits)
            {
                IDamageable target = hit.GetComponentInParent<IDamageable>();
                if (target != null && !damagedTargets.Contains(target))
                {
                    damagedTargets.Add(target);
                    target.TakeDamage(_attackDamage);
                }
            }
        }

        private void PlaySwingAnimation()
        {
            if (_staffPivot == null) return;

            _staffPivot.DOKill();
            _staffPivot.localEulerAngles = _staffRestEuler;

            Sequence swingSequence = DOTween.Sequence();
            swingSequence.Append(_staffPivot.DOLocalRotate(
                _staffRestEuler + new Vector3(_swingAngle, 0f, 0f),
                _swingDuration
            ).SetEase(Ease.OutQuad));
            swingSequence.Append(_staffPivot.DOLocalRotate(
                _staffRestEuler,
                _swingDuration * 1.2f
            ).SetEase(Ease.InQuad));
        }

        private void PlaySwingSound()
        {
            if (_swingClip == null) return;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySfx(_swingClip);
            }
            else
            {
                AudioSource.PlayClipAtPoint(_swingClip, transform.position);
            }
        }

        private void OnDestroy()
        {
            _staffPivot?.DOKill();
        }

        private void OnDrawGizmosSelected()
        {
            if (_attackPoint == null) return;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(_attackPoint.position, _attackRadius);
        }
    }
}