using System;
using Cysharp.Threading.Tasks;

namespace Shared.Core.States
{
    public interface IGameStateMachine
    {
        UniTask EnterAsync<TState>() where TState : IGameState;
        UniTask EnterAsync<TState, TPayload>(TPayload payload) where TState : IPayloadedGameState<TPayload>;
        UniTask PushAsync<TState>() where TState : IGameState;
        UniTask PushAsync<TState, TPayload>(TPayload payload) where TState : IPayloadedGameState<TPayload>;
        UniTask PopAsync();
        IDisposable ActiveScope { get; }
    }
}
