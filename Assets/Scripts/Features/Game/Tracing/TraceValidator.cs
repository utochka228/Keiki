using Keiki.Features.Game.Tracing.Interfaces;
using UnityEngine;

namespace Keiki.Features.Game.Tracing
{
    public class TraceValidator : ITraceValidator
    {
        private readonly float _pointThreshold = 0.3f;
        private readonly float _pathThreshold = 0.5f;

        private TracePath _path;
        
        public bool IsTracing { get; private set; }
        

        public void SetPath(TracePath path)
        {
            _path = path;
            IsTracing = false;
        }
        
        public bool TryStart(Vector2 fingerPos)
        {
            if (_path == null) return false;

            float dist = Vector2.Distance(fingerPos, _path.Points[0]);

            if (dist < _pointThreshold)
            {
                IsTracing = true;
                _path.CurrentIndex = 0;
                return true;
            }

            return false;
        }

        public bool UpdatePosition(Vector2 fingerPos)
        {
            if (!IsTracing || _path == null || _path.IsCompleted)
                return false;

            int nextIndex = _path.CurrentIndex + 1;

            if (nextIndex >= _path.Points.Count)
                return false;

            Vector2 current = _path.Points[_path.CurrentIndex];
            Vector2 next = _path.Points[nextIndex];

            float distToSegment = DistanceToSegment(fingerPos, current, next);

            if (distToSegment > _pathThreshold)
            {
                Reset();
                return false;
            }

            if (Vector2.Distance(fingerPos, next) < _pointThreshold)
            {
                _path.CurrentIndex++;
                return true;
            }

            return false;
        }

        public void Reset()
        {
            IsTracing = false;
            if (_path != null)
                _path.CurrentIndex = 0;
        }

        public Vector2 GetSnappedPosition(Vector2 p)
        {
            if (_path == null || _path.CurrentIndex >= _path.Points.Count - 1)
                return p;

            Vector2 a = _path.Points[_path.CurrentIndex];
            int nextIndex = _path.CurrentIndex + 1;
            Vector2 b = _path.Points[nextIndex];

            Vector2 ab = b - a;
            float t = Vector2.Dot(p - a, ab) / ab.sqrMagnitude;
            t = Mathf.Clamp01(t);
            return a + t * ab;
        }

        private float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 projection = GetProjection(p, a, b);
            return Vector2.Distance(p, projection);
        }

        private Vector2 GetProjection(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float t = Vector2.Dot(p - a, ab) / ab.sqrMagnitude;
            t = Mathf.Clamp01(t);
            return a + t * ab;
        }
    }
}
