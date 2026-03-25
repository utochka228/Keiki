using UnityEngine;

namespace Keiki.Features.Game.Tracing.Interfaces
{
    public interface ITraceValidator
    {
        bool IsTracing { get; }
        void SetPath(TracePath path);
        bool TryStart(Vector2 pos);
        bool UpdatePosition(Vector2 pos);
        Vector2 GetSnappedPosition(Vector2 pos);
        void Reset();
    }
}