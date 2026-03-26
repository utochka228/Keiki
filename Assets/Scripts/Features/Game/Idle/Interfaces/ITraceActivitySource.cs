using System;
using System.Collections.Generic;
using UnityEngine;

namespace Keiki.Features.Game.Idle.Interfaces
{
    public interface ITraceActivitySource
    {
        event Action OnTraceActivity;
        IReadOnlyList<Vector2> CurrentPathPoints { get; }
    }
}
