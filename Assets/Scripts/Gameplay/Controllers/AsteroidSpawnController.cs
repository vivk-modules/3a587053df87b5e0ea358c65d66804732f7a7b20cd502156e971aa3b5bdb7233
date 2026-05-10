using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Gameplay.States;
using Shared.Core.Domain;
using Shared.Core.Services;
using Shared.Core.Services.Pooling;
using Shared.Core.Views;
using UnityEngine;
using Random = System.Random;

namespace Gameplay.Controllers
{
    public sealed class AsteroidSpawnController : IInitializable, ITickable, IDisposable
    {
        private const float SPAWN_X_OFFSET = 0.5f;
        private const float SPAWN_Y_OFFSET = 0.8f;
        private const float DESPAWN_Y_OFFSET = 0.8f;

        private readonly GameplaySessionModel _session;
        private readonly ITimeService _timeService;
        private readonly IAsteroidPool _asteroidPool;
        private readonly IReadOnlyDictionary<AsteroidType, AsteroidRuntimeConfig> _configs;
        private readonly IGameplayHudView _hudView;
        private readonly IShipView _shipView;
        private readonly ShootingController _shootingController;
        private readonly IAudioService _audioService;
        private readonly int _bulletDamage;
        private readonly Queue<AsteroidType> _spawnQueue;
        private readonly List<ActiveAsteroid> _activeAsteroids = new();
        private readonly CameraBounds _bounds;
        private readonly Random _spawnRandom;
        private readonly int _concurrentLimit;
        private readonly float _spawnInterval;
        private float _spawnTimer;

        public AsteroidSpawnController(
            GameplaySessionModel session,
            ITimeService timeService,
            IAsteroidPool asteroidPool,
            IReadOnlyDictionary<AsteroidType, AsteroidRuntimeConfig> configs,
            IGameplayHudView hudView,
            IShipView shipView,
            ShootingController shootingController,
            IAudioService audioService,
            GameplayStateConfig stateConfig,
            ICameraProvider cameraProvider)
        {
            _session = session;
            _timeService = timeService;
            _asteroidPool = asteroidPool;
            _configs = configs;
            _hudView = hudView;
            _shipView = shipView;
            _shootingController = shootingController;
            _audioService = audioService;
            _bulletDamage = Mathf.Max(1, stateConfig.BulletDamage);

            if (session.GeneratedLevel == null)
            {
                Debug.LogError("Session must contain generated level data.");
                return;
            }

            GeneratedLevelData generatedLevel = session.GeneratedLevel;
            _spawnQueue = BuildSpawnQueue(generatedLevel);
            _spawnRandom = new Random(unchecked(generatedLevel.Seed ^ (int)0x9E3779B9u));
            _concurrentLimit = Mathf.Max(1, generatedLevel.ConcurrentAsteroidLimit);
            _spawnInterval = Mathf.Max(0.01f, generatedLevel.SpawnInterval);
            _bounds = CameraBounds.FromCamera(cameraProvider.Camera, Vector2.zero);
        }

        public UniTask InitializeAsync()
        {
            _shootingController.BulletHit += HandleBulletHit;
            _shipView.TriggerEntered += HandleShipTriggerEntered;
            return UniTask.CompletedTask;
        }

        public static IReadOnlyDictionary<AsteroidType, int> BuildPrewarmCounts(GeneratedLevelData generatedLevel)
        {
            Dictionary<AsteroidType, int> counts = new();
            foreach (GeneratedTargetData target in generatedLevel.Targets)
            {
                counts.TryGetValue(target.AsteroidType, out int currentCount);
                counts[target.AsteroidType] = currentCount + Mathf.Max(0, target.RequiredCount);
            }

            return counts;
        }

        public void Tick()
        {
            float deltaTime = _timeService.DeltaTime;

            if (_session.Result != GameplayResult.None)
            {
                TickAsteroidMovement(deltaTime);
                return;
            }

            TickSpawning(deltaTime);
            TickAsteroids(deltaTime);
        }

        public bool HandleBulletHit(Collider2D other)
        {
            if (_session.Result != GameplayResult.None || !TryFindActiveAsteroid(other, out int index))
                return false;

            ActiveAsteroid asteroid = _activeAsteroids[index];
            asteroid.Health -= _bulletDamage;
            _audioService?.PlayAsteroidHit(asteroid.Type);

            if (asteroid.Health > 0)
                return true;

            CountDestroyed(asteroid.Type);
            _session.Score += _configs[asteroid.Type].ScoreReward;
            _hudView.RenderScore(_session.Score);
            _audioService?.PlayAsteroidDestroyed(asteroid.Type);
            ReturnActiveAsteroid(index);
            EvaluateVictory();
            return true;
        }

        public void HandleShipTriggerEntered(IShipView shipView, Collider2D other)
        {
            if (_session.Result != GameplayResult.None || !TryFindActiveAsteroid(other, out int index))
                return;

            ActiveAsteroid asteroid = _activeAsteroids[index];
            CountHandledByShip(asteroid.Type);
            ReturnActiveAsteroid(index);

            _session.Lives = Mathf.Max(0, _session.Lives - 1);
            _hudView.RenderLives(_session.Lives);
            if (_session.Lives <= 0)
            {
                _session.Result = GameplayResult.Defeat;
                return;
            }

            EvaluateVictory();
        }

