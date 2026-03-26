using System.Collections.Generic;
using Keiki.Data.Path.Interfaces;
using UnityEngine;

namespace Keiki.Data.Configs.Level.Interfaces
{
    public interface ILevelConfig
    {
        string ID { get; }
        int LevelIndex { get; }
        LevelCategory Category { get; }
        Color32 Color { get; }
        string IconAddress { get; }
        IEnumerable<IPathData> Paths { get; } 
    }
}