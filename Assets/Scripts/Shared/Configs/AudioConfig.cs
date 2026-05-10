using Shared.Core.Configs;
using UnityEngine;

namespace Shared.Configs
{
    [CreateAssetMenu(menuName = "Astro Shooter/Configs/Audio Config", fileName = "AudioConfig")]
    public sealed class AudioConfig : ScriptableObject, IAudioConfig
    {
        [SerializeField, Range(0f, 1f)] private float _masterVolume = 1f;
        [SerializeField, Range(0f, 1f)] private float _sfxVolume = 1f;

        public float MasterVolume => _masterVolume;
        public float SfxVolume => _sfxVolume;
    }
}
