using Keiki.Core.Infrastructure.Addressable;
using Keiki.Core.Infrastructure.Addressable.Interfaces;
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
    }
}