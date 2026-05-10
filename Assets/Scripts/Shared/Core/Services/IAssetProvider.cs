using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Shared.Core.Services
{
    public interface IAssetProvider : IDisposable
    {
        UniTask<T> LoadAssetAsync<T>(string address) where T : UnityEngine.Object;
        UniTask<IReadOnlyList<T>> LoadAssetsByLabelAsync<T>(string label) where T : UnityEngine.Object;
        UniTask<T> InstantiateAsync<T>(string address, Transform parent = null) where T : Component;
        void ReleaseInstance(GameObject instance);
        void ReleaseAll();
    }
}
