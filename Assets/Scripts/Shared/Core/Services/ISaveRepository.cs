using Cysharp.Threading.Tasks;

namespace Shared.Core.Services
{
    public interface ISaveRepository
    {
        UniTask<TSaveData> LoadAsync<TSaveData>() where TSaveData : class;
        UniTask SaveAsync<TSaveData>(TSaveData data) where TSaveData : class;
        UniTask DeleteAsync();
        bool Exists();
    }
}
