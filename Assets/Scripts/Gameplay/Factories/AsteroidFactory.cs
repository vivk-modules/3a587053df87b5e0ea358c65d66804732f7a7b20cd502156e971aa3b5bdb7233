using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Gameplay.Configs;
using Gameplay.Views;
using Shared.Core.Domain;
using Shared.Core.Services;
using Shared.Core.Services.Factories;
using Shared.Core.Views;
using UnityEngine;

namespace Gameplay.Factories
{
    public sealed class AsteroidFactory : IAsteroidFactory
    {
        private readonly IAssetProvider _assetProvider;
        private readonly IReadOnlyDictionary<AsteroidType, AsteroidConfig> _configs;

        public AsteroidFactory(IAssetProvider assetProvider, IReadOnlyList<AsteroidConfig> configs)
        {
            _assetProvider = assetProvider;
            _configs = CreateConfigMap(configs);
        }

        public async UniTask<IAsteroidView> CreateAsync(AsteroidType type, Transform parent)
        {
            if (!_configs.TryGetValue(type, out AsteroidConfig config))
            {
                Debug.LogError($"Missing asteroid config for type '{type}'.");
                return null;
            }

            return await _assetProvider.InstantiateAsync<AsteroidView>(config.PrefabAddress, parent);
        }

        private static IReadOnlyDictionary<AsteroidType, AsteroidConfig> CreateConfigMap(IReadOnlyList<AsteroidConfig> configs)
        {
            Dictionary<AsteroidType, AsteroidConfig> map = new();
            if (configs == null)
            {
                Debug.LogError("configs is null.");
                return map;
            }

            foreach (AsteroidConfig config in configs)
            {
                if (config == null)
                    continue;

                map[config.AsteroidType] = config;
            }

            return map;
        }
    }
}
