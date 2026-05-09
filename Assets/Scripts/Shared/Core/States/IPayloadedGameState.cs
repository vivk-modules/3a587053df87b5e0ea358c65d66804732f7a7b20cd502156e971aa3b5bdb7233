using Cysharp.Threading.Tasks;

namespace Shared.Core.States
{
    public interface IPayloadedGameState<TPayload> : IGameState
    {
        UniTask EnterAsync(TPayload payload);
    }
}
