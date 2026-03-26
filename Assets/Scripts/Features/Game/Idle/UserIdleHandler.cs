using System;
using Keiki.Features.Game.Idle.Interfaces;
using Keiki.Features.Game.Interfaces;
using Zenject;

namespace Keiki.Features.Game.Idle
{
    public class UserIdleHandler : IInitializable, ITickable, IDisposable
    {
        private const float ShortIdleTime = 7f;
        private const float LongIdleTime = 14f;

        private readonly ITraceActivitySource _traceActivitySource;
        private readonly ILevelCompletionTrigger _levelCompletionTrigger;
        private readonly IUserIdleSoundPlayer _idleSoundPlayer;
        private readonly IUserIdleVisualTipsPresenter _visualTipsPresenter;

        private float _idleTime;
        private float _nextShortIdleThreshold = ShortIdleTime;
        private bool _isDisposed;
        private bool _isLevelCompleted;

        public UserIdleHandler(ITraceActivitySource traceActivitySource, ILevelCompletionTrigger levelCompletionTrigger, IUserIdleSoundPlayer idleSoundPlayer,
            IUserIdleVisualTipsPresenter visualTipsPresenter)
        {
            _traceActivitySource = traceActivitySource;
            _levelCompletionTrigger = levelCompletionTrigger;
            _idleSoundPlayer = idleSoundPlayer;
            _visualTipsPresenter = visualTipsPresenter;
        }

        public void Initialize()
        {
            _traceActivitySource.OnTraceActivity += HandleTraceActivity;
            _levelCompletionTrigger.OnLevelCompleted += HandleLevelCompleted;
        }

        public void Tick()
        {
            if (_isDisposed || _isLevelCompleted)
            {
                return;
            }

            _visualTipsPresenter.ShowPathPreview(_traceActivitySource.CurrentPathPoints);
            _idleTime += UnityEngine.Time.unscaledDeltaTime;

            while (_idleTime >= _nextShortIdleThreshold)
            {
                _idleSoundPlayer.Play();
                _nextShortIdleThreshold += ShortIdleTime;
            }

            if (_idleTime >= LongIdleTime)
            {
                _visualTipsPresenter.ShowFingerTip(_traceActivitySource.CurrentPathPoints);
            }
            else
            {
                _visualTipsPresenter.HideFingerTip();
            }
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            _traceActivitySource.OnTraceActivity -= HandleTraceActivity;
            _levelCompletionTrigger.OnLevelCompleted -= HandleLevelCompleted;
            _visualTipsPresenter.Dispose();
        }

        private void HandleTraceActivity()
        {
            _idleTime = 0f;
            _nextShortIdleThreshold = ShortIdleTime;
            _visualTipsPresenter.HideFingerTip();
        }

        private void HandleLevelCompleted()
        {
            _isLevelCompleted = true;
            _visualTipsPresenter.HideAll();
        }
    }
}
