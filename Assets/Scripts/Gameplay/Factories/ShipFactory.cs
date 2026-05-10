using Cysharp.Threading.Tasks;
using Gameplay.Configs;
using Gameplay.Views;
using Shared.Core.Services;
using Shared.Core.Services.Factories;
using Shared.Core.Views;
using UnityEngine;

namespace Gameplay.Factories
{
    public sealed class ShipFactory : IShipFactory
    {
        private readonly IAssetProvider _assetProvider;
        private readonly ShipConfig _shipConfig;

        public ShipFactory(IAssetProvider assetProvider, ShipConfig shipConfig)
        {
            _assetProvider = assetProvider;
            _shipConfig = shipConfig;
        }

        public async UniTask<IShipView> CreateAsync(Transform parent)
        {
            return await _assetProvider.InstantiateAsync<ShipView>(_shipConfig.PrefabAddress, parent);
        }
    }
}
