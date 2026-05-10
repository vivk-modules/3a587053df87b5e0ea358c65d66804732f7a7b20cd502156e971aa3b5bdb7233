using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Progression.Configs;
using Progression.Generation;
using Shared.Core.Configs;
using Shared.Core.Domain;
using Shared.Core.Services;
using UnityEngine;

namespace Progression.Save
{
    public sealed class SaveService : ISaveService
    {
        private readonly ISaveRepository _repository;
        private readonly IReadOnlyList<LevelConfig> _levelConfigs;
        private readonly GameConfig _gameConfig;
        private readonly GameProgressModel _progress;

        public SaveService(
            ISaveRepository repository,
            IReadOnlyList<LevelConfig> levelConfigs,
            GameConfig gameConfig,
            GameProgressModel progress)
        {
            _repository = repository;
            _levelConfigs = levelConfigs;
            _gameConfig = gameConfig;
            _progress = progress;
        }

        public async UniTask InitializeAsync()
        {
            List<ILevelConfig> sortedConfigs = CreateSortedConfigs();
            await LoadOrCreateAsync(sortedConfigs, _gameConfig.GlobalSeed);
            RepairGeneratedData();
        }

        public UniTask SaveAsync(GameProgressModel model)
        {
            SaveDataDto dto = SaveDataMapper.ToDto(model);
            return _repository.SaveAsync(dto);
        }

        public UniTask ResetAsync()
        {
            return _repository.DeleteAsync();
        }

        private List<ILevelConfig> CreateSortedConfigs()
        {
            List<ILevelConfig> sorted = new(_levelConfigs.Count);
            sorted.AddRange(_levelConfigs);
            sorted.Sort((a, b) => string.Compare(a.LevelId, b.LevelId, StringComparison.Ordinal));
            return sorted;
        }

        private async UniTask LoadOrCreateAsync(IReadOnlyList<ILevelConfig> levelConfigs, int globalSeed)
        {
            if (levelConfigs == null)
            {
                Debug.LogError("levelConfigs is null.");
                return;
            }

            if (!_repository.Exists())
            {
                PopulateDefault(levelConfigs, globalSeed);
                await SaveAsync(_progress);
                return;
            }

            SaveDataDto dto = await _repository.LoadAsync<SaveDataDto>();
            if (dto == null)
            {
                Debug.LogWarning("Save data could not be read. A new save will be created.");
                PopulateDefault(levelConfigs, globalSeed);
                await SaveAsync(_progress);
                return;
            }

            GameProgressModel loaded = SaveDataMapper.ToDomain(dto);
            if (loaded == null)
            {
                Debug.LogWarning("Save data could not be parsed. A new save will be created.");
                PopulateDefault(levelConfigs, globalSeed);
                await SaveAsync(_progress);
                return;
            }

            CopyFrom(loaded, _progress);

            if (NormalizeConfiguredLevels(_progress, levelConfigs, globalSeed))
            {
                Debug.Log("Save data was normalized. Missing or unsupported fields were repaired.");
                await SaveAsync(_progress);
            }
        }

        private void RepairGeneratedData()
        {
            bool repaired = false;

            for (int i = 0; i < _levelConfigs.Count; i++)
            {
                LevelConfig levelConfig = _levelConfigs[i];
                if (levelConfig == null || string.IsNullOrWhiteSpace(levelConfig.LevelId))
                    continue;

                if (!_progress.Levels.TryGetValue(levelConfig.LevelId, out LevelProgressModel levelProgress))
                    continue;

                if (levelProgress.State != LevelState.Completed || HasGeneratedTargets(levelProgress.CurrentGeneratedData))
                    continue;

                int seed = levelProgress.CurrentGeneratedData != null && levelProgress.CurrentGeneratedData.Seed != 0
                    ? levelProgress.CurrentGeneratedData.Seed
                    : LevelGenerator.DeriveSeed(_progress.GlobalSeed, levelConfig.LevelId, levelProgress.GenerationIndex);

                levelProgress.CurrentGeneratedData = LevelGenerator.GenerateFromSeed(levelConfig, seed, levelProgress.GenerationIndex);
                repaired = true;
            }

            if (repaired)
            {
                Debug.Log("Save data was normalized. Missing generated level data was repaired.");
                SaveAsync(_progress).Forget();
            }
        }

        private static bool HasGeneratedTargets(GeneratedLevelData generatedData)
        {
            return generatedData != null && !string.IsNullOrWhiteSpace(generatedData.LevelId)
                                         && generatedData.Targets != null
                                         && generatedData.Targets.Count > 0;
        }

