using Cysharp.Threading.Tasks;
using Shared.Core.Views;
using UnityEngine;

namespace Shared.Core.Services.Factories
{
    public interface IShipFactory
    {
        UniTask<IShipView> CreateAsync(Transform parent);
    }
}
