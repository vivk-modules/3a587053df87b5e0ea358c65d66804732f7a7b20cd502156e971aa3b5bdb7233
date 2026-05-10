using Shared.Configs;
using Shared.Assets;
using UnityEngine;

namespace Gameplay.Configs
{
    [CreateAssetMenu(menuName = "Astro Shooter/Configs/Bullet Config", fileName = "BulletConfig")]
    public sealed class BulletConfig : ScriptableObject
    {
        [SerializeField] private string _prefabAddress = AddressableAddresses.Bullet;
        [SerializeField] private float _speed = 9f;
        [SerializeField] private int _damage = 1;
        [SerializeField] private float _lifetimeSeconds = 2.5f;
        [SerializeField] private float _fireInterval = 0.25f;
        [SerializeField] private int _poolPrewarmCount = 24;

        public string PrefabAddress => _prefabAddress;
        public float Speed => _speed;
        public int Damage => _damage;
        public float LifetimeSeconds => _lifetimeSeconds;
        public float FireInterval => _fireInterval;
        public int PoolPrewarmCount => _poolPrewarmCount;

        private void OnValidate()
        {
            ConfigValidation.RequireText(_prefabAddress, nameof(_prefabAddress), this);
            _speed = Mathf.Max(0.01f, _speed);
            _damage = Mathf.Max(1, _damage);
            _lifetimeSeconds = Mathf.Max(0.01f, _lifetimeSeconds);
            _fireInterval = Mathf.Max(0.01f, _fireInterval);
            _poolPrewarmCount = Mathf.Max(0, _poolPrewarmCount);
        }
    }
}
