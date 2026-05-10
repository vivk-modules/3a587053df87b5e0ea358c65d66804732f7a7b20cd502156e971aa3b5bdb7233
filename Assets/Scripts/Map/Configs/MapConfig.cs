using Shared.Configs;
using Shared.Assets;
using UnityEngine;

namespace Map.Configs
{
    [CreateAssetMenu(menuName = "Astro Shooter/Configs/Map Config", fileName = "MapConfig")]
    public sealed class MapConfig : ScriptableObject
    {
        [SerializeField] private string _mapScreenPrefabAddress = AddressableAddresses.MapScreen;
        [SerializeField] private string _levelPanelPrefabAddress = AddressableAddresses.LevelPanel;
        [SerializeField] private string _levelMarkerPrefabAddress = AddressableAddresses.LevelMarker;
        [SerializeField] private string _mapLinePrefabAddress = AddressableAddresses.MapLine;
        [SerializeField] private Vector2 _contentSize = new(1080f, 2200f);

        public string MapScreenPrefabAddress => _mapScreenPrefabAddress;
        public string LevelPanelPrefabAddress => _levelPanelPrefabAddress;
        public string LevelMarkerPrefabAddress => _levelMarkerPrefabAddress;
        public string MapLinePrefabAddress => _mapLinePrefabAddress;
        public Vector2 ContentSize => _contentSize;

        private void OnValidate()
        {
            ConfigValidation.RequireText(_mapScreenPrefabAddress, nameof(_mapScreenPrefabAddress), this);
            ConfigValidation.RequireText(_levelPanelPrefabAddress, nameof(_levelPanelPrefabAddress), this);
            ConfigValidation.RequireText(_levelMarkerPrefabAddress, nameof(_levelMarkerPrefabAddress), this);
            ConfigValidation.RequireText(_mapLinePrefabAddress, nameof(_mapLinePrefabAddress), this);
            _contentSize.x = Mathf.Max(1f, _contentSize.x);
            _contentSize.y = Mathf.Max(1f, _contentSize.y);
        }
    }
}
