using System;
using Cysharp.Threading.Tasks;
using Shared.Core.Configs;
using Shared.Core.Domain;
using Shared.Core.Services;

namespace Shared.Audio
{
    public sealed class AudioService : IAudioService, IDisposable
    {
        private readonly IAudioConfig _audioConfig;
        private bool _disposed;

        public AudioService(IAudioConfig audioConfig)
        { 
            _audioConfig = audioConfig;
        }

        public UniTask InitializeAsync()
        {
            _ = _audioConfig;
            return UniTask.CompletedTask;
        }

        public void PlayShoot()
        {
        }

        public void PlayAsteroidHit(AsteroidType type)
        {
        }

        public void PlayAsteroidDestroyed(AsteroidType type)
        {
        }

        public void Dispose()
        {
            if (_disposed)
                return;
            _disposed = true;
        }
    }
}
