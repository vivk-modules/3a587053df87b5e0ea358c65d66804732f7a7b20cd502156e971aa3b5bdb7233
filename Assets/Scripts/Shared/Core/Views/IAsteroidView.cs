using System;
using Shared.Core.Services.Pooling;
using UnityEngine;

namespace Shared.Core.Views
{
    public interface IAsteroidView : IView, IPoolable
    {
        event Action<IAsteroidView, Collider2D> TriggerEntered;

        Transform Transform { get; }
        void SetPosition(Vector3 position);
        void SetScale(float size);
    }
}
