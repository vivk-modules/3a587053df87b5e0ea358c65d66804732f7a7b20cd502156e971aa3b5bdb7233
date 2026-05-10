using UnityEngine;
using Shared.Assets;

namespace Shared.Configs
{
    [CreateAssetMenu(menuName = "Astro Shooter/Configs/UI Prefab Catalog", fileName = "UiPrefabCatalog")]
    public sealed class UiPrefabCatalog : ScriptableObject
    {
        [SerializeField] private string _canvasRootPrefabAddress = AddressableAddresses.CanvasRoot;
        [SerializeField] private string _eventSystemPrefabAddress = AddressableAddresses.EventSystem;
        [SerializeField] private string _gameplayHudPrefabAddress = AddressableAddresses.GameplayHud;
        [SerializeField] private string _pausePanelPrefabAddress = AddressableAddresses.PausePanel;
        [SerializeField] private string _victoryPanelPrefabAddress = AddressableAddresses.VictoryPanel;
        [SerializeField] private string _defeatPanelPrefabAddress = AddressableAddresses.DefeatPanel;

        public string CanvasRootPrefabAddress => _canvasRootPrefabAddress;
        public string EventSystemPrefabAddress => _eventSystemPrefabAddress;
        public string GameplayHudPrefabAddress => _gameplayHudPrefabAddress;
        public string PausePanelPrefabAddress => _pausePanelPrefabAddress;
        public string VictoryPanelPrefabAddress => _victoryPanelPrefabAddress;
        public string DefeatPanelPrefabAddress => _defeatPanelPrefabAddress;

        private void OnValidate()
        {
            ConfigValidation.RequireText(_canvasRootPrefabAddress, nameof(_canvasRootPrefabAddress), this);
            ConfigValidation.RequireText(_eventSystemPrefabAddress, nameof(_eventSystemPrefabAddress), this);
            ConfigValidation.RequireText(_gameplayHudPrefabAddress, nameof(_gameplayHudPrefabAddress), this);
            ConfigValidation.RequireText(_pausePanelPrefabAddress, nameof(_pausePanelPrefabAddress), this);
            ConfigValidation.RequireText(_victoryPanelPrefabAddress, nameof(_victoryPanelPrefabAddress), this);
            ConfigValidation.RequireText(_defeatPanelPrefabAddress, nameof(_defeatPanelPrefabAddress), this);
        }
    }
}
