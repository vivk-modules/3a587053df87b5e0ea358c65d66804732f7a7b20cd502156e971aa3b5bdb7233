using Shared.Core.States;

namespace Shared.DI
{
    public interface IStateInstaller<TState> : IInstaller where TState : IGameState
    {
    }

    public interface IStateInstaller<TState, TPayload> : IInstaller where TState : IPayloadedGameState<TPayload>
    {
    }
}
