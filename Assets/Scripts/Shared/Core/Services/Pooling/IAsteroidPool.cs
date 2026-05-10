using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Shared.Core.Domain;
using Shared.Core.Views;

namespace Shared.Core.Services.Pooling
{
    public interface IAsteroidPool
    {
        UniTask PrewarmAsync(IReadOnlyDictionary<AsteroidType, int> counts);
        IAsteroidView Rent(AsteroidType type);
        void Return(AsteroidType type, IAsteroidView instance);
        void ReturnAll();
    }
}
