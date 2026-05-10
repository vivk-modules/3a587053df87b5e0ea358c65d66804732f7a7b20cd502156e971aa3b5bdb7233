namespace Shared.Core.Services.Pooling
{
    public interface IPoolable
    {
        void OnRent();
        void OnReturn();
    }
}
