using System;
using UnityEngine;

namespace Shared.Core.Views
{
    public interface IShipView : IView
    {
        event Action<IShipView, Collider2D> TriggerEntered;

        Transform Transform { get; }
        void SetPosition(Vector3 position);
    }
}
