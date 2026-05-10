namespace Shared.Core.Views
{
    public interface IGameplayHudView : IView
    {
        event System.Action PauseClicked;

        void RenderLives(int lives);
        void RenderScore(int score);
    }
}
