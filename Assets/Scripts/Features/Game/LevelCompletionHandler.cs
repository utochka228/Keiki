using Cysharp.Threading.Tasks;
using Keiki.Core.Infrastructure.Audio;
using Keiki.Core.Infrastructure.Audio.Interfaces;
using Keiki.Core.Infrastructure.SceneManagement.Interfaces;
using Keiki.Data.Configs.Level.Interfaces;
using Keiki.Data.Configs.Loaders.Interfaces;
using Keiki.Features.Game.Interfaces;

namespace Keiki.Features.Game
{
    public class LevelCompletionHandler
    {
        private readonly ISceneManager _sceneManager;
        private readonly ILevelConfig _levelConfig;
        private readonly IConfigLoader<ILevelConfig> _levelConfigLoader;
        private readonly ILevelCompletionTrigger _trigger;
        private readonly IAudioService _audioService;

        public LevelCompletionHandler(ISceneManager sceneManager, ILevelConfig levelConfig, IConfigLoader<ILevelConfig> levelConfigLoader,
            ILevelCompletionTrigger trigger, IAudioService audioService)
        {
            _sceneManager = sceneManager;
            _levelConfig = levelConfig;
            _levelConfigLoader = levelConfigLoader;
            _trigger = trigger;
            _audioService = audioService;

            _trigger.OnLevelCompleted += TriggerOnOnLevelCompleted;
        }

        private void TriggerOnOnLevelCompleted()
        {
            _trigger.OnLevelCompleted -= TriggerOnOnLevelCompleted;
            
            _audioService.PlayRandomSound(AudioConstants.LevelPassedSfxCollection)
                .ContinueWith(LoadNextLevel).Forget();
        }

        private void LoadNextLevel()
        {
            var nextLevelConfig = GetNextConfig(GetCurrentConfigIndex());
            _sceneManager.LoadSceneWithDataAsync("Level", nextLevelConfig).Forget();
        }

        private int GetCurrentConfigIndex()
        {
            for (int i = 0; i < _levelConfigLoader.LoadedConfigs.Count; i++)
            {
                if (_levelConfigLoader.LoadedConfigs[i] != _levelConfig) continue;
                
                var currentIndex = i;
                return currentIndex;
            }
            
            return -1;
        }

        private ILevelConfig GetNextConfig(int currentIndex)
        {
            int nextIndex = (currentIndex + 1) % _levelConfigLoader.LoadedConfigs.Count;
            return _levelConfigLoader.LoadedConfigs[nextIndex];
        }
    }
}