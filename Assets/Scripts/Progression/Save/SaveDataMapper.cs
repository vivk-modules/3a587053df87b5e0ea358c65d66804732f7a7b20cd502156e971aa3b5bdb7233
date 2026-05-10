using System;
using System.Collections.Generic;
using Shared.Core.Domain;
using UnityEngine;

namespace Progression.Save
{
    public static class SaveDataMapper
    {
        public const int CurrentSaveVersion = 1;

        public static SaveDataDto ToDto(GameProgressModel model)
        {
            if (model == null)
            {
                Debug.LogError("Cannot map null GameProgressModel to DTO.");
                return null;
            }

            SaveDataDto dto = new()
            {
                SaveVersion = CurrentSaveVersion,
                GlobalSeed = model.GlobalSeed,
                Levels = new List<LevelSaveDto>(),
            };

            foreach (LevelProgressModel level in model.Levels.Values)
                dto.Levels.Add(ToDto(level));

            return dto;
        }

        public static GameProgressModel ToDomain(SaveDataDto dto)
        {
            GameProgressModel model = new()
            {
                SaveVersion = dto == null ? CurrentSaveVersion : dto.SaveVersion,
                GlobalSeed = dto == null ? 0 : dto.GlobalSeed,
            };

            if (dto == null || dto.Levels == null)
                return model;

            foreach (LevelSaveDto levelDto in dto.Levels)
            {
                LevelProgressModel level = ToDomain(levelDto);
                if (level == null)
                    continue;

                if (model.Levels.ContainsKey(level.LevelId))
                    continue;

                model.Levels.Add(level.LevelId, level);
            }

            return model;
        }

        private static LevelSaveDto ToDto(LevelProgressModel level)
        {
            if (level == null)
            {
                Debug.LogError("Save model contains a null level.");
                return null;
            }

            return new LevelSaveDto
            {
                LevelId = level.LevelId,
                State = level.State.ToString(),
                BestScore = level.BestScore,
                GenerationIndex = level.GenerationIndex,
                Generated = ToDto(level.CurrentGeneratedData),
            };
        }

        private static GeneratedLevelSaveDto ToDto(GeneratedLevelData generated)
        {
            if (generated == null)
                return null;

            GeneratedLevelSaveDto dto = new()
            {
                LevelId = generated.LevelId,
                Seed = generated.Seed,
                GenerationIndex = generated.GenerationIndex,
                ConcurrentAsteroidLimit = generated.ConcurrentAsteroidLimit,
                SpawnInterval = generated.SpawnInterval,
                Targets = new List<GeneratedTargetSaveDto>(),
            };

            if (generated.Targets != null)
            {
                foreach (GeneratedTargetData target in generated.Targets)
                {
                    dto.Targets.Add(new GeneratedTargetSaveDto
                    {
                        AsteroidType = target.AsteroidType.ToString(),
                        RequiredCount = target.RequiredCount,
                    });
                }
            }

            return dto;
        }

        private static LevelProgressModel ToDomain(LevelSaveDto dto)
        {
            if (dto == null)
                return null;

            if (string.IsNullOrWhiteSpace(dto.LevelId))
                return null;

            if (!Enum.TryParse(dto.State, out LevelState state))
                state = LevelState.Locked;

            return new LevelProgressModel
            {
                LevelId = dto.LevelId,
                State = state,
                BestScore = Math.Max(0, dto.BestScore),
                GenerationIndex = Math.Max(0, dto.GenerationIndex),
                CurrentGeneratedData = ToDomain(dto.Generated, dto.LevelId),
            };
        }

        private static GeneratedLevelData ToDomain(GeneratedLevelSaveDto dto, string fallbackLevelId)
        {
            if (dto == null)
                return null;

            if (IsEmptyGeneratedPlaceholder(dto))
                return null;

            string levelId = string.IsNullOrWhiteSpace(dto.LevelId) ? fallbackLevelId : dto.LevelId;
            if (string.IsNullOrWhiteSpace(levelId) || levelId != fallbackLevelId)
                return null;

            List<GeneratedTargetData> targets = new();
            if (dto.Targets != null)
            {
                foreach (GeneratedTargetSaveDto targetDto in dto.Targets)
                {
                    if (targetDto == null)
                        continue;

                    if (!Enum.TryParse(targetDto.AsteroidType, out AsteroidType asteroidType))
                        continue;

                    targets.Add(new GeneratedTargetData(asteroidType, Math.Max(0, targetDto.RequiredCount)));
                }
            }

            return new GeneratedLevelData(
                levelId,
                dto.Seed,
                Math.Max(0, dto.GenerationIndex),
                Math.Max(0, dto.ConcurrentAsteroidLimit),
                Math.Max(0f, dto.SpawnInterval),
                targets);
        }

        private static bool IsEmptyGeneratedPlaceholder(GeneratedLevelSaveDto dto)
        {
            return string.IsNullOrWhiteSpace(dto.LevelId)
                && dto.Seed == 0
                && dto.GenerationIndex == 0
                && dto.ConcurrentAsteroidLimit == 0
                && dto.SpawnInterval == 0f
                && (dto.Targets == null || dto.Targets.Count == 0);
        }
    }
}
