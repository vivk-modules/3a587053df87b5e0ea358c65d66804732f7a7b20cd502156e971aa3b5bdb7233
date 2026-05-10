using UnityEngine;

namespace Shared.Core.Views
{
    public interface IMapLineView : IView
    {
        RectTransform RectTransform { get; }
        void Render(Vector2 from, Vector2 to, bool completedPath);
    }
}
