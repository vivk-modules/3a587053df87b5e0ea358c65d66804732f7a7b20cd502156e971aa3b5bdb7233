using Cysharp.Threading.Tasks;
using Shared.Core.Services.Factories;
using Shared.Core.States;
using Shared.Core.Views;
using UnityEngine;

namespace Gameplay.States
{
    public sealed class DefeatState : IPayloadedGameState<GameplayResultPayload>
    {
        private readonly IUiFactory _uiFactory;
        private readonly IGameNavigator _navigator;

        private GameplayResultPayload _payload;
        private ICanvasRootView _canvasRoot;
        private IPanelView _panelView;
        private bool _actionInProgress;

        public DefeatState(
            IUiFactory uiFactory,
            IGameNavigator navigator)
        {
            _uiFactory = uiFactory;
            _navigator = navigator;
        }

        public UniTask EnterAsync()
        {
            return UniTask.CompletedTask;
        }

        public async UniTask EnterAsync(GameplayResultPayload payload)
        {
            _payload = payload;
            _canvasRoot = await _uiFactory.CreateCanvasRootAsync();
            _panelView = await _uiFactory.CreateDefeatPanelAsync(_canvasRoot.ScreenRoot);
            _panelView.PrimaryClicked += HandleRestartClicked;
            _panelView.SecondaryClicked += HandleBackClicked;
        }

        public UniTask ExitAsync()
        {
            if (_panelView != null)
            {
                _panelView.PrimaryClicked -= HandleRestartClicked;
                _panelView.SecondaryClicked -= HandleBackClicked;
                DestroyView(_panelView);
                _panelView = null;
            }

            DestroyView(_canvasRoot);
            _canvasRoot = null;
            _actionInProgress = false;
            return UniTask.CompletedTask;
        }

        private void HandleRestartClicked()
        {
            RestartAsync().Forget();
        }

        private async UniTaskVoid RestartAsync()
        {
            if (_actionInProgress)
                return;

            _actionInProgress = true;
            await _navigator.PopAsync();
            await _navigator.StartGameplayAsync(new StartGameplayPayload(_payload.LevelId, _payload.GeneratedLevel, _payload.WasCompletedAtStart));
        }

        private void HandleBackClicked()
        {
            BackToMapAsync().Forget();
        }

        private async UniTaskVoid BackToMapAsync()
        {
            if (_actionInProgress)
                return;

            _actionInProgress = true;
            await _navigator.PopAsync();
            await _navigator.GoToMapAsync();
        }

        private static void DestroyView(object view)
        {
            if (view is Component component)
                Object.Destroy(component.gameObject);
        }
    }
}
