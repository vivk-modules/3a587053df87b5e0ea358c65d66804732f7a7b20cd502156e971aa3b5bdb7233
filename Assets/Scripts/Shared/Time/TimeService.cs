using Shared.Core.Services;

namespace Shared.Time
{
    public sealed class TimeService : ITimeService
    {
        public float DeltaTime => IsPaused ? 0f : UnityEngine.Time.deltaTime;
        public float FixedDeltaTime => IsPaused ? 0f : UnityEngine.Time.fixedDeltaTime;
        public bool IsPaused { get; private set; }

        public void SetPaused(bool paused)
        {
            IsPaused = paused;
        }
    }
}
