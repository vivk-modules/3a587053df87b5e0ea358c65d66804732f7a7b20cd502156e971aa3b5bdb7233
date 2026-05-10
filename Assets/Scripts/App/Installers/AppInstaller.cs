using System.Collections.Generic;
using App.Factories;
using App.Navigation;
using App.States;
using Cysharp.Threading.Tasks;
using Gameplay.Installers;
using Gameplay.States;
using Infrastructure.Persistence;
using Map.Installers;
using Map.States;
using Progression.Configs;
using Progression.Generation;
using Progression.Save;
using Shared.Assets;
using Shared.Audio;
using Shared.Configs;
using Shared.Core.Configs;
using Shared.Core.Domain;
using Shared.Core.Generation;
using Shared.Core.Services;
using Shared.Core.Services.Factories;
using Shared.Core.States;
using Shared.DI;
using Shared.Rendering;
using Shared.StateMachine;
using Shared.Time;
using IServiceContainer = Shared.DI.IServiceContainer;

namespace App.Installers
{
    public sealed class AppInstaller : IInstaller
    {
        private const string BOOTSTRAP_CONFIG_ADDRESS = AddressableAddresses.BootstrapConfig;
        
        public async UniTask<IServiceScope> InstallAsync(IServiceContainer parent)
        {
            IServiceScope appScope = parent.CreateScope();
            IServiceContainer container = appScope;
            container.RegisterInstance(container);
            container.Register<IAssetProvider, AddressablesAssetProvider>();

            IAssetProvider assetProvider = container.Resolve<IAssetProvider>();
            BootstrapConfig bootstrapConfig = await assetProvider.LoadAssetAsync<BootstrapConfig>(BOOTSTRAP_CONFIG_ADDRESS);
            container.RegisterInstance(bootstrapConfig);

            await LoadConfigsAsync(container, assetProvider, bootstrapConfig);

            container.RegisterInstance(new GameProgressModel());
            InstallInfrastructure(container);
            InstallFactories(container);
            InstallStateInstallers(container);
            await CreateAppViewsAsync(container);
            container.Register<AppState>(Lifetime.Transient);

            await InitializeServicesAsync(container);

            IGameStateMachine stateMachine = container.Resolve<IGameStateMachine>();
            await stateMachine.EnterAsync<AppState>();

            return appScope;
        }

        private static async UniTask InitializeServicesAsync(IServiceContainer container)
        {
            ISaveService saveService = container.Resolve<ISaveService>();
            IAudioService audioService = container.Resolve<IAudioService>();
            
            await saveService.InitializeAsync();
            await audioService.InitializeAsync();
        }

        private static async UniTask LoadConfigsAsync(IServiceContainer container, IAssetProvider assetProvider, BootstrapConfig bootstrapConfig)
        {
            GameConfig gameConfig = await assetProvider.LoadAssetAsync<GameConfig>(bootstrapConfig.GameConfigAddress);
            AudioConfig audioConfig = await assetProvider.LoadAssetAsync<AudioConfig>(bootstrapConfig.AudioConfigAddress);
            CameraConfig cameraConfig = await assetProvider.LoadAssetAsync<CameraConfig>(bootstrapConfig.CameraConfigAddress);
            UiPrefabCatalog uiPrefabCatalog = await assetProvider.LoadAssetAsync<UiPrefabCatalog>(bootstrapConfig.UiPrefabCatalogAddress);
            IReadOnlyList<LevelConfig> levelConfigs = await assetProvider.LoadAssetsByLabelAsync<LevelConfig>(bootstrapConfig.LevelConfigsLabel);

            container.RegisterInstance(gameConfig);
            container.RegisterInstance(audioConfig);
            container.RegisterInstance(cameraConfig);
            container.RegisterInstance<IAudioConfig>(audioConfig);
            container.RegisterInstance(uiPrefabCatalog);
            container.RegisterInstance(levelConfigs);

            List<ILevelConfig> coreLevelConfigs = new(levelConfigs.Count);
            foreach (LevelConfig levelConfig in levelConfigs)
                coreLevelConfigs.Add(levelConfig);

            container.RegisterInstance<IReadOnlyList<ILevelConfig>>(coreLevelConfigs);
        }

        private static void InstallInfrastructure(IServiceContainer container)
        {
            container.Register<ISaveRepository, JsonSaveRepository>();
            container.Register<ITimeService, TimeService>();
            container.Register<ISaveService, SaveService>();
            container.Register<IAudioService, AudioService>();
            container.Register<ICameraProvider, CameraProvider>();
            container.Register<IGameStateMachine, GameStateMachine>();
            container.RegisterInstance<IGameNavigator>(new GameNavigator(container.Resolve<IGameStateMachine>()));
        }

        private static void InstallFactories(IServiceContainer container)
        {
            container.Register<ILevelGenerator, LevelGenerator>();
            container.Register<IUiFactory, UiFactory>();
        }

        private static async UniTask CreateAppViewsAsync(IServiceContainer container)
        {
            ICameraProvider cameraProvider = container.Resolve<ICameraProvider>();
            await cameraProvider.InitializeAsync();
        }

        private static void InstallStateInstallers(IServiceContainer container)
        {
            container.RegisterInstance<IStateInstaller<GameplayState, StartGameplayPayload>>(new GameplayInstaller());
            container.RegisterInstance<IStateInstaller<MapState>>(new MapInstaller());
        }
    }
}
