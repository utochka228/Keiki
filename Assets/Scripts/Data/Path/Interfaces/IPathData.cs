using System.Collections.Generic;
using UnityEngine;

namespace Keiki.Data.Path.Interfaces
{
    public interface IPathData
    {
        IEnumerable<Vector2> Points { get; }
    }
}