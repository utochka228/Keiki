using Keiki.Core.Logger.Interfaces;
using Keiki.Data.Configs.Level.Interfaces;
using Keiki.Features.Game.Interfaces;
using Zenject;

namespace Keiki.Features.Game
{
    public class GameplayInitializer : IGameplayInitializer, IInitializable
    {
        private readonly ILevelConfig _levelConfig;
        private readonly ILogger _logger;

        public GameplayInitializer(ILevelConfig levelConfig, ILogger logger)
        {
            _levelConfig = levelConfig;
            _logger = logger;
        }
        
        public void Initialize()
        {
            _logger.Log("Initializing gameplay");
            _logger.Log($"Level config category is {_levelConfig.Category}, id is {_levelConfig.ID}");
        }
    }
}