        private void PopulateDefault(IReadOnlyList<ILevelConfig> levelConfigs, int globalSeed)
        {
            _progress.SaveVersion = SaveDataMapper.CurrentSaveVersion;
            _progress.GlobalSeed = globalSeed;
            _progress.Levels.Clear();

            for (int i = 0; i < levelConfigs.Count; i++)
            {
                ILevelConfig levelConfig = levelConfigs[i];
                if (levelConfig == null || string.IsNullOrWhiteSpace(levelConfig.LevelId))
                {
                    Debug.LogError($"Level config at index {i} is missing a valid id.");
                    continue;
                }

                if (_progress.Levels.ContainsKey(levelConfig.LevelId))
                {
                    Debug.LogError($"Duplicate level config id: '{levelConfig.LevelId}'.");
                    continue;
                }

                _progress.Levels.Add(levelConfig.LevelId, new LevelProgressModel
                {
                    LevelId = levelConfig.LevelId,
                    State = i == 0 ? LevelState.Open : LevelState.Locked,
                    BestScore = 0,
                    GenerationIndex = 0,
                    CurrentGeneratedData = null,
                });
            }
        }

        private static void CopyFrom(GameProgressModel source, GameProgressModel target)
        {
            target.SaveVersion = source.SaveVersion;
            target.GlobalSeed = source.GlobalSeed;
            target.Levels.Clear();
            foreach (KeyValuePair<string, LevelProgressModel> pair in source.Levels)
                target.Levels.Add(pair.Key, pair.Value);
        }

        private static bool NormalizeConfiguredLevels(GameProgressModel model, IReadOnlyList<ILevelConfig> levelConfigs, int globalSeed)
        {
            bool changed = false;
            Dictionary<string, LevelProgressModel> normalizedLevels = new();

            if (model.SaveVersion != SaveDataMapper.CurrentSaveVersion)
            {
                model.SaveVersion = SaveDataMapper.CurrentSaveVersion;
                changed = true;
            }

            if (model.GlobalSeed == 0)
            {
                model.GlobalSeed = globalSeed;
                changed = true;
            }

            if (model.Levels.Count != levelConfigs.Count)
                changed = true;

            for (int i = 0; i < levelConfigs.Count; i++)
            {
                ILevelConfig levelConfig = levelConfigs[i];
                if (levelConfig == null || string.IsNullOrWhiteSpace(levelConfig.LevelId))
                {
                    Debug.LogError($"Level config at index {i} is missing a valid id.");
                    continue;
                }

                if (normalizedLevels.ContainsKey(levelConfig.LevelId))
                {
                    Debug.LogError($"Duplicate level config id: '{levelConfig.LevelId}'.");
                    continue;
                }

                LevelProgressModel levelProgress;
                if (model.Levels.TryGetValue(levelConfig.LevelId, out LevelProgressModel savedProgress))
                {
                    levelProgress = NormalizeLevel(savedProgress, levelConfig.LevelId, i == 0, ref changed);
                }
                else
                {
                    levelProgress = CreateDefaultLevel(levelConfig.LevelId, i == 0);
                    changed = true;
                }

                normalizedLevels.Add(levelConfig.LevelId, levelProgress);
            }

            model.Levels.Clear();
            foreach (KeyValuePair<string, LevelProgressModel> pair in normalizedLevels)
                model.Levels.Add(pair.Key, pair.Value);

            return changed;
        }

        private static LevelProgressModel NormalizeLevel(LevelProgressModel savedProgress, string levelId, bool isFirstLevel, ref bool changed)
        {
            if (savedProgress == null)
            {
                changed = true;
                return CreateDefaultLevel(levelId, isFirstLevel);
            }

            LevelState state = savedProgress.State;
            if (isFirstLevel && state == LevelState.Locked)
            {
                state = LevelState.Open;
                changed = true;
            }

            int bestScore = Math.Max(0, savedProgress.BestScore);
            int generationIndex = Math.Max(0, savedProgress.GenerationIndex);
            GeneratedLevelData generatedData = savedProgress.CurrentGeneratedData;

            if (savedProgress.LevelId != levelId || bestScore != savedProgress.BestScore || generationIndex != savedProgress.GenerationIndex)
                changed = true;

            if (generatedData != null && generatedData.LevelId != levelId)
            {
                generatedData = null;
                changed = true;
            }

            return new LevelProgressModel
            {
                LevelId = levelId,
                State = state,
                BestScore = bestScore,
                GenerationIndex = generationIndex,
                CurrentGeneratedData = generatedData,
            };
        }

        private static LevelProgressModel CreateDefaultLevel(string levelId, bool isFirstLevel)
        {
            return new LevelProgressModel
            {
                LevelId = levelId,
                State = isFirstLevel ? LevelState.Open : LevelState.Locked,
                BestScore = 0,
                GenerationIndex = 0,
                CurrentGeneratedData = null,
            };
        }
    }
}
