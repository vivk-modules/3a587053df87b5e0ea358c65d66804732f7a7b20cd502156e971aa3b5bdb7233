using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Progression.Configs;
using Shared.Core.Common;
using Shared.Core.Domain;
using Shared.Core.Generation;
using Shared.Core.Services;
using UnityEngine;
using Random = System.Random;

namespace Progression.Generation
{
    public sealed class LevelGenerator : ILevelGenerator
    {
        private readonly IReadOnlyDictionary<string, LevelConfig> _levelConfigs;
        private readonly GameProgressModel _progress;
        private readonly ISaveService _saveService;

        public LevelGenerator(IReadOnlyList<LevelConfig> levelConfigs, GameProgressModel progress, ISaveService saveService)
        {
            _levelConfigs = CreateConfigMap(levelConfigs);
            _progress = progress;
            _saveService = saveService;
        }

        public async UniTask<GeneratedLevelData> GenerateAsync(string levelId)
        {
            if (string.IsNullOrWhiteSpace(levelId))
            {
                Debug.LogError("Level id must not be empty.");
                return null;
            }

            if (!_levelConfigs.TryGetValue(levelId, out LevelConfig levelConfig))
            {
                Debug.LogError($"Level config not found for id '{levelId}'.");
                return null;
            }

            if (!_progress.Levels.TryGetValue(levelId, out LevelProgressModel levelProgress))
            {
                Debug.LogError($"Level progress not found for id '{levelId}'.");
                return null;
            }

            if (levelProgress.CurrentGeneratedData != null)
                return levelProgress.CurrentGeneratedData;

            int seed = DeriveSeed(_progress.GlobalSeed, levelConfig.LevelId, levelProgress.GenerationIndex);
            GeneratedLevelData generated = GenerateFromSeed(levelConfig, seed, levelProgress.GenerationIndex);
            levelProgress.CurrentGeneratedData = generated;
            await _saveService.SaveAsync(_progress);
            return generated;
        }

        public static GeneratedLevelData GenerateFromSeed(LevelConfig config, int seed, int generationIndex)
        {
            if (config == null)
            {
                Debug.LogError("config is null.");
                return null;
            }

            IReadOnlyList<TargetDefinition> possibleTargets = config.PossibleTargets;
            if (possibleTargets == null || possibleTargets.Count == 0)
            {
                Debug.LogError($"Level '{config.LevelId}' has no possible targets.");
                return null;
            }

            Random random = new(seed);
            IntRange targetTypeRange = ClampTargetTypeCountRange(config.TargetTypeCountRange, possibleTargets.Count);
            int targetTypeCount = NextInclusive(random, targetTypeRange);

            List<TargetDefinition> shuffledTargets = new(possibleTargets);
            Shuffle(shuffledTargets, random);

            List<GeneratedTargetData> generatedTargets = new(targetTypeCount);
            for (int i = 0; i < targetTypeCount; i++)
            {
                TargetDefinition target = shuffledTargets[i];
                int requiredCount = NextInclusive(random, ClampPositive(target.CountRange));
                generatedTargets.Add(new GeneratedTargetData(target.AsteroidType, requiredCount));
            }

            int concurrentAsteroidLimit = NextInclusive(random, ClampPositive(config.ConcurrentAsteroidCountRange));
            float spawnInterval = NextFloat(random, ClampPositive(config.SpawnIntervalRange));

            return new GeneratedLevelData(
                config.LevelId,
                seed,
                generationIndex,
                concurrentAsteroidLimit,
                spawnInterval,
                generatedTargets);
        }

        private static IReadOnlyDictionary<string, LevelConfig> CreateConfigMap(IReadOnlyList<LevelConfig> configs)
        {
            Dictionary<string, LevelConfig> map = new();
            for (int i = 0; i < configs.Count; i++)
            {
                LevelConfig config = configs[i];
                if (config == null || string.IsNullOrWhiteSpace(config.LevelId))
                {
                    Debug.LogError($"Level config at index {i} is missing a valid id.");
                    continue;
                }

                if (map.ContainsKey(config.LevelId))
                {
                    Debug.LogError($"Duplicate level config id: '{config.LevelId}'.");
                    continue;
                }

                map.Add(config.LevelId, config);
            }

            return map;
        }

        public static int DeriveSeed(int globalSeed, string levelId, int generationIndex)
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 31 + globalSeed;
                for (int i = 0; i < levelId.Length; i++)
                    hash = hash * 31 + levelId[i];

                hash = hash * 31 + generationIndex;
                return hash;
            }
        }

        private static IntRange ClampTargetTypeCountRange(IntRange range, int availableTargetCount)
        {
            int maxAvailable = Math.Min(Math.Max(availableTargetCount, 1), 4);
            int min = Math.Min(Math.Max(range.Min, 1), maxAvailable);
            int max = Math.Min(Math.Max(range.Max, min), maxAvailable);
            return new IntRange(min, max);
        }

        private static IntRange ClampPositive(IntRange range)
        {
            int min = Math.Max(1, range.Min);
            int max = Math.Max(min, range.Max);
            return new IntRange(min, max);
        }

        private static FloatRange ClampPositive(FloatRange range)
        {
            float min = Math.Max(0.01f, range.Min);
            float max = Math.Max(min, range.Max);
            return new FloatRange(min, max);
        }

        private static int NextInclusive(Random random, IntRange range)
        {
            return random.Next(range.Min, range.Max + 1);
        }

        private static float NextFloat(Random random, FloatRange range)
        {
            return range.Min + (float)random.NextDouble() * (range.Max - range.Min);
        }

        private static void Shuffle<T>(IList<T> values, Random random)
        {
            for (int i = values.Count - 1; i > 0; i--)
            {
                int selectedIndex = random.Next(0, i + 1);
                (values[i], values[selectedIndex]) = (values[selectedIndex], values[i]);
            }
        }
    }
}
