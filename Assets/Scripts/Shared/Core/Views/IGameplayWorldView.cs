using UnityEngine;

namespace Shared.Core.Views
{
    public interface IGameplayWorldView : IView
    {
        Transform WorldRoot { get; }
    }
}
