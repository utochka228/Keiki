using System.Collections.Generic;
using Keiki.Data.Path.Interfaces;
using UnityEngine;

namespace Keiki.Data.Path
{
    [System.Serializable]
    public record PathData(IEnumerable<Vector2> Points) : IPathData
    {
        public IEnumerable<Vector2> Points { get; } = Points;
    }
}
