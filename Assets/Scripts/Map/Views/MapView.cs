using Shared.Core.Views;
using UnityEngine;

namespace Map.Views
{
    public sealed class MapView : MonoBehaviour, IMapView
    {
        [SerializeField] private RectTransform _contentRoot;
        [SerializeField] private RectTransform _markerRoot;
        [SerializeField] private RectTransform _lineRoot;
        [SerializeField] private RectTransform _panelRoot;

        public RectTransform MarkerRoot => _markerRoot;
        public RectTransform LineRoot => _lineRoot;
        public RectTransform PanelRoot => _panelRoot;

        public void SetContentSize(Vector2 size)
        {
            if (_contentRoot != null)
                _contentRoot.sizeDelta = size;
        }

        private void OnValidate()
        {
            if (_contentRoot == null)
                _contentRoot = transform.Find("Viewport/Content") as RectTransform;

            if (_contentRoot == null)
                return;

            if (_lineRoot == null)
                _lineRoot = _contentRoot.Find("Lines") as RectTransform;

            if (_markerRoot == null)
                _markerRoot = _contentRoot.Find("Markers") as RectTransform;

            if (_panelRoot == null)
                _panelRoot = transform as RectTransform;
        }
    }
}
