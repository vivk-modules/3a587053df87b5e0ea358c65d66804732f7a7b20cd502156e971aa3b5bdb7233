using System;

namespace Progression.Save
{
    [Serializable]
    public sealed class LevelSaveDto
    {
        public string LevelId;
        public string State;
        public int BestScore;
        public int GenerationIndex; 
        public GeneratedLevelSaveDto Generated;
    }
}
