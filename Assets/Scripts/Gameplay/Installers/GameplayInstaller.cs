using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Gameplay.Configs;
using Gameplay.Controllers;
using Gameplay.Factories;
using Gameplay.Input;
using Gameplay.Pools;
using Gameplay.States;
using Progression.Configs;
using Shared.Configs;
using Shared.Core.Domain;
using Shared.Core.Services;
using Shared.Core.Services.Factories;
using Shared.Core.Services.Pooling;
using Shared.Core.States;
using Shared.Core.Views;
using Shared.DI;
using UnityEngine;

namespace Gameplay.Installers
{
    public sealed class GameplayInstaller : IStateInstaller<GameplayState, StartGameplayPayload>
    {
        public async UniTask<IServiceScope> InstallAsync(IServiceContainer parent)
        {
            IServiceScope scope = parent.CreateScope();
            StartGameplayPayload payload = parent.Resolve<StartGameplayPayload>();

            await LoadConfigsAsync(scope);
            InstallDerivedConfigs(scope);
            InstallFactories(scope);
            await CreateViewsAsync(scope, payload);
            InstallSession(scope, payload);
            InstallInput(scope);
            InstallPools(scope, payload);
            InstallControllers(scope);
            InstallStates(scope);
            InstallGameplayController(scope);
            await scope.InitializeAsync();

            return scope;
        }

        private static async UniTask LoadConfigsAsync(IServiceScope scope)
        {
            IAssetProvider assets = scope.Resolve<IAssetProvider>();
            BootstrapConfig bootstrap = scope.Resolve<BootstrapConfig>();

            ShipConfig shipConfig = await assets.LoadAssetAsync<ShipConfig>(bootstrap.ShipConfigAddress);
            BulletConfig bulletConfig = await assets.LoadAssetAsync<BulletConfig>(bootstrap.BulletConfigAddress);
            IReadOnlyList<AsteroidConfig> asteroidConfigs = await assets.LoadAssetsByLabelAsync<AsteroidConfig>(bootstrap.AsteroidConfigsLabel);
            GameplayPrefabCatalog gameplayCatalog = await assets.LoadAssetAsync<GameplayPrefabCatalog>(bootstrap.GameplayPrefabCatalogAddress);

            scope.RegisterInstance(shipConfig);
            scope.RegisterInstance(bulletConfig);
            scope.RegisterInstance(asteroidConfigs);
            scope.RegisterInstance(gameplayCatalog);
        }

        private static void InstallDerivedConfigs(IServiceScope scope)
        {
            GameConfig gameConfig = scope.Resolve<GameConfig>();
            ShipConfig shipConfig = scope.Resolve<ShipConfig>();
            BulletConfig bulletConfig = scope.Resolve<BulletConfig>();
            IReadOnlyList<AsteroidConfig> asteroidConfigs = scope.Resolve<IReadOnlyList<AsteroidConfig>>();

            GameplayStateConfig config = new()
            {
                DefaultLives = gameConfig.DefaultLives,
                ShipFollowSpeed = shipConfig.FollowSpeed,
                ShipScreenPadding = shipConfig.ScreenPadding,
                BulletSpeed = bulletConfig.Speed,
                BulletDamage = bulletConfig.Damage,
                BulletLifetime = bulletConfig.LifetimeSeconds,
                BulletFireInterval = bulletConfig.FireInterval,
                BulletPoolPrewarmCount = bulletConfig.PoolPrewarmCount,
                ResultDelaySeconds = gameConfig.ResultDelaySeconds,
            };
            scope.RegisterInstance(config);
            scope.RegisterInstance(CreateAsteroidRuntimeConfigs(asteroidConfigs));
        }

        private static void InstallFactories(IServiceScope scope)
        {
            scope.Register<IGameplayFactory, GameplayFactory>();
            scope.Register<IShipFactory, ShipFactory>();
            scope.Register<IBulletFactory, BulletFactory>();
            scope.Register<IAsteroidFactory, AsteroidFactory>();
        }

