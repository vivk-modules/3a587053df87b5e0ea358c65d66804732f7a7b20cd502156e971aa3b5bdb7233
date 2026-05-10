namespace Shared.Core.Services
{
    public interface ITimeService
    {
        float DeltaTime { get; }
        float FixedDeltaTime { get; }
        bool IsPaused { get; }
        void SetPaused(bool paused);
    }
}
