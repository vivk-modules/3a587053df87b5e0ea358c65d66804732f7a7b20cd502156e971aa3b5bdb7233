using Shared.Core.States;

namespace Shared.DI
{
    public sealed class StateFactory<TState> : IStateFactory<TState> where TState : class, IGameState
    {
        private readonly IServiceContainer _container;

        public StateFactory(IServiceContainer container)
        {
            _container = container;
        }

        public TState Create() => _container.Resolve<TState>();
    }
}
