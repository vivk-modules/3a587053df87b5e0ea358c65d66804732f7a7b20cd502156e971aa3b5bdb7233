using Cysharp.Threading.Tasks;

namespace Shared.Core.States
{
    public interface IGameState
    {
        UniTask EnterAsync();
        UniTask ExitAsync();
    }
}
