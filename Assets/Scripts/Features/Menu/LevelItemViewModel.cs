using Keiki.Data.Configs.Level;
using Keiki.Data.Configs.Level.Interfaces;
using Keiki.Features.Menu.Interfaces;
using UnityEngine;

namespace Keiki.Features.Menu
{
    public class LevelItemViewModel : ILevelItemViewModel
    {
        private readonly ILevelConfig _levelConfig;

        public Color Color => _levelConfig.Color;
        public LevelCategory Category => _levelConfig.Category;
        public string ID => _levelConfig.ID;
        
        
        public LevelItemViewModel(ILevelConfig levelConfig)
        {
            _levelConfig = levelConfig;
        }
    }
}