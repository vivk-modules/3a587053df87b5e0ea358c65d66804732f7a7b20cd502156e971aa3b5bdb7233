using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Shared.Core.Services
{
    public interface ICameraProvider
    {
        Camera Camera { get; }
        Transform Transform { get; }
        UniTask InitializeAsync();
    }
}
