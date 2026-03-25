using System;
using Cysharp.Threading.Tasks;
using Keiki.Data.Configs.Level;
using Keiki.Data.Configs.Level.Interfaces;
using UnityEngine;
using Zenject;

namespace Keiki.Features.Menu.Interfaces
{
    /// <summary>
    /// A model for a level item in the menu.
    /// It's capable of displaying a changed state of view or so on
    /// </summary>
    public interface ILevelItemViewModel
    {
        event Action<ILevelItemViewModel> OnSelected;
        
        Color Color { get; }
        LevelCategory Category { get; }
        string ID { get; }
        string IconAddress { get; }
        ILevelConfig LevelConfig { get; }

        UniTask<Sprite> LoadIcon();
        void Select();

        public class Factory : PlaceholderFactory<ILevelConfig, ILevelItemViewModel>
        {
        }
    }
}