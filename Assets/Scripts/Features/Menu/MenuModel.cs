using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Keiki.Core.Logger.Interfaces;
using Keiki.Data.Configs.Level.Interfaces;
using Keiki.Data.Configs.Loaders.Interfaces;
using Keiki.Features.Menu.Interfaces;

namespace Keiki.Features.Menu
{
    [Serializable]
    public class MenuModel : IMenuModel
    {
        private readonly ILogger _logger;
        private readonly IConfigLoader<ILevelConfig> _configLoader;

        public IEnumerable<ILevelConfig> Levels { get; private set; }

        public MenuModel(IConfigLoader<ILevelConfig> configLoader, ILogger logger)
        {
            _logger = logger;
            _configLoader = configLoader;
        }
        
        public async UniTask LoadAsync()
        {
            _logger.Log("Loading menu model");
            
            Levels = await _configLoader.LoadAllAsync();
            
            _logger.Log("Menu model loading finished.");
        }
    }
}