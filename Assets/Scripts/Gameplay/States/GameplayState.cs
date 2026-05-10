using Cysharp.Threading.Tasks;
using Gameplay.Controllers;
using Shared.Core.Domain;
using Shared.Core.States;
using Shared.Core.Views;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Gameplay.States
{
    public sealed class GameplayState : IPayloadedGameState<StartGameplayPayload>
    {
        private readonly IGameplayWorldView _gameplayWorld;
        private readonly ICanvasRootView _canvasRoot;
        private readonly IShipView _shipView;
        private readonly IGameplayHudView _hudView;
        private readonly GameplaySessionModel _session;
        private readonly IGameNavigator _navigator;
        private readonly GameplayController _gameplayController;

        private StartGameplayPayload _payload;

        public GameplayState(
            IGameplayWorldView gameplayWorld,
            ICanvasRootView canvasRoot,
            IShipView shipView,
            IGameplayHudView hudView,
            GameplaySessionModel session,
            IGameNavigator navigator,
            GameplayController gameplayController)
        {
            _gameplayWorld = gameplayWorld;
            _canvasRoot = canvasRoot;
            _shipView = shipView;
            _hudView = hudView;
            _session = session;
            _navigator = navigator;
            _gameplayController = gameplayController;
        }

        public UniTask EnterAsync()
        {
            return UniTask.CompletedTask;
        }

        public async UniTask EnterAsync(StartGameplayPayload payload)
        {
            if (payload.GeneratedLevel == null)
            {
                Debug.LogError("Gameplay payload must contain generated level data.");
                return;
            }

            _payload = payload;
            _hudView.PauseClicked += HandlePauseClicked;
            _hudView.RenderLives(_session.Lives);
            _hudView.RenderScore(_session.Score);
            _gameplayController.ResultReached += HandleResultReached;

            Debug.Log($"Entered GameplayState for '{payload.LevelId}' with {payload.GeneratedLevel.Targets.Count} generated target(s).");
        }

        public UniTask ExitAsync()
        {
            _hudView.PauseClicked -= HandlePauseClicked;
            _gameplayController.ResultReached -= HandleResultReached;

            DestroyView(_shipView);
            DestroyView(_hudView);
            DestroyView(_canvasRoot);
            DestroyView(_gameplayWorld);

            return UniTask.CompletedTask;
        }

        private void HandlePauseClicked()
        {
            _navigator.PushPauseAsync().Forget();
        }

        private void HandleResultReached(GameplayResult result)
        {
            GameplayResultPayload resultPayload = new(_payload.LevelId, _payload.GeneratedLevel, _session.Score, _payload.WasCompletedAtStart);
            switch (result)
            {
                case GameplayResult.Victory: HandleVictory(resultPayload); break;
                case GameplayResult.Defeat: HandleDefeat(resultPayload); break;
            }
        }

        private void HandleVictory(GameplayResultPayload payload)
        {
            _navigator.PushVictoryAsync(payload).Forget();
        }

        private void HandleDefeat(GameplayResultPayload payload)
        {
            _navigator.PushDefeatAsync(payload).Forget();
        }

        private static void DestroyView(object view)
        {
            if (view is Component component)
                Object.Destroy(component.gameObject);
        }
    }
}
