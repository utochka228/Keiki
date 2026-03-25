using Keiki.Features.Game;
using Zenject;

namespace Keiki.Core.DI
{
    public class GameplayInstaller : MonoInstaller<GameplayInstaller>
    {
        public override void InstallBindings()
        {
            BindInitializers();
        }

        private void BindInitializers()
        {
            Container.BindInterfacesTo<GameplayInitializer>().AsSingle().NonLazy();
        }
    }
}