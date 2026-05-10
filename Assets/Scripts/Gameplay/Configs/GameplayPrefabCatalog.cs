using Shared.Configs;
using Shared.Assets;
using UnityEngine;

namespace Gameplay.Configs
{
    [CreateAssetMenu(menuName = "Astro Shooter/Configs/Gameplay Prefab Catalog", fileName = "GameplayPrefabCatalog")]
    public sealed class GameplayPrefabCatalog : ScriptableObject
    {
        [SerializeField] private string _gameplayWorldPrefabAddress = AddressableAddresses.GameplayWorld;
        [SerializeField] private string _shipPrefabAddress = AddressableAddresses.PlayerShip;
        [SerializeField] private string _bulletPrefabAddress = AddressableAddresses.Bullet;
        [SerializeField] private string _fastAsteroidPrefabAddress = AddressableAddresses.FastAsteroid;
        [SerializeField] private string _normalAsteroidPrefabAddress = AddressableAddresses.NormalAsteroid;
        [SerializeField] private string _heavyAsteroidPrefabAddress = AddressableAddresses.HeavyAsteroid;

        public string GameplayWorldPrefabAddress => _gameplayWorldPrefabAddress;
        public string ShipPrefabAddress => _shipPrefabAddress;
        public string BulletPrefabAddress => _bulletPrefabAddress;
        public string FastAsteroidPrefabAddress => _fastAsteroidPrefabAddress;
        public string NormalAsteroidPrefabAddress => _normalAsteroidPrefabAddress;
        public string HeavyAsteroidPrefabAddress => _heavyAsteroidPrefabAddress;

        private void OnValidate()
        {
            ConfigValidation.RequireText(_gameplayWorldPrefabAddress, nameof(_gameplayWorldPrefabAddress), this);
            ConfigValidation.RequireText(_shipPrefabAddress, nameof(_shipPrefabAddress), this);
            ConfigValidation.RequireText(_bulletPrefabAddress, nameof(_bulletPrefabAddress), this);
            ConfigValidation.RequireText(_fastAsteroidPrefabAddress, nameof(_fastAsteroidPrefabAddress), this);
            ConfigValidation.RequireText(_normalAsteroidPrefabAddress, nameof(_normalAsteroidPrefabAddress), this);
            ConfigValidation.RequireText(_heavyAsteroidPrefabAddress, nameof(_heavyAsteroidPrefabAddress), this);
        }
    }
}
