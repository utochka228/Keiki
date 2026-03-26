using System.Collections.Generic;
using Keiki.Data.Configs.Level;
using Keiki.Data.Configs.Level.Interfaces;
using Keiki.Data.Path;
using Keiki.Data.Path.Interfaces;
using UnityEngine;

namespace Keiki.Data.Configs
{
    [System.Serializable]
    public class LevelConfig : ILevelConfig
    {
        [SerializeField] private string id;
        [SerializeField] private int levelIndex;
        [SerializeField] private LevelCategory category;
        [SerializeField] private Color32 color;
        [SerializeField] private string iconAddress;
        [SerializeField] private List<PathData> paths;
        
        public string ID => id;
        public int LevelIndex => levelIndex;
        public LevelCategory Category => category;
        public Color32 Color => color;
        public string IconAddress => iconAddress;
        public IEnumerable<IPathData> Paths => paths;
    }
}