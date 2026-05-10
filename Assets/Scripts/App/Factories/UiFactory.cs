using Cysharp.Threading.Tasks;
using Gameplay.Views;
using Shared.Configs;
using Shared.Core.Services;
using Shared.Core.Services.Factories;
using Shared.Core.Views;
using Shared.UI.Common;
using Shared.UI.Input;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace App.Factories
{
    public sealed class UiFactory : IUiFactory
    {
        private readonly IAssetProvider _assetProvider;
        private readonly UiPrefabCatalog _prefabCatalog;

        public UiFactory(IAssetProvider assetProvider, UiPrefabCatalog prefabCatalog)
        {
            _assetProvider = assetProvider;
            _prefabCatalog = prefabCatalog;
        }

        public async UniTask<ICanvasRootView> CreateCanvasRootAsync()
        {
            await EnsureEventSystemAsync();
            return await _assetProvider.InstantiateAsync<CanvasRootView>(_prefabCatalog.CanvasRootPrefabAddress);
        }

        public async UniTask<IGameplayHudView> CreateGameplayHudAsync(Transform parent)
        {
            return await _assetProvider.InstantiateAsync<GameplayHudView>(_prefabCatalog.GameplayHudPrefabAddress, parent);
        }

        public async UniTask<IPanelView> CreatePausePanelAsync(Transform parent)
        {
            return await _assetProvider.InstantiateAsync<PanelView>(_prefabCatalog.PausePanelPrefabAddress, parent);
        }

        public async UniTask<IPanelView> CreateVictoryPanelAsync(Transform parent)
        {
            return await _assetProvider.InstantiateAsync<PanelView>(_prefabCatalog.VictoryPanelPrefabAddress, parent);
        }

        public async UniTask<IPanelView> CreateDefeatPanelAsync(Transform parent)
        {
            return await _assetProvider.InstantiateAsync<PanelView>(_prefabCatalog.DefeatPanelPrefabAddress, parent);
        }

        public ITouchAreaView CreateTouchArea(RectTransform parent)
        {
            GameObject gameObject = new("TouchArea", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(TouchAreaView));
            gameObject.transform.SetParent(parent, false);

            RectTransform rectTransform = gameObject.GetComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;

            Image image = gameObject.GetComponent<Image>();
            image.color = new Color(1f, 1f, 1f, 0f);
            image.raycastTarget = true;

            rectTransform.SetAsFirstSibling();

            return gameObject.GetComponent<TouchAreaView>();
        }

        private async UniTask EnsureEventSystemAsync()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null)
                return;

            await _assetProvider.InstantiateAsync<EventSystem>(_prefabCatalog.EventSystemPrefabAddress);
        }
    }
}
