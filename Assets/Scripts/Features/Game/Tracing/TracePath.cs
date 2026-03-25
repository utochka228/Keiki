using System.Collections.Generic;
using UnityEngine;

namespace Keiki.Features.Game.Tracing
{
    public class TracePath
    {
        public List<Vector2> Points;
        public int CurrentIndex;
        public bool IsCompleted => CurrentIndex >= Points.Count - 1;

        public TracePath(List<Vector2> points)
        {
            Points = points;
            CurrentIndex = 0;
        }
        
        public void Reset()
        {
            CurrentIndex = 0;
        }
    }
}
