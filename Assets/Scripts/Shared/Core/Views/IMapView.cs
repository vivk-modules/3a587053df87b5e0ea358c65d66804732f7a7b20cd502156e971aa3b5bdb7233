using UnityEngine;

namespace Shared.Core.Views
{
    public interface IMapView : IView
    {
        RectTransform MarkerRoot { get; }
        RectTransform LineRoot { get; }
        RectTransform PanelRoot { get; }
        void SetContentSize(Vector2 size);
    }
}
