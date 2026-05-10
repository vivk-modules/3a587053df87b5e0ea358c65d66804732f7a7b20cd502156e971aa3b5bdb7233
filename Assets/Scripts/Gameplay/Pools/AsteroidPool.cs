using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Shared.Core.Domain;
using Shared.Core.Services.Factories;
using Shared.Core.Services.Pooling;
using Shared.Core.Views;
using UnityEngine;

namespace Gameplay.Pools
{
    public sealed class AsteroidPool : IAsteroidPool
    {
        private readonly IAsteroidFactory _asteroidFactory;
        private readonly Transform _parent;
        private readonly Dictionary<AsteroidType, Stack<IAsteroidView>> _available = new();
        private readonly Dictionary<IAsteroidView, AsteroidType> _rented = new();

        public AsteroidPool(IAsteroidFactory asteroidFactory, Transform parent)
        {
            _asteroidFactory = asteroidFactory;
            _parent = parent;
        }

        public async UniTask PrewarmAsync(IReadOnlyDictionary<AsteroidType, int> counts)
        {
            foreach (KeyValuePair<AsteroidType, int> count in counts)
            {
                Stack<IAsteroidView> stack = GetAvailableStack(count.Key);
                for (int i = 0; i < count.Value; i++)
                {
                    IAsteroidView asteroid = await _asteroidFactory.CreateAsync(count.Key, _parent);
                    asteroid.OnReturn();
                    stack.Push(asteroid);
                }
            }
        }

        public IAsteroidView Rent(AsteroidType type)
        {
            Stack<IAsteroidView> stack = GetAvailableStack(type);
            if (stack.Count == 0)
                return null;

            IAsteroidView asteroid = stack.Pop();
            _rented.Add(asteroid, type);
            asteroid.OnRent();
            return asteroid;
        }

        public void Return(AsteroidType type, IAsteroidView instance)
        {
            if (instance == null || !_rented.Remove(instance))
                return;

            instance.OnReturn();
            GetAvailableStack(type).Push(instance);
        }

        public void ReturnAll()
        {
            List<KeyValuePair<IAsteroidView, AsteroidType>> active = new(_rented.Count);
            foreach (KeyValuePair<IAsteroidView, AsteroidType> asteroid in _rented)
                active.Add(asteroid);

            foreach (KeyValuePair<IAsteroidView, AsteroidType> asteroid in active)
                Return(asteroid.Value, asteroid.Key);
        }

        private Stack<IAsteroidView> GetAvailableStack(AsteroidType type)
        {
            if (!_available.TryGetValue(type, out Stack<IAsteroidView> stack))
            {
                stack = new Stack<IAsteroidView>();
                _available.Add(type, stack);
            }

            return stack;
        }
    }
}
