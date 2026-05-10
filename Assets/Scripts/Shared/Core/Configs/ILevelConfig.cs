using UnityEngine;

namespace Shared.Core.Configs
{
    public interface ILevelConfig
    {
        string LevelId { get; }
        string DisplayName { get; }
        Vector2 MapPosition { get; }
        int PossibleTargetCount { get; }
    }
}
