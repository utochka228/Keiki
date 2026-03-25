using Keiki.Data.Configs.Level;
using UnityEngine;

namespace Keiki.Features.Menu.Interfaces
{
    /// <summary>
    /// A model for a level item in the menu.
    /// It's capable of displaying a changed state of view or so on
    /// </summary>
    public interface ILevelItemViewModel
    {
        Color Color { get; }
        LevelCategory Category { get; }
        string ID { get; }
    }
}