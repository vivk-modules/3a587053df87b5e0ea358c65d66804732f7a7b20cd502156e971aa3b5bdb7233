using Cysharp.Threading.Tasks;
using Map.Presenters;
using Shared.Core.States;
using Shared.Core.Views;
using UnityEngine;

namespace Map.States
{
    public sealed class MapState : IGameState
    {
        private readonly ICanvasRootView _canvasRoot;
        private readonly IMapView _mapView;
        private readonly MapController _controller;
        private readonly MapStateConfig _config;
        private readonly IGameNavigator _navigator;

        public MapState(
            ICanvasRootView canvasRoot,
            IMapView mapView,
            MapController controller,
            MapStateConfig config,
            IGameNavigator navigator)
        {
            _canvasRoot = canvasRoot;
            _mapView = mapView;
            _controller = controller;
            _config = config;
            _navigator = navigator;
        }

        public async UniTask EnterAsync()
        {
            await _controller.InitializeAsync(_config.ContentSize);
            _controller.MarkerClicked += HandleMarkerClicked;
        }

        public UniTask ExitAsync()
        {
            _controller.MarkerClicked -= HandleMarkerClicked;
            _controller.Dispose();
            DestroyView(_canvasRoot);
            return UniTask.CompletedTask;
        }

        private void HandleMarkerClicked(string levelId)
        {
            _navigator.PushLevelInfoAsync(levelId).Forget();
        }

        private static void DestroyView(object view)
        {
            if (view is Component component)
                Object.Destroy(component.gameObject);
        }
    }
}
