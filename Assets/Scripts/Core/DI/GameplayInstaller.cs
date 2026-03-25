using Keiki.Features.Game;
using Keiki.Features.Game.Tracing;
using UnityEngine;
using Zenject;

namespace Keiki.Core.DI
{
    public class GameplayInstaller : MonoInstaller<GameplayInstaller>
    {
        [SerializeField] private TraceController _traceController;
        
        public override void InstallBindings()
        {
            BindInitializers();
            BindTracingSystem();
        }

        private void BindTracingSystem()
        {
            Container.BindInterfacesTo<TraceController>()
                .FromInstance(_traceController)
                .AsSingle()
                .NonLazy();
        }

        private void BindInitializers()
        {
            Container.BindInterfacesTo<GameplayInitializer>().AsSingle().NonLazy();
        }
    }
}