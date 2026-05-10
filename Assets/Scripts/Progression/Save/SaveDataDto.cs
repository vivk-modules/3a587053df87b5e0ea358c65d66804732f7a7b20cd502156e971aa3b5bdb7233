using System;
using System.Collections.Generic;

namespace Progression.Save
{
    [Serializable]
    public sealed class SaveDataDto
    {
        public int SaveVersion;
        public int GlobalSeed;
        public List<LevelSaveDto> Levels = new();
    }
}
