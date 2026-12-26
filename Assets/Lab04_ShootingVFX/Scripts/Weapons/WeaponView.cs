using DG.Tweening;
using UnityEngine;

namespace Lab04
{
    public class WeaponView : MonoBehaviour
    {
        [SerializeField] private WeaponSO _weaponData;
        [SerializeField] private Transform _muzzle;
        [SerializeField] private float _recoilDistance = 0.08f;
        [SerializeField] private float _recoilDuration = 0.08f;

        public WeaponSO WeaponData => _weaponData;
        public Transform Muzzle => _muzzle;

        private Vector3 _restLocalPos;

        private void Awake()
        {
            _restLocalPos = transform.localPosition;
        }

        private void OnEnable()
        {
            transform.DOKill();
            transform.localPosition = _restLocalPos;
        }

        public void PlayRecoil()
        {
            transform.DOKill();
            transform.localPosition = _restLocalPos;
            transform.DOPunchPosition(Vector3.back * _recoilDistance, _recoilDuration, 4, 0.5f);
        }

        private void OnDestroy()
        {
            transform.DOKill();
        }
    }
}