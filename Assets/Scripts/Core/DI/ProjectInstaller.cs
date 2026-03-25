using Keiki.Core.Bootstrap;
using Keiki.Core.Logger;
using Keiki.Core.Logger.Interfaces;
using Zenject;

namespace Keiki.Core.DI
{
    public class ProjectInstaller : MonoInstaller<ProjectInstaller>
    {
        public override void InstallBindings()
        {
            BindAppSettings();
            BindLogger();
        }

        private void BindAppSettings()
        {
            Container.BindInterfacesTo<AppSettingsInitializer>().AsSingle().NonLazy();
        }

        private void BindLogger()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Container.Bind<ILogger>().To<UnityLogger>().AsSingle().WithArguments(true);
#else
            Container.Bind<ILogger>().To<UnityLogger>().AsSingle().WithArguments(false);
#endif
        }
    }
}