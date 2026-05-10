using Cysharp.Threading.Tasks;
using Shared.Core.States;

namespace App.States
{
    public sealed class AppState : IGameState
    {
        private readonly IGameNavigator _navigator;

        public AppState(IGameNavigator navigator)
        {
            _navigator = navigator;
        }

        public async UniTask EnterAsync()
        {
            await _navigator.GoToMapAsync();
        }

        public UniTask ExitAsync()
        {
            return UniTask.CompletedTask;
        }
    }
}
