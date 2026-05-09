using System;
using Cysharp.Threading.Tasks;

namespace Shared.DI
{
    public interface IServiceScope : IServiceContainer, IDisposable
    {
        UniTask InitializeAsync();
    }
}
