using Cysharp.Threading.Tasks;
using Shared.Core.Domain;

namespace Shared.Core.Services
{
    public interface ISaveService : IInitializable
    {
        UniTask SaveAsync(GameProgressModel model);
        UniTask ResetAsync();
    }
}
