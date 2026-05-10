namespace Shared.Core.Domain
{
    public readonly struct GeneratedTargetData
    {
        public GeneratedTargetData(AsteroidType asteroidType, int requiredCount)
        {
            AsteroidType = asteroidType;
            RequiredCount = requiredCount;
        }

        public AsteroidType AsteroidType { get; }
        public int RequiredCount { get; }
    }
}
