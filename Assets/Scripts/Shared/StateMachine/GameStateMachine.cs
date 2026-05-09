using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Shared.Core.States;
using Shared.DI;
using UnityEngine;

namespace Shared.StateMachine
{
    public sealed class GameStateMachine : IGameStateMachine
    {
        private readonly IServiceContainer _container;
        private readonly Stack<IGameState> _stateStack = new();
        private IServiceScope _activeScope;

        public GameStateMachine(IServiceContainer container)
        {
            _container = container;
        }

        public IDisposable ActiveScope => _activeScope;

        public async UniTask EnterAsync<TState>() where TState : IGameState
        {
            bool needsNewScope = _container.TryResolve(out IStateInstaller<TState> installer);

            await ExitAllStatesAsync();
            DisposeActiveScope();

            if (needsNewScope)
                _activeScope = await installer.InstallAsync(_container);

            TState state = ResolveFromHierarchy<TState>();
            _stateStack.Push(state);
            await state.EnterAsync();
        }

        public async UniTask EnterAsync<TState, TPayload>(TPayload payload) where TState : IPayloadedGameState<TPayload>
        {
            bool needsNewScope = _container.TryResolve(out IStateInstaller<TState, TPayload> installer);

            await ExitAllStatesAsync();
            DisposeActiveScope();

            if (needsNewScope)
            {
                _container.RegisterInstance(payload);
                _activeScope = await installer.InstallAsync(_container);
            }

            TState state = ResolveFromHierarchy<TState>();
            _stateStack.Push(state);
            await state.EnterAsync(payload);
        }

        public async UniTask PushAsync<TState>() where TState : IGameState
        {
            TState state = ResolveFromHierarchy<TState>();
            _stateStack.Push(state);
            await state.EnterAsync();
        }

        public async UniTask PushAsync<TState, TPayload>(TPayload payload) where TState : IPayloadedGameState<TPayload>
        {
            TState state = ResolveFromHierarchy<TState>();
            _stateStack.Push(state);
            await state.EnterAsync(payload);
        }

        public async UniTask PopAsync()
        {
            if (_stateStack.Count == 0)
            {
                Debug.LogError("No active state to pop.");
                return;
            }

            IGameState state = _stateStack.Pop();
            await state.ExitAsync();
        }

        private T ResolveFromHierarchy<T>()
        {
            if (_activeScope != null && _activeScope.TryResolve(out T service))
                return service;
            return _container.Resolve<T>();
        }

        private async UniTask ExitAllStatesAsync()
        {
            while (_stateStack.Count > 0)
            {
                IGameState state = _stateStack.Pop();
                await state.ExitAsync();
            }
        }

        private void DisposeActiveScope()
        {
            if (_activeScope == null)
                return;

            _activeScope.Dispose();
            _activeScope = null;
        }
    }
}
