using System.Collections.Generic;
using Keiki.Features.Game.Idle.Interfaces;
using UnityEngine;

namespace Keiki.Features.Game.Idle
{
    public class UserIdleVisualTipsPresenter : IUserIdleVisualTipsPresenter
    {
        private readonly UserIdleTraceLinePresenter _traceLinePresenter;
        private readonly UserIdleFingerPresenter _fingerPresenter;

        public UserIdleVisualTipsPresenter(UserIdleTraceLinePresenter traceLinePresenter, UserIdleFingerPresenter fingerPresenter)
        {
            _traceLinePresenter = traceLinePresenter;
            _fingerPresenter = fingerPresenter;
        }

        public void ShowPathPreview(IReadOnlyList<Vector2> pathPoints)
        {
            _traceLinePresenter.Show(pathPoints);
        }

        public void ShowFingerTip(IReadOnlyList<Vector2> pathPoints)
        {
            _fingerPresenter.Show(pathPoints);
        }

        public void HideFingerTip()
        {
            _fingerPresenter.Hide();
        }

        public void HideAll()
        {
            _traceLinePresenter.Hide();
            _fingerPresenter.Hide();
        }

        public void Dispose()
        {
            _traceLinePresenter.Dispose();
            _fingerPresenter.Dispose();
        }
    }
}
