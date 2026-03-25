using Cysharp.Threading.Tasks;
using Keiki.Core.Infrastructure.Audio.Interfaces;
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
        private readonly IAudioService _audioService;

        public GameplayInitializer(ILevelConfig levelConfig, ILogger logger, IAudioService audioService)
        {
            _levelConfig = levelConfig;
            _logger = logger;
            _audioService = audioService;
        }
        
        public void Initialize()
        {
            _logger.Log("Initializing gameplay");
            
            _audioService.PlayWelcomeSound(_levelConfig.Category).Forget();
        }
    }
}