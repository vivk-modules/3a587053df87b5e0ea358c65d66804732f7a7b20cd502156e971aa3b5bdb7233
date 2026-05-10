using Cysharp.Threading.Tasks;
using Shared.Core.Domain;

namespace Shared.Core.Generation
{
    public interface ILevelGenerator
    {
        UniTask<GeneratedLevelData> GenerateAsync(string levelId);
    }
}
