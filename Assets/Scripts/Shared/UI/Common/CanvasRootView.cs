using Shared.Core.Views;
using UnityEngine;

namespace Shared.UI.Common
{
    [RequireComponent(typeof(Canvas))]
    public sealed class CanvasRootView : MonoBehaviour, ICanvasRootView
    {
        [SerializeField] private RectTransform _screenRoot;

        public RectTransform ScreenRoot => _screenRoot != null ? _screenRoot : (RectTransform)transform;

        private void Reset()
        {
            _screenRoot = (RectTransform)transform;
        }
    }
}
