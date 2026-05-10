namespace Shared.Core.Domain
{
    public sealed class GameplaySessionModel
    {
        public GameplaySessionModel(string levelId, int lives, GeneratedLevelData generatedLevel)
        {
            LevelId = levelId;
            Lives = lives;
            GeneratedLevel = generatedLevel;
            TargetProgress = TargetProgressModel.FromGeneratedLevel(generatedLevel);
            Result = GameplayResult.None;
        }

        public string LevelId { get; }
        public int Lives { get; set; }
        public int Score { get; set; }
        public GeneratedLevelData GeneratedLevel { get; }
        public TargetProgressModel TargetProgress { get; }
        public GameplayResult Result { get; set; }
    }
}
