using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Shared.Core.Configs;
using Shared.Core.Domain;
using Shared.Core.Services.Factories;
using Shared.Core.Views;
using UnityEngine;

namespace Map.Presenters
{
    public sealed class MapController : IDisposable
    {
        private readonly IMapView _mapView;
        private readonly IMapFactory _mapFactory;
        private readonly IReadOnlyList<ILevelConfig> _levelConfigs;
        private readonly GameProgressModel _progress;
        private readonly List<ILevelMarkerView> _markers = new();
        private bool _disposed;

        public event Action<string> MarkerClicked;

        public MapController(
            IMapView mapView,
            IMapFactory mapFactory,
            IReadOnlyList<ILevelConfig> levelConfigs,
            GameProgressModel progress)
        {
            _mapView = mapView;
            _mapFactory = mapFactory;
            _levelConfigs = SortLevels(levelConfigs);
            _progress = progress;
        }

        public async UniTask InitializeAsync(Vector2 contentSize)
        {
            _mapView.SetContentSize(contentSize);
            await CreateLinesAsync();
            await CreateMarkersAsync();
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            foreach (ILevelMarkerView marker in _markers)
                marker.Clicked -= HandleMarkerClicked;

            _markers.Clear();
            _disposed = true;
        }

        private async UniTask CreateMarkersAsync()
        {
            for (int i = 0; i < _levelConfigs.Count; i++)
            {
                ILevelConfig config = _levelConfigs[i];
                ILevelMarkerView marker = await _mapFactory.CreateLevelMarkerAsync(_mapView.MarkerRoot);
                marker.RectTransform.anchoredPosition = config.MapPosition;
                marker.Clicked += HandleMarkerClicked;
                _markers.Add(marker);

                LevelProgressModel levelProgress = GetProgress(config.LevelId);
                bool interactable = levelProgress.State != LevelState.Locked;
                marker.Render(config.LevelId, GetMarkerLabel(config, i), levelProgress.State, interactable);
            }
        }

        private async UniTask CreateLinesAsync()
        {
            for (int i = 0; i < _levelConfigs.Count - 1; i++)
            {
                ILevelConfig from = _levelConfigs[i];
                ILevelConfig to = _levelConfigs[i + 1];
                IMapLineView line = await _mapFactory.CreateMapLineAsync(_mapView.LineRoot);
                line.RectTransform.anchorMin = Vector2.zero;
                line.RectTransform.anchorMax = Vector2.zero;
                line.RectTransform.pivot = Vector2.zero;
                line.RectTransform.anchoredPosition = Vector2.zero;
                line.RectTransform.sizeDelta = Vector2.zero;

                LevelProgressModel fromProgress = GetProgress(from.LevelId);
                line.Render(from.MapPosition, to.MapPosition, fromProgress.State == LevelState.Completed);
            }
        }

        private void HandleMarkerClicked(string levelId)
        {
            MarkerClicked?.Invoke(levelId);
        }

        private LevelProgressModel GetProgress(string levelId)
        {
            if (!_progress.Levels.TryGetValue(levelId, out LevelProgressModel levelProgress))
                Debug.LogError($"Progress for level '{levelId}' is missing.");

            return levelProgress;
        }

        private static string GetMarkerLabel(ILevelConfig config, int index)
        {
            return string.IsNullOrWhiteSpace(config.DisplayName) ? $"Level {index + 1}" : config.DisplayName;
        }

        private static IReadOnlyList<ILevelConfig> SortLevels(IReadOnlyList<ILevelConfig> configs)
        {
            List<ILevelConfig> sorted = new(configs);
            sorted.Sort((left, right) => string.CompareOrdinal(left.LevelId, right.LevelId));
            return sorted;
        }
    }
}
