using System;
using Shared.Core.Domain;
using Shared.Core.Views;
using UnityEngine;
using UnityEngine.UI;

namespace Map.Views
{
    public sealed class LevelMarkerView : MonoBehaviour, ILevelMarkerView
    {
        [SerializeField] private Button _button;
        [SerializeField] private Image _background;
        [SerializeField] private Text _labelText;

        private string _levelId;

        public event Action<string> Clicked;

        public RectTransform RectTransform => (RectTransform)transform;

        public void Render(string levelId, string label, LevelState state, bool interactable)
        {
            _levelId = levelId;

            if (_labelText != null)
                _labelText.text = label;

            if (_background != null)
                _background.color = GetStateColor(state);

            if (_button != null)
                _button.interactable = interactable;
        }

        private void Awake()
        {
            if (_button != null)
                _button.onClick.AddListener(HandleClicked);
        }

        private void OnDestroy()
        {
            if (_button != null)
                _button.onClick.RemoveListener(HandleClicked);
        }

        private void HandleClicked()
        {
            if (_button != null && !_button.interactable)
                return;

            if (!string.IsNullOrEmpty(_levelId))
                Clicked?.Invoke(_levelId);
        }

        private static Color GetStateColor(LevelState state)
        {
            switch (state)
            {
                case LevelState.Completed:
                    return new Color(0.18f, 0.72f, 0.38f, 1f);
                case LevelState.Open:
                    return new Color(0.2f, 0.44f, 0.92f, 1f);
                default:
                    return new Color(0.25f, 0.27f, 0.34f, 1f);
            }
        }
    }
}
