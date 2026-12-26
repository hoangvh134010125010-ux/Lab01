using UnityEngine;

namespace Lab04
{
    [CreateAssetMenu(fileName = "Weapon_New", menuName = "Lab04/Weapon Data")]
    public class WeaponSO : ScriptableObject
    {
        [Header("Info")]
        [SerializeField] private string _weaponName = "Pistol";

        [Header("Combat Stats")]
        [SerializeField] private int _damage = 25;
        [SerializeField] private float _fireRate = 3f;
        [SerializeField] private bool _isAutomatic;
        [SerializeField] private float _bulletSpeed = 45f;
        [SerializeField] private float _bulletLifeTime = 3f;
        [SerializeField] private bool _useGravity;

        [Header("Area of Effect (0 = Single Target)")]
        [SerializeField] private float _explosionRadius;

        [Header("Prefabs & Audio")]
        [SerializeField] private GameObject _bulletPrefab;
        [SerializeField] private GameObject _muzzleFlashPrefab;
        [SerializeField] private GameObject _hitEffectPrefab;
        [SerializeField] private AudioClip _shootClip;
        [SerializeField] private AudioClip _hitClip;

        public string WeaponName => _weaponName;
        public int Damage => _damage;
        public float FireRate => _fireRate;
        public float FireInterval => _fireRate > 0f ? 1f / _fireRate : 0.25f;
        public bool IsAutomatic => _isAutomatic;
        public float BulletSpeed => _bulletSpeed;
        public float BulletLifeTime => _bulletLifeTime;
        public bool UseGravity => _useGravity;
        public float ExplosionRadius => _explosionRadius;
        public bool IsExplosive => _explosionRadius > 0f;
        public GameObject BulletPrefab => _bulletPrefab;
        public GameObject MuzzleFlashPrefab => _muzzleFlashPrefab;
        public GameObject HitEffectPrefab => _hitEffectPrefab;
        public AudioClip ShootClip => _shootClip;
        public AudioClip HitClip => _hitClip;
    }
}