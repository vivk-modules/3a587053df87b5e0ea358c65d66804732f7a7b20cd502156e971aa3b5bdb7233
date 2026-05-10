using System;
using System.Collections.Generic;
using System.Linq;
using Gameplay.States;
using Shared.Core.Domain;
using Shared.Core.Services;
using Shared.Core.Services.Pooling;
using Shared.Core.Views;
using UnityEngine;

namespace Gameplay.Controllers
{
    public sealed class ShootingController : ITickable, IDisposable
    {
        public event Func<Collider2D, bool> BulletHit;

        private readonly IPlayerInputService _inputService;
        private readonly ITimeService _timeService;
        private readonly IObjectPool<IBulletView> _bulletPool;
        private readonly IShipView _shipView;
        private readonly IAudioService _audioService;
        private readonly GameplaySessionModel _session;
        private readonly float _bulletSpeed;
        private readonly float _bulletLifetime;
        private readonly float _fireInterval;
        private readonly CameraBounds _bounds;
        private readonly List<ActiveBullet> _activeBullets = new();
        private float _fireTimer;

        public ShootingController(
            IPlayerInputService inputService,
            ITimeService timeService,
            IObjectPool<IBulletView> bulletPool,
            IShipView shipView,
            IAudioService audioService,
            ICameraProvider cameraProvider,
            GameplayStateConfig config,
            GameplaySessionModel session)
        {
            _inputService = inputService;
            _timeService = timeService;
            _bulletPool = bulletPool;
            _shipView = shipView;
            _audioService = audioService;
            _session = session;
            _bulletSpeed = Mathf.Max(0.01f, config.BulletSpeed);
            _bulletLifetime = Mathf.Max(0.01f, config.BulletLifetime);
            _fireInterval = Mathf.Max(0.01f, config.BulletFireInterval);
            _bounds = CameraBounds.FromCamera(cameraProvider.Camera, Vector2.zero);
        }

        public void Tick()
        {
            float deltaTime = _timeService.DeltaTime;

            if (_session.Result != GameplayResult.Defeat)
                TickShooting(deltaTime);

            TickBullets(deltaTime);
        }

        public void Dispose()
        {
            _activeBullets.Clear();
        }

        private void TickShooting(float deltaTime)
        {
            _fireTimer -= deltaTime;
            if (!_inputService.IsTouchActive || _fireTimer > 0f)
                return;

            Fire();
            _fireTimer = _fireInterval;
        }

        private void TickBullets(float deltaTime)
        {
            for (int i = _activeBullets.Count - 1; i >= 0; i--)
            {
                ActiveBullet bullet = _activeBullets[i];
                bullet.Age += deltaTime;

                Vector3 position = bullet.View.Transform.position;
                position.y += _bulletSpeed * deltaTime;
                bullet.View.SetPosition(position);

                if (bullet.Age >= _bulletLifetime || position.y > _bounds.Top)
                {
                    _bulletPool.Return(bullet.View);
                    bullet.View.TriggerEntered -= HandleBulletTriggerEntered;
                    _activeBullets.RemoveAt(i);
                    continue;
                }

                _activeBullets[i] = bullet;
            }
        }

        private void Fire()
        {
            IBulletView bullet = _bulletPool.Rent();
            if (bullet == null)
                return;

            Vector3 position = _shipView.Transform.position;
            position.y += 0.45f;
            bullet.SetPosition(position);
            bullet.TriggerEntered += HandleBulletTriggerEntered;
            _activeBullets.Add(new ActiveBullet(bullet));
            _audioService?.PlayShoot();
        }

        private void HandleBulletTriggerEntered(IBulletView bullet, Collider2D other)
        {
            for (int i = _activeBullets.Count - 1; i >= 0; i--)
            {
                if (!ReferenceEquals(_activeBullets[i].View, bullet))
                    continue;

                if (!NotifyBulletHit(other))
                    return;

                ReturnBullet(bullet);
                _activeBullets.RemoveAt(i);
                return;
            }
        }

        private bool NotifyBulletHit(Collider2D other)
        {
            if (BulletHit == null)
                return false;

            return BulletHit.GetInvocationList().Cast<Func<Collider2D, bool>>().Any(handler => handler(other));
        }

        private void ReturnBullet(IBulletView bullet)
        {
            bullet.TriggerEntered -= HandleBulletTriggerEntered;
            _bulletPool.Return(bullet);
        }

        private struct ActiveBullet
        {
            public ActiveBullet(IBulletView view)
            {
                View = view;
                Age = 0f;
            }

            public IBulletView View { get; }
            public float Age { get; set; }
        }
    }
}
