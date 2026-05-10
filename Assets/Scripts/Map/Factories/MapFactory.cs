using Cysharp.Threading.Tasks;
using Map.Configs;
using Map.Views;
using Shared.Core.Services;
using Shared.Core.Services.Factories;
using Shared.Core.Views;
using UnityEngine;

namespace Map.Factories
{
    public sealed class MapFactory : IMapFactory
    {
        private readonly IAssetProvider _assetProvider;
        private readonly MapConfig _mapConfig;

        public MapFactory(IAssetProvider assetProvider, MapConfig mapConfig)
        {
            _assetProvider = assetProvider;
            _mapConfig = mapConfig;
        }

        public async UniTask<IMapView> CreateMapViewAsync(Transform parent)
        {
            return await _assetProvider.InstantiateAsync<MapView>(_mapConfig.MapScreenPrefabAddress, parent);
        }

        public async UniTask<ILevelMarkerView> CreateLevelMarkerAsync(Transform parent)
        {
            return await _assetProvider.InstantiateAsync<LevelMarkerView>(_mapConfig.LevelMarkerPrefabAddress, parent);
        }

        public async UniTask<ILevelPanelView> CreateLevelPanelAsync(Transform parent)
        {
            return await _assetProvider.InstantiateAsync<LevelPanelView>(_mapConfig.LevelPanelPrefabAddress, parent);
        }

        public async UniTask<IMapLineView> CreateMapLineAsync(Transform parent)
        {
            return await _assetProvider.InstantiateAsync<MapLineRenderer>(_mapConfig.MapLinePrefabAddress, parent);
        }
    }
}
