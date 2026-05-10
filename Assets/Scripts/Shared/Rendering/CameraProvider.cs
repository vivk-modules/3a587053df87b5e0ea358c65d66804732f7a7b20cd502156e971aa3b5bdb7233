using System;
using Cysharp.Threading.Tasks;
using Shared.Configs;
using Shared.Core.Services;
using UnityEngine;

namespace Shared.Rendering
{
    public sealed class CameraProvider : ICameraProvider, IDisposable
    {
        private readonly IAssetProvider _assetProvider;
        private readonly CameraConfig _config;
        private GameObject _cameraObject;

        public CameraProvider(IAssetProvider assetProvider, CameraConfig config)
        {
            _assetProvider = assetProvider;
            _config = config;
        }

        public Camera Camera { get; private set; }
        public Transform Transform => Camera.transform;

        public async UniTask InitializeAsync()
        {
            if (Camera != null)
                return;

            Camera = await _assetProvider.InstantiateAsync<Camera>(_config.PrefabAddress);
            if (Camera == null)
                return;

            _cameraObject = Camera.gameObject;
            UnityEngine.Object.DontDestroyOnLoad(_cameraObject);
            ApplyConfig(_config);
        }

        public void Dispose()
        {
            if (_cameraObject != null)
                _assetProvider.ReleaseInstance(_cameraObject);

            _cameraObject = null;
            Camera = null;
        }

        private void ApplyConfig(CameraConfig config)
        {
            Transform.position = config.Position;
            Camera.clearFlags = config.ClearFlags;
            Camera.backgroundColor = config.BackgroundColor;
            Camera.orthographic = config.Orthographic;
            Camera.orthographicSize = config.OrthographicSize;
            Camera.nearClipPlane = config.NearClipPlane;
            Camera.farClipPlane = config.FarClipPlane;
            Camera.depth = config.Depth;
            Camera.cullingMask = config.CullingMask;
        }
    }
}
