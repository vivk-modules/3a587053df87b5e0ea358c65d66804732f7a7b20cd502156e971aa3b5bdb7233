using Shared.Core.Domain;

namespace Shared.Core.Services
{
    public interface IAudioService : IInitializable
    {
        void PlayShoot();
        void PlayAsteroidHit(AsteroidType type);
        void PlayAsteroidDestroyed(AsteroidType type);
    }
}
