using Shared.Core.Views;
using UnityEngine;
using UnityEngine.UI;

namespace Map.Views
{
    public sealed class MapLineRenderer : MaskableGraphic, IMapLineView
    {
        [SerializeField] private float _thickness = 8f;
        [SerializeField] private Color _completedColor = new(0.18f, 0.72f, 0.38f, 1f);
        [SerializeField] private Color _lockedColor = new(0.34f, 0.36f, 0.46f, 1f);

        private Vector2 _from;
        private Vector2 _to;

        public RectTransform RectTransform => rectTransform;

        public void Render(Vector2 from, Vector2 to, bool completedPath)
        {
            _from = from;
            _to = to;
            color = completedPath ? _completedColor : _lockedColor;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();

            Vector2 direction = _to - _from;
            if (direction.sqrMagnitude <= 0.0001f)
                return;

            Vector2 normal = new Vector2(-direction.y, direction.x).normalized * (_thickness * 0.5f);
            UIVertex vertex = UIVertex.simpleVert;
            vertex.color = color;

            vertex.position = _from - normal;
            vh.AddVert(vertex);
            vertex.position = _from + normal;
            vh.AddVert(vertex);
            vertex.position = _to + normal;
            vh.AddVert(vertex);
            vertex.position = _to - normal;
            vh.AddVert(vertex);

            vh.AddTriangle(0, 1, 2);
            vh.AddTriangle(2, 3, 0);
        }
    }
}
