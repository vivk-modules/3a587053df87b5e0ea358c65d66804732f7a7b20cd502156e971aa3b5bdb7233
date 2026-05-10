using System.Collections.Generic;

namespace Shared.Core.Domain
{
    public sealed class GameProgressModel
    {
        public int SaveVersion { get; set; }
        public int GlobalSeed { get; set; }
        public Dictionary<string, LevelProgressModel> Levels { get; } = new();
    }
}
