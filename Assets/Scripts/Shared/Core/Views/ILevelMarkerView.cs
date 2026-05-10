using System;
using Shared.Core.Domain;
using UnityEngine;

namespace Shared.Core.Views
{
    public interface ILevelMarkerView : IView
    {
        event Action<string> Clicked;
        RectTransform RectTransform { get; }
        void Render(string levelId, string label, LevelState state, bool interactable);
    }
}
