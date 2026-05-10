using System;
using Cysharp.Threading.Tasks;
using Gameplay.States;
using Shared.Core.Services;
using Shared.Core.Views;
using UnityEngine;

namespace Gameplay.Controllers
{
    public sealed class ShipController : IInitializable, ITickable, IDisposable
    {
        private readonly IShipView _shipView;
        private readonly IPlayerInputService _inputService;
        private readonly ITimeService _timeService;
        private readonly Camera _gameplayCamera;
        private readonly float _followSpeed;
        private readonly CameraBounds _bounds;
        private Vector3 _targetWorldPosition;

        public ShipController(
            IShipView shipView,
            IPlayerInputService inputService,
            ITimeService timeService,
            ICameraProvider cameraProvider,
            GameplayStateConfig config)
        {
            _shipView = shipView;
            _inputService = inputService;
            _timeService = timeService;
            _gameplayCamera = cameraProvider.Camera;
            _followSpeed = Mathf.Max(0.01f, config.ShipFollowSpeed);
            _bounds = CameraBounds.FromCamera(_gameplayCamera, config.ShipScreenPadding);
            _targetWorldPosition = shipView.Transform.position;
        }

        public UniTask InitializeAsync()
        {
            _inputService.PointerDown += HandlePointerPosition;
            _inputService.PointerDragged += HandlePointerPosition;
            return UniTask.CompletedTask;
        }

        public void Tick()
        {
            Vector3 current = _shipView.Transform.position;
            Vector3 next = Vector3.MoveTowards(current, _targetWorldPosition, _followSpeed * _timeService.DeltaTime);
            _shipView.SetPosition(_bounds.Clamp(next));
        }

        public void Deactivate()
        {
            if (_shipView is Component component)
                component.gameObject.SetActive(false);
        }

        public void Dispose()
        {
            _inputService.PointerDown -= HandlePointerPosition;
            _inputService.PointerDragged -= HandlePointerPosition;
        }

        private void HandlePointerPosition(Vector2 screenPosition)
        {
            Vector3 worldPosition = _gameplayCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, -_gameplayCamera.transform.position.z));
            worldPosition.z = _shipView.Transform.position.z;
            _targetWorldPosition = _bounds.Clamp(worldPosition);
        }
    }
}
