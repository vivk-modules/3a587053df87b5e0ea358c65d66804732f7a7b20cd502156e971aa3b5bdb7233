using Cysharp.Threading.Tasks;
using Shared.Core.Views;
using UnityEngine;

namespace Shared.Core.Services.Factories
{
    public interface IBulletFactory
    {
        UniTask<IBulletView> CreateAsync(Transform parent);
    }
}
