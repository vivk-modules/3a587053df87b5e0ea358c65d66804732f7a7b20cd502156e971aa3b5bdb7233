using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Map.Configs;
using Map.Factories;
using Map.Presenters;
using Map.States;
using Shared.Configs;
using Shared.Core.Configs;
using Shared.Core.Domain;
using Shared.Core.Services;
using Shared.Core.Services.Factories;
using Shared.Core.Views;
using Shared.DI;

namespace Map.Installers
{
    public sealed class MapInstaller : IStateInstaller<MapState>
    {
        public async UniTask<IServiceScope> InstallAsync(IServiceContainer parent)
        {
            IServiceScope scope = parent.CreateScope();

            await LoadConfigsAsync(scope);
            InstallDerivedConfig(scope);
            InstallFactories(scope);
            await CreateViewsAsync(scope);
            InstallPresenter(scope);
            InstallStates(scope);

            return scope;
        }

        private static async UniTask LoadConfigsAsync(IServiceScope scope)
        {
            IAssetProvider assets = scope.Resolve<IAssetProvider>();
            BootstrapConfig bootstrap = scope.Resolve<BootstrapConfig>();

            MapConfig mapConfig = await assets.LoadAssetAsync<MapConfig>(bootstrap.MapConfigAddress);
            scope.RegisterInstance(mapConfig);
        }

        private static void InstallDerivedConfig(IServiceScope scope)
        {
            MapConfig mapConfig = scope.Resolve<MapConfig>();
            scope.RegisterInstance(new MapStateConfig
            {
                ContentSize = mapConfig.ContentSize,
            });
        }

        private static void InstallFactories(IServiceScope scope)
        {
            scope.Register<IMapFactory, MapFactory>();
        }

        private static async UniTask CreateViewsAsync(IServiceScope scope)
        {
            IUiFactory uiFactory = scope.Resolve<IUiFactory>();
            IMapFactory mapFactory = scope.Resolve<IMapFactory>();

            ICanvasRootView canvasRoot = await uiFactory.CreateCanvasRootAsync();
            scope.RegisterInstance<ICanvasRootView>(canvasRoot);

            IMapView mapView = await mapFactory.CreateMapViewAsync(canvasRoot.ScreenRoot);
            scope.RegisterInstance<IMapView>(mapView);
        }

        private static void InstallPresenter(IServiceScope scope)
        {
            MapController controller = new(
                scope.Resolve<IMapView>(),
                scope.Resolve<IMapFactory>(),
                scope.Resolve<IReadOnlyList<ILevelConfig>>(),
                scope.Resolve<GameProgressModel>());

            scope.RegisterInstance(controller);
        }

        private static void InstallStates(IServiceScope scope)
        {
            scope.Register<MapState>(Lifetime.Transient);
            scope.Register<LevelInfoState>(Lifetime.Transient);
        }
    }
}
