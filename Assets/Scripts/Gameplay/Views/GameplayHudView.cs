using System;
using Shared.Core.Views;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Views
{
    public sealed class GameplayHudView : MonoBehaviour, IGameplayHudView
    {
        [SerializeField] private Text _livesText;
        [SerializeField] private Text _scoreText;
        [SerializeField] private Button _pauseButton;

        public event Action PauseClicked;

        private void Awake()
        {
            if (_pauseButton != null)
                _pauseButton.onClick.AddListener(HandlePauseClicked);
        }

        private void OnDestroy()
        {
            if (_pauseButton != null)
                _pauseButton.onClick.RemoveListener(HandlePauseClicked);
        }

        public void RenderLives(int lives)
        {
            if (_livesText != null)
                _livesText.text = $"Lives: {lives}";
        }

        public void RenderScore(int score)
        {
            if (_scoreText != null)
                _scoreText.text = $"Score: {score}";
        }

        private void HandlePauseClicked()
        {
            PauseClicked?.Invoke();
        }
    }
}
