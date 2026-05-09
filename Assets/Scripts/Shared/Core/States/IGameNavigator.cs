using Cysharp.Threading.Tasks;

namespace Shared.Core.States
{
    public interface IGameNavigator
    {
        UniTask GoToMapAsync();
        UniTask StartGameplayAsync(StartGameplayPayload payload);
        UniTask PushLevelInfoAsync(string levelId);
        UniTask PushPauseAsync();
        UniTask PushVictoryAsync(GameplayResultPayload payload);
        UniTask PushDefeatAsync(GameplayResultPayload payload);
        UniTask PopAsync();
    }
}
