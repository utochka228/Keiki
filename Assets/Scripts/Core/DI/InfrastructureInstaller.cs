using Keiki.Core.Infrastructure.Addressable;
using Keiki.Core.Infrastructure.Addressable.Interfaces;
using Zenject;

namespace Keiki.Core.DI
{
    public class InfrastructureInstaller : MonoInstaller<InfrastructureInstaller>
    {
        public override void InstallBindings()
        {
            BindAddressables();
        }
        
        private void BindAddressables()
        {
            Container.Bind<IAddressableService>()
                .To<AddressableService>()
                .AsSingle();
        }
    }
}