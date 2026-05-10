using Cysharp.Threading.Tasks;
using Gameplay.States;
using Map.States;
using Shared.Core.States;

namespace App.Navigation
{
    public sealed class GameNavigator : IGameNavigator
    {
        private readonly IGameStateMachine _stateMachine;

        public GameNavigator(IGameStateMachine stateMachine)
        {
            _stateMachine = stateMachine;
        }

        public UniTask GoToMapAsync()
        {
            return _stateMachine.EnterAsync<MapState>();
        }

        public UniTask StartGameplayAsync(StartGameplayPayload payload)
        {
            return _stateMachine.EnterAsync<GameplayState, StartGameplayPayload>(payload);
        }

        public UniTask PushLevelInfoAsync(string levelId)
        {
            return _stateMachine.PushAsync<LevelInfoState, string>(levelId);
        }

        public UniTask PushPauseAsync()
        {
            return _stateMachine.PushAsync<PauseState>();
        }

        public UniTask PushVictoryAsync(GameplayResultPayload payload)
        {
            return _stateMachine.PushAsync<VictoryState, GameplayResultPayload>(payload);
        }

        public UniTask PushDefeatAsync(GameplayResultPayload payload)
        {
            return _stateMachine.PushAsync<DefeatState, GameplayResultPayload>(payload);
        }

        public UniTask PopAsync()
        {
            return _stateMachine.PopAsync();
        }
    }
}
