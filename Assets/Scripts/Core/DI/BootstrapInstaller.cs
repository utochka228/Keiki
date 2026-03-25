using Keiki.Core.Bootstrap;
using Keiki.Core.Bootstrap.Interfaces;
using Zenject;

namespace Keiki.Core.DI
{
    public class BootstrapInstaller : MonoInstaller<BootstrapInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<IAppStartupEntryPoint>().To<MenuEntryPoint>().AsSingle();
            Container.BindInterfacesTo<Bootstrapper>().AsSingle().NonLazy();
        }
    }
}