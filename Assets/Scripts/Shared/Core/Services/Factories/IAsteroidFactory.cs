using Cysharp.Threading.Tasks;
using Shared.Core.Domain;
using Shared.Core.Views;
using UnityEngine;

namespace Shared.Core.Services.Factories
{
    public interface IAsteroidFactory
    {
        UniTask<IAsteroidView> CreateAsync(AsteroidType type, Transform parent);
    }
}