        public void Dispose()
        {
            _shootingController.BulletHit -= HandleBulletHit;
            _shipView.TriggerEntered -= HandleShipTriggerEntered;
            _activeAsteroids.Clear();
        }

        private void TickSpawning(float deltaTime)
        {
            if (_spawnQueue.Count == 0 || _activeAsteroids.Count >= _concurrentLimit)
                return;

            _spawnTimer -= deltaTime;
            if (_spawnTimer > 0f)
                return;

            SpawnNext();
            _spawnTimer = _spawnInterval;
        }

        private void TickAsteroids(float deltaTime)
        {
            for (int i = _activeAsteroids.Count - 1; i >= 0; i--)
            {
                ActiveAsteroid asteroid = _activeAsteroids[i];
                AsteroidRuntimeConfig config = _configs[asteroid.Type];
                Vector3 position = asteroid.View.Transform.position;
                position.y -= config.Speed * deltaTime;
                asteroid.View.SetPosition(position);

                if (position.y < _bounds.Bottom - DESPAWN_Y_OFFSET)
                {
                    CountEscaped(asteroid.Type);
                    ReturnActiveAsteroid(i);
                    EvaluateVictory();
                }
            }
        }

        private void TickAsteroidMovement(float deltaTime)
        {
            for (int i = _activeAsteroids.Count - 1; i >= 0; i--)
            {
                ActiveAsteroid asteroid = _activeAsteroids[i];
                AsteroidRuntimeConfig config = _configs[asteroid.Type];
                Vector3 position = asteroid.View.Transform.position;
                position.y -= config.Speed * deltaTime;
                asteroid.View.SetPosition(position);

                if (position.y < _bounds.Bottom - DESPAWN_Y_OFFSET)
                    ReturnActiveAsteroid(i);
            }
        }

        private void EvaluateVictory()
        {
            if (_session.Result != GameplayResult.None)
                return;

            if (_session.TargetProgress.IsComplete && _spawnQueue.Count == 0 && _activeAsteroids.Count == 0)
                _session.Result = GameplayResult.Victory;
        }

        private void SpawnNext()
        {
            AsteroidType type = _spawnQueue.Peek();
            if (!_configs.TryGetValue(type, out AsteroidRuntimeConfig config))
            {
                Debug.LogError($"Missing asteroid runtime config for type '{type}'.");
                return;
            }

            IAsteroidView asteroid = _asteroidPool.Rent(type);
            if (asteroid == null)
                return;

            _spawnQueue.Dequeue();
            float x = Mathf.Lerp(_bounds.Left + SPAWN_X_OFFSET, _bounds.Right - SPAWN_X_OFFSET, (float)_spawnRandom.NextDouble());
            asteroid.SetPosition(new Vector3(x, _bounds.Top + SPAWN_Y_OFFSET, 0f));
            asteroid.SetScale(config.Size);
            _activeAsteroids.Add(new ActiveAsteroid(type, asteroid, config.Health));
        }

        private bool TryFindActiveAsteroid(Collider2D collider, out int index)
        {
            Transform colliderTransform = collider != null ? collider.transform : null;
            for (int i = _activeAsteroids.Count - 1; i >= 0; i--)
            {
                Transform asteroidTransform = _activeAsteroids[i].View.Transform;
                if (colliderTransform == asteroidTransform || colliderTransform != null && colliderTransform.IsChildOf(asteroidTransform))
                {
                    index = i;
                    return true;
                }
            }

            index = -1;
            return false;
        }

        private void ReturnActiveAsteroid(int index)
        {
            ActiveAsteroid asteroid = _activeAsteroids[index];
            _asteroidPool.Return(asteroid.Type, asteroid.View);
            _activeAsteroids.RemoveAt(index);
        }

        private void CountDestroyed(AsteroidType type)
        {
            if (_session.TargetProgress.Counters.TryGetValue(type, out TargetCounter counter))
                counter.CountDestroyed();
        }

        private void CountHandledByShip(AsteroidType type)
        {
            if (_session.TargetProgress.Counters.TryGetValue(type, out TargetCounter counter))
                counter.CountEscaped();
        }

        private void CountEscaped(AsteroidType type)
        {
            if (_session.TargetProgress.Counters.TryGetValue(type, out TargetCounter counter))
                counter.CountEscaped();
        }

        private static Queue<AsteroidType> BuildSpawnQueue(GeneratedLevelData generatedLevel)
        {
            List<AsteroidType> values = new();
            foreach (GeneratedTargetData target in generatedLevel.Targets)
            {
                int count = Mathf.Max(0, target.RequiredCount);
                for (int i = 0; i < count; i++)
                    values.Add(target.AsteroidType);
            }

            Random random = new(generatedLevel.Seed);
            for (int i = values.Count - 1; i > 0; i--)
            {
                int selectedIndex = random.Next(0, i + 1);
                (values[i], values[selectedIndex]) = (values[selectedIndex], values[i]);
            }

            return new Queue<AsteroidType>(values);
        }

        private sealed class ActiveAsteroid
        {
            public ActiveAsteroid(AsteroidType type, IAsteroidView view, int health)
            {
                Type = type;
                View = view;
                Health = Mathf.Max(1, health);
            }

            public AsteroidType Type { get; }
            public IAsteroidView View { get; }
            public int Health { get; set; }
        }
    }
}
