using UnityEngine;

namespace Gameplay.States
{
    public sealed class GameplayStateConfig
    {
        public int DefaultLives { get; set; }
        public float ShipFollowSpeed { get; set; }
        public Vector2 ShipScreenPadding { get; set; }
        public float BulletSpeed { get; set; }
        public int BulletDamage { get; set; }
        public float BulletLifetime { get; set; }
        public float BulletFireInterval { get; set; }
        public int BulletPoolPrewarmCount { get; set; }
        public float ResultDelaySeconds { get; set; }
    }
}
