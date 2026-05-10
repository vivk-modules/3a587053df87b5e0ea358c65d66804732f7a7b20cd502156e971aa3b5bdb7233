using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Gameplay.States;
using Shared.Core.Domain;
using Shared.Core.Services;

namespace Gameplay.Controllers
{
    public sealed class GameplayController : IInitializable, ITickable, IDisposable
    {
        private readonly IReadOnlyList<ITickable> _controllers;
        private readonly ShipController _shipController;
        private readonly GameplaySessionModel _session;
        private readonly ITimeService _timeService;
        private readonly IUpdateDispatcher _updateDispatcher;
        private readonly float _resultDelaySeconds;
        private bool _resultHandled;
        private bool _resultDelayActive;
        private GameplayResult _capturedResult;
        private float _resultDelayTimer;

        public event Action<GameplayResult> ResultReached;

        public GameplayController(
            GameplaySessionModel session,
            ITimeService timeService,
            GameplayStateConfig config,
            IUpdateDispatcher updateDispatcher,
            ShipController shipController,
            ShootingController shootingController,
            AsteroidSpawnController asteroidSpawnController)
        {
            _controllers = new ITickable[] { shipController, shootingController, asteroidSpawnController };
            _session = session;
            _timeService = timeService;
            _resultDelaySeconds = Math.Max(0f, config.ResultDelaySeconds);
            _updateDispatcher = updateDispatcher;
            _shipController = shipController;
        }

        public UniTask InitializeAsync()
        {
            _updateDispatcher.Add(this);
            return UniTask.CompletedTask;
        }

        public void Tick()
        {
            if (_session == null)
                return;

            for (int i = 0; i < _controllers.Count; i++)
                _controllers[i].Tick();

            if (_resultDelayActive)
            {
                _resultDelayTimer -= _timeService.DeltaTime;
                if (_resultDelayTimer <= 0f)
                {
                    _resultDelayActive = false;
                    ResultReached?.Invoke(_capturedResult);
                }
                return;
            }

            if (_session.Result != GameplayResult.None && !_resultHandled)
            {
                _resultHandled = true;
                BeginResultDelay(_session.Result);
            }
        }

        public void Dispose()
        {
        }

        private void BeginResultDelay(GameplayResult result)
        {
            if (result == GameplayResult.Defeat)
                _shipController.Deactivate();

            if (_resultDelaySeconds > 0f)
            {
                _capturedResult = result;
                _resultDelayTimer = _resultDelaySeconds;
                _resultDelayActive = true;
                return;
            }

            ResultReached?.Invoke(result);
        }
    }
}
