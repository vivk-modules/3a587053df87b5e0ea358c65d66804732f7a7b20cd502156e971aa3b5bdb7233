using App.Installers;
using Cysharp.Threading.Tasks;
using Shared.DI;
using UnityEngine;

namespace App.Entry
{
    public sealed class EntryPoint : MonoBehaviour
    {
        private ServiceContainer _baseContainer;
        private IServiceScope _appScope;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            BootstrapAsync().Forget();
        }

        private void OnDestroy()
        {
            _appScope?.Dispose();
        }

        private async UniTaskVoid BootstrapAsync()
        {
            _baseContainer = new ServiceContainer();
            _baseContainer.RegisterInstance<IServiceContainer>(_baseContainer);
            
            _appScope = await new AppInstaller().InstallAsync(_baseContainer);
        }
    }
}
