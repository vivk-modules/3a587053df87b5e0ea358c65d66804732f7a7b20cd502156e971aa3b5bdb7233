using System;
using Shared.Core.Views;
using UnityEngine;

namespace Gameplay.Views
{
    public sealed class BulletView : MonoBehaviour, IBulletView
    {
        public event Action<IBulletView, Collider2D> TriggerEntered;

        public Transform Transform => transform;

        public void SetPosition(Vector3 position)
        {
            transform.position = position;
        }

        public void OnRent()
        {
            gameObject.SetActive(true);
        }

        public void OnReturn()
        {
            gameObject.SetActive(false);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TriggerEntered?.Invoke(this, other);
        }
    }
}
