using Shared.Core.Domain;

namespace Gameplay.Controllers
{
    public readonly struct AsteroidRuntimeConfig
    {
        public AsteroidRuntimeConfig(AsteroidType asteroidType, int health, float speed, float size, int scoreReward)
        {
            AsteroidType = asteroidType;
            Health = health;
            Speed = speed;
            Size = size;
            ScoreReward = scoreReward;
        }

        public AsteroidType AsteroidType { get; }
        public int Health { get; }
        public float Speed { get; }
        public float Size { get; }
        public int ScoreReward { get; }
    }
}
