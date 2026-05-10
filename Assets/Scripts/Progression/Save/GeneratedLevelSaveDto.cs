using System;
using System.Collections.Generic;

namespace Progression.Save
{
    [Serializable]
    public sealed class GeneratedLevelSaveDto
    {
        public string LevelId;
        public int Seed;
        public int GenerationIndex;
        public int ConcurrentAsteroidLimit;
        public float SpawnInterval;
        public List<GeneratedTargetSaveDto> Targets = new();
    }
}
