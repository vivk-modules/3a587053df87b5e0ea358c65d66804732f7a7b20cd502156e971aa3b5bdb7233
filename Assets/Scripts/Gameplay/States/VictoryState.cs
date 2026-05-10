using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Shared.Core.Configs;
using Shared.Core.Domain;
using Shared.Core.Generation;
using Shared.Core.Services;
using Shared.Core.Services.Factories;
using Shared.Core.States;
using Shared.Core.Views;
using UnityEngine;

namespace Gameplay.States
{
    public sealed class VictoryState : IPayloadedGameState<GameplayResultPayload>
    {
        private readonly GameProgressModel _progress;
        private readonly IReadOnlyList<ILevelConfig> _levelConfigs;
        private readonly ISaveService _saveService;
        private readonly ILevelGenerator _levelGenerator;
        private readonly IUiFactory _uiFactory;
        private readonly IGameNavigator _navigator;

        private GameplayResultPayload _payload;
        private ICanvasRootView _canvasRoot;
        private IPanelView _panelView;
        private bool _actionInProgress;

        public VictoryState(
            GameProgressModel progress,
            IReadOnlyList<ILevelConfig> levelConfigs,
            ISaveService saveService,
            ILevelGenerator levelGenerator,
            IUiFactory uiFactory,
            IGameNavigator navigator)
        {
            _progress = progress;
            _levelConfigs = levelConfigs;
            _saveService = saveService;
            _levelGenerator = levelGenerator;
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
            await CommitProgressAsync(payload);

            _canvasRoot = await _uiFactory.CreateCanvasRootAsync();
            _panelView = await _uiFactory.CreateVictoryPanelAsync(_canvasRoot.ScreenRoot);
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

        private async UniTask CommitProgressAsync(GameplayResultPayload result)
        {
            LevelProgressModel levelProgress = GetLevelProgress(result.LevelId);
            levelProgress.State = LevelState.Completed;
            levelProgress.BestScore = Math.Max(levelProgress.BestScore, result.Score);

            OpenNextLevel(result.LevelId);

            if (result.WasCompletedAtStart)
            {
                levelProgress.GenerationIndex++;
                levelProgress.CurrentGeneratedData = null;
                await _saveService.SaveAsync(_progress);
                await _levelGenerator.GenerateAsync(result.LevelId);
                return;
            }

            await _saveService.SaveAsync(_progress);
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
            GeneratedLevelData generatedLevel = await _levelGenerator.GenerateAsync(_payload.LevelId);
            await _navigator.StartGameplayAsync(new StartGameplayPayload(_payload.LevelId, generatedLevel, true));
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
            await _navigator.GoToMapAsync();
        }

        private LevelProgressModel GetLevelProgress(string levelId)
        {
            if (!_progress.Levels.TryGetValue(levelId, out LevelProgressModel levelProgress))
            {
                Debug.LogError($"Progress for level '{levelId}' is missing.");
                return null;
            }

            return levelProgress;
        }

        private void OpenNextLevel(string levelId)
        {
            IReadOnlyList<ILevelConfig> sortedConfigs = SortLevels(_levelConfigs);
            for (int i = 0; i < sortedConfigs.Count - 1; i++)
            {
                if (sortedConfigs[i].LevelId != levelId)
                    continue;

                LevelProgressModel nextProgress = GetLevelProgress(sortedConfigs[i + 1].LevelId);
                if (nextProgress.State == LevelState.Locked)
                    nextProgress.State = LevelState.Open;

                return;
            }
        }

        private static IReadOnlyList<ILevelConfig> SortLevels(IReadOnlyList<ILevelConfig> configs)
        {
            List<ILevelConfig> sorted = new(configs);
            sorted.Sort((left, right) => string.CompareOrdinal(left.LevelId, right.LevelId));
            return sorted;
        }

        private static void DestroyView(object view)
        {
            if (view is Component component)
                UnityEngine.Object.Destroy(component.gameObject);
        }
    }
}
