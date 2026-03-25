using System.Collections.Generic;
using System.Linq;
using Keiki.Data.Path.Interfaces;
using UnityEngine;

namespace Keiki.Data.Path
{
    [System.Serializable]
    public record PathData : IPathData
    {
        [SerializeField] private List<Vector2> points;

        public PathData(IEnumerable<Vector2> points)
        {
            this.points = points?.ToList() ?? new List<Vector2>();
        }

        public IEnumerable<Vector2> Points => points;
    }
}
