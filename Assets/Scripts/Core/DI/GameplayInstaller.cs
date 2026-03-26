using Keiki.Features.Game;
using Keiki.Features.Game.Idle;
using Keiki.Features.Game.Idle.Configs;
using Keiki.Features.Game.Idle.Interfaces;
using Keiki.Features.Game.Tracing;
using Keiki.Features.Game.Tracing.Configs;
using UnityEngine;
using Zenject;

namespace Keiki.Core.DI
{
    public class GameplayInstaller : MonoInstaller<GameplayInstaller>
    {
        [SerializeField] private TraceTipSettings _traceTipSettings;
        [SerializeField] private TraceController _traceController;
        [SerializeField] private UserIdleTraceLineSettings _userIdleTraceLineSettings;
        [SerializeField] private UserIdleFingerSettings _userIdleFingerSettings;
        
        public override void InstallBindings()
        {
            BindConfigs();
            BindInitializers();
            BindTracingSystem();
            BindGameHandlers();
        }

        private void BindConfigs()
        {
            Container.BindInstance(GetTraceLineSettings()).AsSingle();
            Container.BindInstance(GetFingerSettings()).AsSingle();
            Container.BindInstance(_traceTipSettings).AsSingle();
        }

        private void BindGameHandlers()
        {
            Container.BindInterfacesAndSelfTo<UserIdleSoundPlayer>().AsSingle();
            Container.Bind<UserIdleTraceLinePresenter>().AsSingle();
            Container.Bind<UserIdleFingerPresenter>().AsSingle();
            Container.Bind<IUserIdleVisualTipsPresenter>().To<UserIdleVisualTipsPresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<UserIdleHandler>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<LevelCompletionHandler>().AsSingle().NonLazy();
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

        private UserIdleTraceLineSettings GetTraceLineSettings()
        {
            return _userIdleTraceLineSettings != null ? _userIdleTraceLineSettings : UserIdleTraceLineSettings.CreateDefault();
        }

        private UserIdleFingerSettings GetFingerSettings()
        {
            return _userIdleFingerSettings != null ? _userIdleFingerSettings : UserIdleFingerSettings.CreateDefault();
        }
    }
}