        private static async UniTask CreateViewsAsync(IServiceScope scope, StartGameplayPayload payload)
        {
            IGameplayFactory gameplayFactory = scope.Resolve<IGameplayFactory>();
            IShipFactory shipFactory = scope.Resolve<IShipFactory>();
            IUiFactory uiFactory = scope.Resolve<IUiFactory>();
            ICameraProvider cameraProvider = scope.Resolve<ICameraProvider>();

            IGameplayWorldView worldView = await gameplayFactory.CreateGameplayWorldAsync();
            ICanvasRootView canvasRoot = await uiFactory.CreateCanvasRootAsync();
            IShipView shipView = await shipFactory.CreateAsync(worldView.WorldRoot);
            IGameplayHudView hudView = await uiFactory.CreateGameplayHudAsync(canvasRoot.ScreenRoot);

            Camera gameplayCamera = cameraProvider.Camera;
            Vector3 shipStart = gameplayCamera.ViewportToWorldPoint(
                new Vector3(0.5f, 0.16f, -gameplayCamera.transform.position.z));
            shipStart.z = 0f;
            shipView.SetPosition(shipStart);

            scope.RegisterInstance(worldView);
            scope.RegisterInstance(canvasRoot);
            scope.RegisterInstance(shipView);
            scope.RegisterInstance(hudView);
            scope.RegisterInstance(payload);
        }

        private static void InstallSession(IServiceScope scope, StartGameplayPayload payload)
        {
            GameplayStateConfig config = scope.Resolve<GameplayStateConfig>();
            GameplaySessionModel session = new(payload.LevelId, config.DefaultLives, payload.GeneratedLevel);
            scope.RegisterInstance(session);
        }

        private static void InstallInput(IServiceScope scope)
        {
            ICanvasRootView canvasRoot = scope.Resolve<ICanvasRootView>();
            ITouchAreaView touchArea = scope.Resolve<IUiFactory>().CreateTouchArea(canvasRoot.ScreenRoot);
            scope.RegisterInstance(touchArea);
            scope.Register<IPlayerInputService, PlayerInputService>();
        }

        private static void InstallPools(IServiceScope scope, StartGameplayPayload payload)
        {
            GameplayStateConfig config = scope.Resolve<GameplayStateConfig>();
            IBulletFactory bulletFactory = scope.Resolve<IBulletFactory>();
            IAsteroidFactory asteroidFactory = scope.Resolve<IAsteroidFactory>();
            IGameplayWorldView worldView = scope.Resolve<IGameplayWorldView>();

            BulletPool bulletPool = new(bulletFactory, worldView.WorldRoot);
            AsteroidPool asteroidPool = new(asteroidFactory, worldView.WorldRoot);
            bulletPool.PrewarmAsync(config.BulletPoolPrewarmCount).Forget();
            IReadOnlyDictionary<AsteroidType, int> prewarmCounts = AsteroidSpawnController.BuildPrewarmCounts(payload.GeneratedLevel);
            asteroidPool.PrewarmAsync(prewarmCounts).Forget();

            scope.RegisterInstance<IObjectPool<IBulletView>>(bulletPool);
            scope.RegisterInstance<IAsteroidPool>(asteroidPool);
        }

        private static void InstallControllers(IServiceScope scope)
        {
            IGameplayWorldView worldView = scope.Resolve<IGameplayWorldView>();

            UpdateDispatcher dispatcher = ((Component)worldView).gameObject.AddComponent<UpdateDispatcher>();
            scope.RegisterInstance<IUpdateDispatcher>(dispatcher);

            scope.Register<ShipController>();
            scope.Register<ShootingController>();
            scope.Register<AsteroidSpawnController>();
        }

        private static void InstallGameplayController(IServiceScope scope)
        {
            scope.Register<GameplayController>();
            scope.Resolve<GameplayController>();
        }

        private static void InstallStates(IServiceScope scope)
        {
            scope.Register<PauseState>(Lifetime.Transient);
            scope.Register<GameplayState>(Lifetime.Transient);
            scope.Register<VictoryState>(Lifetime.Transient);
            scope.Register<DefeatState>(Lifetime.Transient);
        }

        private static IReadOnlyDictionary<AsteroidType, AsteroidRuntimeConfig> CreateAsteroidRuntimeConfigs(
            IReadOnlyList<AsteroidConfig> configs)
        {
            Dictionary<AsteroidType, AsteroidRuntimeConfig> map = new();
            foreach (AsteroidConfig config in configs)
            {
                if (config == null)
                    continue;

                map[config.AsteroidType] = new AsteroidRuntimeConfig(
                    config.AsteroidType, config.Health, config.Speed, config.Size, config.ScoreReward);
            }

            return map;
        }
    }
}
