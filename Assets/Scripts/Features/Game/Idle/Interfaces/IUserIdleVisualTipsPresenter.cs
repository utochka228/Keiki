using System;
using System.Collections.Generic;
using UnityEngine;

namespace Keiki.Features.Game.Idle.Interfaces
{
    public interface IUserIdleVisualTipsPresenter : IDisposable
    {
        void ShowPathPreview(IReadOnlyList<Vector2> pathPoints);
        void ShowFingerTip(IReadOnlyList<Vector2> pathPoints);
        void HideFingerTip();
        void HideAll();
    }
}
