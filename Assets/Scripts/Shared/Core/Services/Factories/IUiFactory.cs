using Cysharp.Threading.Tasks;
using Shared.Core.Views;
using UnityEngine;

namespace Shared.Core.Services.Factories
{
    public interface IUiFactory
    {
        UniTask<ICanvasRootView> CreateCanvasRootAsync();
        UniTask<IGameplayHudView> CreateGameplayHudAsync(Transform parent);
        UniTask<IPanelView> CreatePausePanelAsync(Transform parent);
        UniTask<IPanelView> CreateVictoryPanelAsync(Transform parent);
        UniTask<IPanelView> CreateDefeatPanelAsync(Transform parent);
        ITouchAreaView CreateTouchArea(RectTransform parent);
    }
}
