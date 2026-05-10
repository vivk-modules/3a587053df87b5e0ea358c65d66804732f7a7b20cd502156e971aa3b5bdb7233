using Cysharp.Threading.Tasks;
using Gameplay.Configs;
using Gameplay.Views;
using Shared.Core.Services;
using Shared.Core.Services.Factories;
using Shared.Core.Views;
using UnityEngine;

namespace Gameplay.Factories
{
    public sealed class BulletFactory : IBulletFactory
    {
        private readonly IAssetProvider _assetProvider;
        private readonly BulletConfig _bulletConfig;

        public BulletFactory(IAssetProvider assetProvider, BulletConfig bulletConfig)
        {
            _assetProvider = assetProvider;
            _bulletConfig = bulletConfig;
        }

        public async UniTask<IBulletView> CreateAsync(Transform parent)
        {
            return await _assetProvider.InstantiateAsync<BulletView>(_bulletConfig.PrefabAddress, parent);
        }
    }
}
