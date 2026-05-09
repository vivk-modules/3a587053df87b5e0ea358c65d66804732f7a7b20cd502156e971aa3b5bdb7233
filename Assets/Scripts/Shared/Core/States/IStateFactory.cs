namespace Shared.Core.States
{
    public interface IStateFactory<TState> where TState : IGameState
    {
        TState Create();
    }
}
