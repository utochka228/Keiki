using System;
using Cysharp.Threading.Tasks;

namespace Keiki.Features.Menu.Interfaces
{
    /// <summary>
    /// Provides functionality for the MenuView to be offered.
    /// Implements properties and commands to which the view can data bind to.
    /// Notifies the view of changes to the model.
    /// </summary>
    public interface IMenuViewModel
    {
        event Action<ILevelItemViewModel> OnLevelSelected;
        ILevelItemViewModel[] Levels { get; }
        UniTask LoadAsync();
    }
}