using Shared.Core.Domain;

namespace Shared.Core.States
{
    public readonly struct GameplayResultPayload
    {
        public GameplayResultPayload(string levelId, GeneratedLevelData generatedLevel, int score, bool wasCompletedAtStart)
        {
            LevelId = levelId;
            GeneratedLevel = generatedLevel;
            Score = score;
            WasCompletedAtStart = wasCompletedAtStart;
        }

        public string LevelId { get; }
        public GeneratedLevelData GeneratedLevel { get; }
        public int Score { get; }
        public bool WasCompletedAtStart { get; }
    }
}
