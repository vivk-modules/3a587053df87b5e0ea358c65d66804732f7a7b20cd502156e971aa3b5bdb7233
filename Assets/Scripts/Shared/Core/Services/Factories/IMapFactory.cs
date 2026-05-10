using Cysharp.Threading.Tasks;
using Shared.Core.Views;
using UnityEngine;

namespace Shared.Core.Services.Factories
{
    public interface IMapFactory
    {
        UniTask<IMapView> CreateMapViewAsync(Transform parent);
        UniTask<ILevelMarkerView> CreateLevelMarkerAsync(Transform parent);
        UniTask<ILevelPanelView> CreateLevelPanelAsync(Transform parent);
        UniTask<IMapLineView> CreateMapLineAsync(Transform parent);
    }
}
