using System;
using System.Collections.Generic;
using Shared.Core.Domain;
using UnityEngine;

namespace Shared.Core.Views
{
    public interface ILevelPanelView : IView
    {
        event Action StartClicked;
        event Action CloseClicked;
        RectTransform RectTransform { get; }
        void Render(string levelName, LevelState state, IReadOnlyList<string> targetRows);
        void SetVisible(bool visible);
    }
}
