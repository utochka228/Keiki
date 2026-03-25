using Keiki.Core.Infrastructure.Addressable;
using Keiki.Core.Infrastructure.Addressable.Interfaces;
using Keiki.Core.Infrastructure.Audio;
using Keiki.Core.Infrastructure.Audio.Interfaces;
using Keiki.Core.Infrastructure.SceneManagement;
using Keiki.Core.Infrastructure.SceneManagement.Interfaces;
using Keiki.Data.Configs.Level.Interfaces;
using Keiki.Data.Configs.Loaders;
using Keiki.Data.Configs.Loaders.Interfaces;
using Zenject;

namespace Keiki.Core.DI
{
    public class InfrastructureInstaller : MonoInstaller<InfrastructureInstaller>
    {
        public override void InstallBindings()
        {
            BindConfigurations();
            BindAddressables();
            BindSceneManagement();
            BindAudio();
        }

        private void BindAudio()
        {
            Container.Bind<IAudioService>()
                .To<AudioService>()
                .AsSingle();
        }

        private void BindConfigurations()
        {
            Container.Bind<IConfigLoader<ILevelConfig>>().To<LevelConfigLoader>().AsSingle();
        }

        private void BindAddressables()
        {
            Container.Bind<IAddressableService>()
                .To<AddressableService>()
                .AsSingle();
        }

        private void BindSceneManagement()
        {
            Container.Bind<ISceneManager>()
                .To<SceneManager>()
                .AsSingle();
        }
    }
}