using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Shared.Core.Services.Factories;
using Shared.Core.Services.Pooling;
using Shared.Core.Views;
using UnityEngine;

namespace Gameplay.Pools
{
    public sealed class BulletPool : IObjectPool<IBulletView>
    {
        private readonly IBulletFactory _bulletFactory;
        private readonly Transform _parent;
        private readonly Stack<IBulletView> _available = new();
        private readonly HashSet<IBulletView> _rented = new();

        public BulletPool(IBulletFactory bulletFactory, Transform parent)
        { 
            _bulletFactory = bulletFactory;
            _parent = parent;
        }

        public async UniTask PrewarmAsync(int count)
        {
            for (int i = 0; i < count; i++)
            {
                IBulletView bullet = await _bulletFactory.CreateAsync(_parent);
                bullet.OnReturn();
                _available.Push(bullet);
            }
        }

        public IBulletView Rent()
        {
            if (_available.Count == 0)
                return null;

            IBulletView bullet = _available.Pop();
            _rented.Add(bullet);
            bullet.OnRent();
            return bullet;
        }

        public void Return(IBulletView instance)
        {
            if (instance == null || !_rented.Remove(instance))
                return;

            instance.OnReturn();
            _available.Push(instance);
        }

        public void ReturnAll()
        {
            List<IBulletView> active = new(_rented);
            foreach (IBulletView bullet in active)
                Return(bullet);
        }
    }
}
