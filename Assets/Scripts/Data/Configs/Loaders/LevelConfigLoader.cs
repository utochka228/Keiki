using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Keiki.Core.Infrastructure.Addressable.Interfaces;
using Keiki.Data.Configs.Level.Interfaces;
using Keiki.Data.Configs.Loaders.Interfaces;
using System.Linq;
using UnityEngine;

namespace Keiki.Data.Configs.Loaders
{
    public class LevelConfigLoader : IConfigLoader<ILevelConfig>
    {
        private const string k_Levels_Label = "level_config";
        
        private readonly IAddressableService _addressableService;

        
        public LevelConfigLoader(IAddressableService addressableService)
        {
            _addressableService = addressableService;
        }
        
        public async UniTask<IEnumerable<ILevelConfig>> LoadAllAsync()
        {
            var levelJsons = await _addressableService.LoadAll<TextAsset>(k_Levels_Label);

            return levelJsons.Select(l => JsonUtility.FromJson<LevelConfig>(l.text));
        }
    }
}