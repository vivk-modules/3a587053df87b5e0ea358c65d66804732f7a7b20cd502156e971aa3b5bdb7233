using System;
using Shared.Core.Views;
using UnityEngine;

namespace Gameplay.Views
{
    public sealed class ShipView : MonoBehaviour, IShipView
    {
        public event Action<IShipView, Collider2D> TriggerEntered;

        public Transform Transform => transform;

        public void SetPosition(Vector3 position)
        {
            transform.position = position;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TriggerEntered?.Invoke(this, other);
        }
    }
}
