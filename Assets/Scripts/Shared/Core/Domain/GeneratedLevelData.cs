using System.Collections.Generic;

namespace Shared.Core.Domain
{
    public sealed class GeneratedLevelData
    {
        public GeneratedLevelData(
            string levelId,
            int seed,
            int generationIndex,
            int concurrentAsteroidLimit,
            float spawnInterval,
            IReadOnlyList<GeneratedTargetData> targets)
        {
            LevelId = levelId;
            Seed = seed;
            GenerationIndex = generationIndex;
            ConcurrentAsteroidLimit = concurrentAsteroidLimit;
            SpawnInterval = spawnInterval;
            Targets = targets;
        }

        public string LevelId { get; }
        public int Seed { get; }
        public int GenerationIndex { get; }
        public int ConcurrentAsteroidLimit { get; }
        public float SpawnInterval { get; }
        public IReadOnlyList<GeneratedTargetData> Targets { get; }
    }
}
