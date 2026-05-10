using Cysharp.Threading.Tasks;
using Shared.Core.Services;
using Shared.Core.Services.Factories;
using Shared.Core.States;
using Shared.Core.Views;
using UnityEngine;

namespace Gameplay.States
{
    public sealed class PauseState : IGameState
    {
        private readonly IUiFactory _uiFactory;
        private readonly ITimeService _timeService;
        private readonly IGameNavigator _navigator;
        private readonly ICanvasRootView _canvasRoot;

        private IPanelView _panelView;

        public PauseState(
            IUiFactory uiFactory,
            ITimeService timeService,
            IGameNavigator navigator,
            ICanvasRootView canvasRoot)
        {
            _uiFactory = uiFactory;
            _timeService = timeService;
            _navigator = navigator;
            _canvasRoot = canvasRoot;
        }

        public async UniTask EnterAsync()
        {
            _timeService.SetPaused(true);
            _panelView = await _uiFactory.CreatePausePanelAsync(_canvasRoot.ScreenRoot);
            _panelView.PrimaryClicked += HandleResumeClicked;
            _panelView.SecondaryClicked += HandleBackClicked;
        }

        public async UniTask ExitAsync()
        {
            _timeService.SetPaused(false);

            if (_panelView != null)
            {
                _panelView.PrimaryClicked -= HandleResumeClicked;
                _panelView.SecondaryClicked -= HandleBackClicked;
                DestroyView(_panelView);
                _panelView = null;
            }

            await UniTask.CompletedTask;
        }

        private void HandleResumeClicked()
        {
            _navigator.PopAsync().Forget();
        }

        private void HandleBackClicked()
        {
            BackToMapAsync().Forget();
        }

        private async UniTaskVoid BackToMapAsync()
        {
            await _navigator.GoToMapAsync();
        }

        private static void DestroyView(object view)
        {
            if (view is Component component)
                Object.Destroy(component.gameObject);
        }
    }
}
