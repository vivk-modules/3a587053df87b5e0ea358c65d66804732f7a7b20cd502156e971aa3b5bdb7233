using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Shared.Core.Configs;
using Shared.Core.Domain;
using Shared.Core.Generation;
using Shared.Core.Services.Factories;
using Shared.Core.States;
using Shared.Core.Views;
using UnityEngine;

namespace Map.States
{
    public sealed class LevelInfoState : IPayloadedGameState<string>
    {
        private readonly IMapFactory _mapFactory;
        private readonly IGameNavigator _navigator;
        private readonly IReadOnlyList<ILevelConfig> _levelConfigs;
        private readonly GameProgressModel _progress;
        private readonly ILevelGenerator _levelGenerator;
        private readonly IMapView _mapView;

        private ILevelPanelView _panelView;
        private string _levelId;
        private bool _actionInProgress;

        public LevelInfoState(
            IMapFactory mapFactory,
            IGameNavigator navigator,
            IReadOnlyList<ILevelConfig> levelConfigs,
            GameProgressModel progress,
            ILevelGenerator levelGenerator,
            IMapView mapView)
        {
            _mapFactory = mapFactory;
            _navigator = navigator;
            _levelConfigs = levelConfigs;
            _progress = progress;
            _levelGenerator = levelGenerator;
            _mapView = mapView;
        }

        public UniTask EnterAsync()
        {
            return UniTask.CompletedTask;
        }

        public async UniTask EnterAsync(string levelId)
        {
            _levelId = levelId;
            _actionInProgress = false;

            _panelView = await _mapFactory.CreateLevelPanelAsync(_mapView.PanelRoot);
            _panelView.StartClicked += HandleStartClicked;
            _panelView.CloseClicked += HandleCloseClicked;
            _panelView.SetVisible(true);

            RenderPanel(levelId);
        }

        public UniTask ExitAsync()
        {
            if (_panelView != null)
            {
                _panelView.StartClicked -= HandleStartClicked;
                _panelView.CloseClicked -= HandleCloseClicked;
                DestroyView(_panelView);
                _panelView = null;
            }

            _actionInProgress = false;
            return UniTask.CompletedTask;
        }

        private void HandleStartClicked()
        {
            StartSelectedLevelAsync().Forget();
        }

        private async UniTaskVoid StartSelectedLevelAsync()
        {
            if (_actionInProgress || string.IsNullOrEmpty(_levelId))
                return;

            _actionInProgress = true;
            GeneratedLevelData generatedLevel = await _levelGenerator.GenerateAsync(_levelId);
            LevelProgressModel levelProgress = GetProgress(_levelId);
            bool wasCompleted = levelProgress.State == LevelState.Completed;

            await _navigator.StartGameplayAsync(new StartGameplayPayload(_levelId, generatedLevel, wasCompleted));
        }

        private void HandleCloseClicked()
        {
            _navigator.PopAsync().Forget();
        }

        private void RenderPanel(string levelId)
        {
            ILevelConfig config = FindConfig(levelId);
            LevelProgressModel levelProgress = GetProgress(levelId);
            _panelView.Render(config.DisplayName, levelProgress.State, BuildTargetRows(config, levelProgress.CurrentGeneratedData));
        }

        private ILevelConfig FindConfig(string levelId)
        {
            for (int i = 0; i < _levelConfigs.Count; i++)
            {
                if (_levelConfigs[i].LevelId == levelId)
                    return _levelConfigs[i];
            }

            Debug.LogError($"Level config for '{levelId}' not found.");
            return null;
        }

        private LevelProgressModel GetProgress(string levelId)
        {
            if (!_progress.Levels.TryGetValue(levelId, out LevelProgressModel levelProgress))
                Debug.LogError($"Progress for level '{levelId}' is missing.");

            return levelProgress;
        }

        private static IReadOnlyList<string> BuildTargetRows(ILevelConfig config, GeneratedLevelData generatedLevel)
        {
            if (generatedLevel == null)
            {
                int count = Math.Max(1, config.PossibleTargetCount);
                List<string> unknownRows = new(count);
                for (int i = 0; i < count; i++)
                    unknownRows.Add($"Target {i + 1}: ???");

                return unknownRows;
            }

            List<string> rows = new(generatedLevel.Targets.Count);
            for (int i = 0; i < generatedLevel.Targets.Count; i++)
            {
                GeneratedTargetData target = generatedLevel.Targets[i];
                rows.Add($"{target.AsteroidType}: {target.RequiredCount}");
            }

            return rows;
        }

        private static void DestroyView(object view)
        {
            if (view is Component component)
                UnityEngine.Object.Destroy(component.gameObject);
        }
    }
}
