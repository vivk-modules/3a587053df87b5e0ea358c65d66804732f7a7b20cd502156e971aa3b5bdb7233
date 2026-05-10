using System;
using Shared.Core.Services.Pooling;
using UnityEngine;

namespace Shared.Core.Views
{
    public interface IBulletView : IView, IPoolable
    {
        event Action<IBulletView, Collider2D> TriggerEntered;

        Transform Transform { get; }
        void SetPosition(Vector3 position);
    }
}
