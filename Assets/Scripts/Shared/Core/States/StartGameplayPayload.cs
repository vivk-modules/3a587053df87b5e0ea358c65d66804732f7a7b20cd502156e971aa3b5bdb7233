using Shared.Core.Domain;

namespace Shared.Core.States
{
    public readonly struct StartGameplayPayload
    {
        public StartGameplayPayload(string levelId, GeneratedLevelData generatedLevel, bool wasCompletedAtStart = false)
        {
            LevelId = levelId;
            GeneratedLevel = generatedLevel;
            WasCompletedAtStart = wasCompletedAtStart;
        }

        public string LevelId { get; }
        public GeneratedLevelData GeneratedLevel { get; }
        public bool WasCompletedAtStart { get; }
    }
}
