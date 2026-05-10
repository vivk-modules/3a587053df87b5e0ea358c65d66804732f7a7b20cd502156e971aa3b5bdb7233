using System;
using Shared.Core.Services;
using Shared.Core.Views;
using UnityEngine;

namespace Gameplay.Input
{
    public sealed class PlayerInputService : IPlayerInputService, IDisposable
    {
        private readonly ITouchAreaView _touchAreaView;

        public PlayerInputService(ITouchAreaView touchAreaView)
        {
            _touchAreaView = touchAreaView;
            _touchAreaView.PointerDown += HandlePointerDown;
            _touchAreaView.PointerDragged += HandlePointerDragged;
            _touchAreaView.PointerUp += HandlePointerUp;
        }

        public bool IsTouchActive { get; private set; }
        public Vector2 ScreenPosition { get; private set; }

        public event Action<Vector2> PointerDown;
        public event Action<Vector2> PointerDragged;
        public event Action PointerUp;

        public void Dispose()
        {
            _touchAreaView.PointerDown -= HandlePointerDown;
            _touchAreaView.PointerDragged -= HandlePointerDragged;
            _touchAreaView.PointerUp -= HandlePointerUp;
        }

        private void HandlePointerDown(Vector2 position)
        {
            IsTouchActive = true;
            ScreenPosition = position;
            PointerDown?.Invoke(position);
        }

        private void HandlePointerDragged(Vector2 position)
        {
            ScreenPosition = position;
            PointerDragged?.Invoke(position);
        }

        private void HandlePointerUp()
        {
            IsTouchActive = false;
            PointerUp?.Invoke();
        }
    }
}
