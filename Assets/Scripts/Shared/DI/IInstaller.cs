using Cysharp.Threading.Tasks;

namespace Shared.DI
{
    public interface IInstaller
    {
        UniTask<IServiceScope> InstallAsync(IServiceContainer parent);
    }
}
