using Cysharp.Threading.Tasks;

namespace Shared.Core.Services.Pooling
{
    public interface IObjectPool<T>
    {
        UniTask PrewarmAsync(int count);
        T Rent();
        void Return(T instance);
        void ReturnAll();
    }
}
