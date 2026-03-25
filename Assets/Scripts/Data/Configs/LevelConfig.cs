using System.Collections.Generic;
using Keiki.Data.Configs.Level;
using Keiki.Data.Configs.Level.Interfaces;
using Keiki.Data.Path.Interfaces;
using UnityEngine;

namespace Keiki.Data.Configs
{
    [System.Serializable]
    public record LevelConfig(string ID, LevelCategory Category, Color32 Color, IEnumerable<IPathData> Paths) : ILevelConfig
    {
        public string ID { get; } = ID;
        public LevelCategory Category { get; } = Category;
        public Color32 Color { get; } = Color;
        public IEnumerable<IPathData> Paths { get; } = Paths;
    }
}