using Shared.Configs;
using Shared.Assets;
using UnityEngine;

namespace Gameplay.Configs
{
    [CreateAssetMenu(menuName = "Astro Shooter/Configs/Ship Config", fileName = "ShipConfig")]
    public sealed class ShipConfig : ScriptableObject
    {
        [SerializeField] private string _prefabAddress = AddressableAddresses.PlayerShip;
        [SerializeField] private float _followSpeed = 12f;
        [SerializeField] private float _collisionRadius = 0.35f;
        [SerializeField] private Vector2 _screenPadding = new(0.45f, 0.7f);

        public string PrefabAddress => _prefabAddress;
        public float FollowSpeed => _followSpeed;
        public float CollisionRadius => _collisionRadius;
        public Vector2 ScreenPadding => _screenPadding;

        private void OnValidate()
        {
            ConfigValidation.RequireText(_prefabAddress, nameof(_prefabAddress), this);
            _followSpeed = Mathf.Max(0.01f, _followSpeed);
            _collisionRadius = Mathf.Max(0.01f, _collisionRadius);
            _screenPadding.x = Mathf.Max(0f, _screenPadding.x);
            _screenPadding.y = Mathf.Max(0f, _screenPadding.y);
        }
    }
}
