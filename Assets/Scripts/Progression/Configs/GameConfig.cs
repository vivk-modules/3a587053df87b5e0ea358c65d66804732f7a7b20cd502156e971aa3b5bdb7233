using UnityEngine;

namespace Progression.Configs
{
    [CreateAssetMenu(menuName = "Astro Shooter/Configs/Game Config", fileName = "GameConfig")]
    public sealed class GameConfig : ScriptableObject
    {
        [SerializeField] private int _defaultLives = 3;
        [SerializeField] private int _globalSeed = 123456;
        [SerializeField] private float _defaultFireInterval = 0.25f;
        [SerializeField] private float _resultDelaySeconds = 1f;
        [SerializeField] private float _cameraPadding = 0.35f;

        public int DefaultLives => _defaultLives;
        public int GlobalSeed => _globalSeed;
        public float DefaultFireInterval => _defaultFireInterval;
        public float ResultDelaySeconds => _resultDelaySeconds;
        public float CameraPadding => _cameraPadding;

        private void OnValidate()
        {
            _defaultLives = Mathf.Max(1, _defaultLives);
            _defaultFireInterval = Mathf.Max(0.01f, _defaultFireInterval);
            _resultDelaySeconds = Mathf.Max(0f, _resultDelaySeconds);
            _cameraPadding = Mathf.Max(0f, _cameraPadding);
        }
    }
}
