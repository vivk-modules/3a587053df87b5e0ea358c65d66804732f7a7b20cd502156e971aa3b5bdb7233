using System;
using Shared.Core.Views;
using UnityEngine;
using UnityEngine.UI;

namespace Shared.UI.Common
{
    public sealed class PanelView : MonoBehaviour, IPanelView
    {
        [SerializeField] private Button _overlayButton;
        [SerializeField] private Button _primaryButton;
        [SerializeField] private Button _secondaryButton;

        public event Action PrimaryClicked;
        public event Action SecondaryClicked;

        private void Awake()
        {
            if (_overlayButton != null)
                _overlayButton.onClick.AddListener(HandlePrimaryClicked);

            if (_primaryButton != null)
                _primaryButton.onClick.AddListener(HandlePrimaryClicked);

            if (_secondaryButton != null)
                _secondaryButton.onClick.AddListener(HandleSecondaryClicked);
        }

        private void OnDestroy()
        {
            if (_overlayButton != null)
                _overlayButton.onClick.RemoveListener(HandlePrimaryClicked);

            if (_primaryButton != null)
                _primaryButton.onClick.RemoveListener(HandlePrimaryClicked);

            if (_secondaryButton != null)
                _secondaryButton.onClick.RemoveListener(HandleSecondaryClicked);
        }

        private void HandlePrimaryClicked()
        {
            PrimaryClicked?.Invoke();
        }

        private void HandleSecondaryClicked()
        {
            SecondaryClicked?.Invoke();
        }
    }
}
