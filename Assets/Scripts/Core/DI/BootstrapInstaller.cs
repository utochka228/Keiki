using Keiki.Core.Bootstrap;
using Zenject;

namespace Keiki.Core.DI
{
    public class BootstrapInstaller : MonoInstaller<BootstrapInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<Bootstrapper>().AsSingle().NonLazy();
        }
    }
}