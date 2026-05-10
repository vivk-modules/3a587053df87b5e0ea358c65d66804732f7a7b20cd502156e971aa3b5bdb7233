using UnityEngine;
using Shared.Assets;

namespace Shared.Configs
{
    [CreateAssetMenu(menuName = "Astro Shooter/Configs/Bootstrap Config", fileName = "BootstrapConfig")]
    public sealed class BootstrapConfig : ScriptableObject
    {
        [SerializeField] private string _gameConfigAddress = AddressableAddresses.GameConfig;
        [SerializeField] private string _mapConfigAddress = AddressableAddresses.MapConfig;
        [SerializeField] private string _shipConfigAddress = AddressableAddresses.ShipConfig;
        [SerializeField] private string _bulletConfigAddress = AddressableAddresses.BulletConfig;
        [SerializeField] private string _audioConfigAddress = AddressableAddresses.AudioConfig;
        [SerializeField] private string _cameraConfigAddress = AddressableAddresses.CameraConfig;
        [SerializeField] private string _levelConfigsLabel = AddressableLabels.LevelConfig;
        [SerializeField] private string _asteroidConfigsLabel = AddressableLabels.AsteroidConfig;
        [SerializeField] private string _uiPrefabCatalogAddress = AddressableAddresses.UiPrefabCatalog;
        [SerializeField] private string _gameplayPrefabCatalogAddress = AddressableAddresses.GameplayPrefabCatalog;

        public string GameConfigAddress => _gameConfigAddress;
        public string MapConfigAddress => _mapConfigAddress;
        public string ShipConfigAddress => _shipConfigAddress;
        public string BulletConfigAddress => _bulletConfigAddress;
        public string AudioConfigAddress => _audioConfigAddress;
        public string CameraConfigAddress => _cameraConfigAddress;
        public string LevelConfigsLabel => _levelConfigsLabel;
        public string AsteroidConfigsLabel => _asteroidConfigsLabel;
        public string UiPrefabCatalogAddress => _uiPrefabCatalogAddress;
        public string GameplayPrefabCatalogAddress => _gameplayPrefabCatalogAddress;

        private void OnValidate()
        {
            ConfigValidation.RequireText(_gameConfigAddress, nameof(_gameConfigAddress), this);
            ConfigValidation.RequireText(_mapConfigAddress, nameof(_mapConfigAddress), this);
            ConfigValidation.RequireText(_shipConfigAddress, nameof(_shipConfigAddress), this);
            ConfigValidation.RequireText(_bulletConfigAddress, nameof(_bulletConfigAddress), this);
            ConfigValidation.RequireText(_audioConfigAddress, nameof(_audioConfigAddress), this);
            ConfigValidation.RequireText(_cameraConfigAddress, nameof(_cameraConfigAddress), this);
            ConfigValidation.RequireText(_levelConfigsLabel, nameof(_levelConfigsLabel), this);
            ConfigValidation.RequireText(_asteroidConfigsLabel, nameof(_asteroidConfigsLabel), this);
            ConfigValidation.RequireText(_uiPrefabCatalogAddress, nameof(_uiPrefabCatalogAddress), this);
            ConfigValidation.RequireText(_gameplayPrefabCatalogAddress, nameof(_gameplayPrefabCatalogAddress), this);
        }
    }
}
