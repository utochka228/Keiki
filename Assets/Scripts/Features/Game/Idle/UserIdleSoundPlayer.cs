using Cysharp.Threading.Tasks;
using Keiki.Core.Infrastructure.Audio.Interfaces;
using Keiki.Data.Configs.Level.Interfaces;
using Keiki.Features.Game.Idle.Interfaces;

namespace Keiki.Features.Game.Idle
{
    public class UserIdleSoundPlayer : IUserIdleSoundPlayer
    {
        private readonly IAudioService _audioService;
        private readonly ILevelConfig _levelConfig;

        public UserIdleSoundPlayer(IAudioService audioService, ILevelConfig levelConfig)
        {
            _audioService = audioService;
            _levelConfig = levelConfig;
        }

        public void Play()
        {
            _audioService.PlayWelcomeSound(_levelConfig.Category).Forget();
        }
    }
}
