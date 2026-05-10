using Cysharp.Threading.Tasks;
using Shared.Core.Views;

namespace Shared.Core.Services.Factories
{
    public interface IGameplayFactory
    {
        UniTask<IGameplayWorldView> CreateGameplayWorldAsync();
    }
}
