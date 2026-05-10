using Cysharp.Threading.Tasks;
using Gameplay.Configs;
using Gameplay.Views;
using Shared.Core.Services;
using Shared.Core.Services.Factories;
using Shared.Core.Views;

namespace Gameplay.Factories
{
    public sealed class GameplayFactory : IGameplayFactory
    {
        private readonly IAssetProvider _assetProvider;
        private readonly GameplayPrefabCatalog _prefabCatalog;

        public GameplayFactory(IAssetProvider assetProvider, GameplayPrefabCatalog prefabCatalog)
        {
            _assetProvider = assetProvider;
            _prefabCatalog = prefabCatalog;
        }

        public async UniTask<IGameplayWorldView> CreateGameplayWorldAsync()
        {
            return await _assetProvider.InstantiateAsync<GameplayWorldView>(_prefabCatalog.GameplayWorldPrefabAddress);
        }
    }
}
