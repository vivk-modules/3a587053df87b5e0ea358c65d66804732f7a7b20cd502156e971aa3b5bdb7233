namespace Shared.Core.Domain
{
    public sealed class LevelProgressModel
    {
        public string LevelId { get; set; }
        public LevelState State { get; set; }
        public int BestScore { get; set; }
        public int GenerationIndex { get; set; }
        public GeneratedLevelData CurrentGeneratedData { get; set; }
    }
}
