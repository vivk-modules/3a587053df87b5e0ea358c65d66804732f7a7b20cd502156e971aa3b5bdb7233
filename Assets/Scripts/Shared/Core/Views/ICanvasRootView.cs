using UnityEngine;

namespace Shared.Core.Views
{
    public interface ICanvasRootView : IView
    {
        RectTransform ScreenRoot { get; }
    }
}
