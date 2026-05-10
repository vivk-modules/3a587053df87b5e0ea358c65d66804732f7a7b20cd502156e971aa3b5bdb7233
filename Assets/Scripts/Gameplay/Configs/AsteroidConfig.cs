using Shared.Configs;
using Shared.Core.Domain;
using UnityEngine;

namespace Gameplay.Configs
{
    [CreateAssetMenu(menuName = "Astro Shooter/Configs/Asteroid Config", fileName = "AsteroidConfig")]
    public sealed class AsteroidConfig : ScriptableObject
    {
        [SerializeField] private AsteroidType _asteroidType;
        [SerializeField] private int _health = 1;
        [SerializeField] private float _speed = 3f;
        [SerializeField] private float _size = 1f;
        [SerializeField] private int _scoreReward = 10;
        [SerializeField] private string _prefabAddress;
        [SerializeField] private string _hitVfxAddress;
        [SerializeField] private string _destroyVfxAddress;

        public AsteroidType AsteroidType => _asteroidType;
        public int Health => _health;
        public float Speed => _speed;
        public float Size => _size;
        public int ScoreReward => _scoreReward;
        public string PrefabAddress => _prefabAddress;
        public string HitVfxAddress => _hitVfxAddress;
        public string DestroyVfxAddress => _destroyVfxAddress;

        private void OnValidate()
        {
            _health = Mathf.Max(1, _health);
            _speed = Mathf.Max(0.01f, _speed);
            _size = Mathf.Max(0.01f, _size);
            _scoreReward = Mathf.Max(0, _scoreReward);
            ConfigValidation.RequireText(_prefabAddress, nameof(_prefabAddress), this);
        }
    }
}
