namespace Shared.Core.Views
{
    public interface IPanelView : IView
    {
        event System.Action PrimaryClicked;
        event System.Action SecondaryClicked;
    }
}
