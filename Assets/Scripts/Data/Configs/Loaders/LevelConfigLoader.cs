using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Keiki.Core.Infrastructure.Addressable.Interfaces;
using Keiki.Data.Configs.Level.Interfaces;
using Keiki.Data.Configs.Loaders.Interfaces;
using UnityEngine;

namespace Keiki.Data.Configs.Loaders
{
    public class LevelConfigLoader : IConfigLoader<ILevelConfig>
    {
        private const string k_Levels_Label = "level_config";
        
        private readonly IAddressableService _addressableService;

        public IReadOnlyList<ILevelConfig> LoadedConfigs { get; private set; }
        
        
        public LevelConfigLoader(IAddressableService addressableService)
        {
            _addressableService = addressableService;
        }
        
        public async UniTask<IEnumerable<ILevelConfig>> LoadAllAsync()
        {
            var levelJsons = await _addressableService.LoadAll<TextAsset>(k_Levels_Label);

            LoadedConfigs = levelJsons.Select(l => JsonUtility.FromJson<LevelConfig>(l.text))
                .OrderBy(l => l.LevelIndex)
                .ToList();
            
            return LoadedConfigs;
        }
    }
}