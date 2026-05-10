using System.Collections.Generic;
using Shared.Core.Services;
using UnityEngine;

namespace Gameplay.Controllers
{
    public sealed class UpdateDispatcher : MonoBehaviour, IUpdateDispatcher
    {
        private readonly List<ITickable> _tickables = new();
        private bool _disposed;

        public void Add(ITickable tickable)
        {
            if (!_disposed)
                _tickables.Add(tickable);
        }

        private void Update()
        {
            for (int i = 0; i < _tickables.Count; i++)
                _tickables[i].Tick();
        }

        public void Dispose()
        {
            if (_disposed) return;
            _tickables.Clear();
            _disposed = true;
            if (Application.isPlaying)
                Destroy(this);
        }
    }
}
