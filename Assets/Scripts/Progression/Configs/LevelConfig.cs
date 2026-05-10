using System.Collections.Generic;
using Shared.Configs;
using Shared.Core.Common;
using Shared.Core.Configs;
using UnityEngine;

namespace Progression.Configs
{
    [CreateAssetMenu(menuName = "Astro Shooter/Configs/Level Config", fileName = "LevelConfig")]
    public sealed class LevelConfig : ScriptableObject, ILevelConfig
    {
        [SerializeField] private string _levelId;
        [SerializeField] private string _displayName;
        [SerializeField] private Vector2 _mapPosition;
        [SerializeField] private TargetDefinition[] _possibleTargets;
        [SerializeField] private IntRange _targetTypeCountRange = new(1, 1);
        [SerializeField] private IntRange _concurrentAsteroidCountRange = new(2, 4);
        [SerializeField] private FloatRange _spawnIntervalRange = new(0.7f, 1.2f);

        public string LevelId => _levelId;
        public string DisplayName => _displayName;
        public Vector2 MapPosition => _mapPosition;
        public int PossibleTargetCount => _possibleTargets == null ? 0 : _possibleTargets.Length;
        public IReadOnlyList<TargetDefinition> PossibleTargets => _possibleTargets;
        public IntRange TargetTypeCountRange => _targetTypeCountRange;
        public IntRange ConcurrentAsteroidCountRange => _concurrentAsteroidCountRange;
        public FloatRange SpawnIntervalRange => _spawnIntervalRange;

        private void OnValidate()
        {
            ConfigValidation.RequireText(_levelId, nameof(_levelId), this);
            ConfigValidation.RequireText(_displayName, nameof(_displayName), this);

            int targetCount = _possibleTargets == null ? 0 : _possibleTargets.Length;
            if (targetCount == 0)
                Debug.LogWarning($"{name}: possibleTargets must not be empty.", this);

            _targetTypeCountRange = ConfigValidation.ClampTargetTypeCountRange(_targetTypeCountRange, targetCount);
            ConfigValidation.ValidateRange(_concurrentAsteroidCountRange, nameof(_concurrentAsteroidCountRange), this);
            ConfigValidation.ValidateRange(_spawnIntervalRange, nameof(_spawnIntervalRange), this);

            if (_possibleTargets == null)
                return;

            for (int i = 0; i < _possibleTargets.Length; i++)
            {
                TargetDefinition target = _possibleTargets[i];
                ConfigValidation.ValidateRange(target.CountRange, $"possibleTargets[{i}].countRange", this);
                if (target.CountRange.Min <= 0 || target.CountRange.Max <= 0)
                    Debug.LogWarning($"{name}: possibleTargets[{i}] counts must be positive.", this);
            }
        }
    }
}
