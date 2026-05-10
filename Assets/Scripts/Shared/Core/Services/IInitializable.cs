using Cysharp.Threading.Tasks;

namespace Shared.Core.Services
{
    public interface IInitializable
    {
        UniTask InitializeAsync();
    }
}
