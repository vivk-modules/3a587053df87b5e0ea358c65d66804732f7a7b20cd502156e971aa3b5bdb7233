using UnityEngine;
using Shared.Assets;

namespace Shared.Configs
{
    [CreateAssetMenu(menuName = "Astro Shooter/Configs/Camera Config", fileName = "CameraConfig")]
    public sealed class CameraConfig : ScriptableObject
    {
        [SerializeField] private string _prefabAddress = AddressableAddresses.MainCamera;
        [SerializeField] private Vector3 _position = new(0f, 0f, -10f);
        [SerializeField] private CameraClearFlags _clearFlags = CameraClearFlags.SolidColor;
        [SerializeField] private Color _backgroundColor = new(0.02f, 0.025f, 0.055f, 1f);
        [SerializeField] private bool _orthographic = true;
        [SerializeField] private float _orthographicSize = 6f;
        [SerializeField] private float _nearClipPlane = 0.1f;
        [SerializeField] private float _farClipPlane = 100f;
        [SerializeField] private float _depth = 0f;
        [SerializeField] private int _cullingMask = ~0;

        public string PrefabAddress => _prefabAddress;
        public Vector3 Position => _position;
        public CameraClearFlags ClearFlags => _clearFlags;
        public Color BackgroundColor => _backgroundColor;
        public bool Orthographic => _orthographic;
        public float OrthographicSize => _orthographicSize;
        public float NearClipPlane => _nearClipPlane;
        public float FarClipPlane => _farClipPlane;
        public float Depth => _depth;
        public int CullingMask => _cullingMask;

        private void OnValidate()
        {
            ConfigValidation.RequireText(_prefabAddress, nameof(_prefabAddress), this);
            _orthographicSize = Mathf.Max(0.01f, _orthographicSize);
            _nearClipPlane = Mathf.Max(0.01f, _nearClipPlane);
            _farClipPlane = Mathf.Max(_nearClipPlane + 0.01f, _farClipPlane);
        }
    }
}
