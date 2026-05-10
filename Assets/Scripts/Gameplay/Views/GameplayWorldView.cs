using Shared.Core.Views;
using UnityEngine;

namespace Gameplay.Views
{
    public sealed class GameplayWorldView : MonoBehaviour, IGameplayWorldView
    {
        [SerializeField] private Transform _worldRoot;

        public Transform WorldRoot => _worldRoot != null ? _worldRoot : transform;
    }
}
