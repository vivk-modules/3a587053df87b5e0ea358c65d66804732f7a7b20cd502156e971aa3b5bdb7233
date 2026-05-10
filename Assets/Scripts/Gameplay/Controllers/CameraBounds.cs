using UnityEngine;

namespace Gameplay.Controllers
{
    public readonly struct CameraBounds
    {
        public CameraBounds(float left, float right, float bottom, float top)
        {
            Left = left;
            Right = right;
            Bottom = bottom;
            Top = top;
        }

        public float Left { get; }
        public float Right { get; }
        public float Bottom { get; }
        public float Top { get; }

        public static CameraBounds FromCamera(Camera camera, Vector2 padding)
        {
            Vector3 bottomLeft = camera.ViewportToWorldPoint(new Vector3(0f, 0f, camera.nearClipPlane));
            Vector3 topRight = camera.ViewportToWorldPoint(new Vector3(1f, 1f, camera.nearClipPlane));
            return new CameraBounds(
                bottomLeft.x + padding.x,
                topRight.x - padding.x,
                bottomLeft.y + padding.y,
                topRight.y - padding.y);
        }

        public Vector3 Clamp(Vector3 position)
        {
            position.x = Mathf.Clamp(position.x, Left, Right);
            position.y = Mathf.Clamp(position.y, Bottom, Top);
            return position;
        }
    }
}
