using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Shared.Core.Services;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Shared.Assets
{
    public static class AddressableAddresses
    {
        public const string BootstrapConfig = "Configs/Bootstrap";
        public const string GameConfig = "Configs/Game";
        public const string AudioConfig = "Configs/Audio";
        public const string CameraConfig = "Configs/Camera";
        public const string UiPrefabCatalog = "Configs/UI/PrefabCatalog";

        public const string MapConfig = "Map/Configs/Map";
        public const string GameplayPrefabCatalog = "Gameplay/Configs/PrefabCatalog";
        public const string ShipConfig = "Gameplay/Configs/Ship";
        public const string BulletConfig = "Gameplay/Configs/Bullet";
        public const string FastAsteroidConfig = "Gameplay/Configs/Asteroids/Fast";
        public const string NormalAsteroidConfig = "Gameplay/Configs/Asteroids/Normal";
        public const string HeavyAsteroidConfig = "Gameplay/Configs/Asteroids/Heavy";

        public const string MainCamera = "Shared/Camera/MainCamera";
        public const string CanvasRoot = "Shared/UI/CanvasRoot";
        public const string EventSystem = "Shared/UI/EventSystem";

        public const string GameplayWorld = "Gameplay/World/GameplayWorld";
        public const string PlayerShip = "Gameplay/Ship/PlayerShip";
        public const string Bullet = "Gameplay/Bullets/Bullet";
        public const string FastAsteroid = "Gameplay/Asteroids/FastAsteroid";
        public const string NormalAsteroid = "Gameplay/Asteroids/NormalAsteroid";
        public const string HeavyAsteroid = "Gameplay/Asteroids/HeavyAsteroid";

        public const string GameplayHud = "Gameplay/UI/GameplayHud";
        public const string PausePanel = "Gameplay/UI/PausePanel";
        public const string VictoryPanel = "Gameplay/UI/VictoryPanel";
        public const string DefeatPanel = "Gameplay/UI/DefeatPanel";

        public const string MapScreen = "Map/UI/MapScreen";
        public const string LevelPanel = "Map/UI/LevelPanel";
        public const string LevelMarker = "Map/UI/LevelMarker";
        public const string MapLine = "Map/UI/MapLine";

    }

    public static class AddressableLabels
    {
        public const string BootstrapConfig = "BootstrapConfig";
        public const string LevelConfig = "LevelConfig";
        public const string AsteroidConfig = "AsteroidConfig";
        public const string GameplayPrefab = "GameplayPrefab";
        public const string UIPrefab = "UIPrefab";
        public const string Config = "Config";
        public const string Prefab = "Prefab";
        public const string Gameplay = "Gameplay";
        public const string Map = "Map";
        public const string Shared = "Shared";
        public const string Level = "Level";
    }

    public sealed class AddressablesAssetProvider : IAssetProvider
    {
        private readonly Dictionary<string, AsyncOperationHandle> _addressHandles = new();
        private readonly Dictionary<string, AsyncOperationHandle> _labelHandles = new();
        private readonly HashSet<GameObject> _instances = new();
        private bool _disposed;

        public async UniTask<T> LoadAssetAsync<T>(string address) where T : Object
        {
            if (CheckDisposed()) return null;

            if (string.IsNullOrWhiteSpace(address))
            {
                Debug.LogError("Addressables address must not be empty.");
                return null;
            }

            if (_addressHandles.TryGetValue(address, out AsyncOperationHandle cachedHandle))
                return await ResolveCachedHandle<T>(address, cachedHandle);

            AsyncOperationHandle<T> handle = Addressables.LoadAssetAsync<T>(address);
            _addressHandles[address] = handle;

            await UniTask.WaitUntil(() => handle.IsDone);

            if (handle.Status != AsyncOperationStatus.Succeeded || handle.Result == null)
            {
                _addressHandles.Remove(address);
                if (handle.IsValid())
                    Addressables.Release(handle);

                Debug.LogError($"Failed to load Addressables asset '{address}' as '{typeof(T).FullName}'.");
                return null;
            }

            return handle.Result;
        }

        public async UniTask<IReadOnlyList<T>> LoadAssetsByLabelAsync<T>(string label) where T : Object
        {
            if (CheckDisposed()) return null;

            if (string.IsNullOrWhiteSpace(label))
            {
                Debug.LogError("Addressables label must not be empty.");
                return null;
            }

            string cacheKey = GetLabelCacheKey<T>(label);
            if (_labelHandles.TryGetValue(cacheKey, out AsyncOperationHandle cachedHandle))
                return await ResolveCachedLabelHandle<T>(label, cachedHandle);

            AsyncOperationHandle<IList<T>> handle = Addressables.LoadAssetsAsync<T>(label, null);
            _labelHandles[cacheKey] = handle;

            await UniTask.WaitUntil(() => handle.IsDone);

            if (handle.Status != AsyncOperationStatus.Succeeded || handle.Result == null)
            {
                _labelHandles.Remove(cacheKey);
                if (handle.IsValid())
                    Addressables.Release(handle);

                Debug.LogError($"Failed to load Addressables label '{label}' as '{typeof(T).FullName}'.");
                return null;
            }

            return new List<T>(handle.Result);
        }

        public async UniTask<T> InstantiateAsync<T>(string address, Transform parent = null) where T : Component
        {
            GameObject prefab = await LoadAssetAsync<GameObject>(address);
            if (prefab == null)
                return null;

            GameObject instance = Object.Instantiate(prefab, parent);
            T component = instance.GetComponent<T>();

            if (component == null)
            {
                Debug.LogError($"Prefab at address '{address}' does not contain component '{typeof(T).FullName}'.");
                Object.Destroy(instance);
                return null;
            }

            _instances.Add(instance);
            return component;
        }

        public void ReleaseInstance(GameObject instance)
        {
            if (instance == null)
                return;

            _instances.Remove(instance);
            Object.Destroy(instance);
        }

        public void ReleaseAll()
        {
            foreach (GameObject instance in _instances)
            {
                if (instance != null)
                    Object.Destroy(instance);
            }

            _instances.Clear();

            foreach (AsyncOperationHandle handle in _addressHandles.Values)
            {
                if (handle.IsValid())
                    Addressables.Release(handle);
            }

            _addressHandles.Clear();

            foreach (AsyncOperationHandle handle in _labelHandles.Values)
            {
                if (handle.IsValid())
                    Addressables.Release(handle);
            }

            _labelHandles.Clear();
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            ReleaseAll();
            _disposed = true;
        }

        private async UniTask<T> ResolveCachedHandle<T>(string address, AsyncOperationHandle cachedHandle) where T : Object
        {
            if (!cachedHandle.IsValid())
            {
                _addressHandles.Remove(address);
                return await LoadAssetAsync<T>(address);
            }

            AsyncOperationHandle<T> typedHandle = cachedHandle.Convert<T>();
            T asset = typedHandle.IsDone ? typedHandle.Result : await typedHandle.Task.AsUniTask();
            if (asset == null)
            {
                Debug.LogError($"Cached Addressables asset '{address}' is null for type '{typeof(T).FullName}'.");
                return null;
            }

            return asset;
        }

        private async UniTask<IReadOnlyList<T>> ResolveCachedLabelHandle<T>(string label, AsyncOperationHandle cachedHandle) where T : Object
        {
            if (!cachedHandle.IsValid())
            {
                _labelHandles.Remove(GetLabelCacheKey<T>(label));
                return await LoadAssetsByLabelAsync<T>(label);
            }

            AsyncOperationHandle<IList<T>> typedHandle = cachedHandle.Convert<IList<T>>();
            IList<T> assets = typedHandle.IsDone ? typedHandle.Result : await typedHandle.Task.AsUniTask();
            if (assets == null)
            {
                Debug.LogError($"Cached Addressables label '{label}' is null for type '{typeof(T).FullName}'.");
                return null;
            }

            return new List<T>(assets);
        }

        private static string GetLabelCacheKey<T>(string label)
        {
            return $"{typeof(T).FullName}:{label}";
        }

        private bool CheckDisposed()
        {
            if (_disposed)
                Debug.LogWarning($"{nameof(AddressablesAssetProvider)} has been disposed.");
            return _disposed;
        }
    }
}
