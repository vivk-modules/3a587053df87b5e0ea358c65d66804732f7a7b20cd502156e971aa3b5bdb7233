using System;
using UnityEngine;

namespace Shared.Core.Services
{
    public interface IPlayerInputService
    {
        bool IsTouchActive { get; }
        Vector2 ScreenPosition { get; }
        event Action<Vector2> PointerDown;
        event Action<Vector2> PointerDragged;
        event Action PointerUp;
    }
}
