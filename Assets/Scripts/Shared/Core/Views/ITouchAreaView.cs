using System;
using UnityEngine;

namespace Shared.Core.Views
{
    public interface ITouchAreaView : IView
    {
        event Action<Vector2> PointerDown;
        event Action<Vector2> PointerDragged;
        event Action PointerUp;
    }
}
