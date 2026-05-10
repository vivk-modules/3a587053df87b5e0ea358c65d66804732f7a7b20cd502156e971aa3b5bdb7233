using System;
using System.Collections.Generic;
using Shared.Core.Domain;
using Shared.Core.Views;
using UnityEngine;
using UnityEngine.UI;

namespace Map.Views
{
    public sealed class LevelPanelView : MonoBehaviour, ILevelPanelView
    {
        [SerializeField] private Button _overlayButton;
        [SerializeField] private Button _closeButton;
        [SerializeField] private Button _startButton;
        [SerializeField] private Text _titleText;
        [SerializeField] private Text _stateText;
        [SerializeField] private Text _targetsText;

        public event Action StartClicked;
        public event Action CloseClicked;

        public RectTransform RectTransform => (RectTransform)transform;

        public void Render(string levelName, LevelState state, IReadOnlyList<string> targetRows)
        {
            if (_titleText != null)
                _titleText.text = levelName;

            if (_stateText != null)
                _stateText.text = state.ToString();

            if (_targetsText != null)
                _targetsText.text = targetRows == null || targetRows.Count == 0 ? "Targets: ???" : string.Join("\n", targetRows);
        }

        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }

        private void Awake()
        {
            if (_overlayButton != null)
                _overlayButton.onClick.AddListener(HandleCloseClicked);

            if (_closeButton != null)
                _closeButton.onClick.AddListener(HandleCloseClicked);

            if (_startButton != null)
                _startButton.onClick.AddListener(HandleStartClicked);
        }

        private void OnDestroy()
        {
            if (_overlayButton != null)
                _overlayButton.onClick.RemoveListener(HandleCloseClicked);

            if (_closeButton != null)
                _closeButton.onClick.RemoveListener(HandleCloseClicked);

            if (_startButton != null)
                _startButton.onClick.RemoveListener(HandleStartClicked);
        }

        private void HandleStartClicked()
        {
            StartClicked?.Invoke();
        }

        private void HandleCloseClicked()
        {
            CloseClicked?.Invoke();
        }
    }
}
