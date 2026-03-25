using System;
using Cysharp.Threading.Tasks;
using Keiki.Core.Infrastructure.Addressable;
using Keiki.Core.Infrastructure.Addressable.Interfaces;
using Keiki.Data.Configs.Level;
using Keiki.Data.Configs.Level.Interfaces;
using Keiki.Features.Menu.Interfaces;
using UnityEngine;
using UnityEngine.U2D;

namespace Keiki.Features.Menu
{
    public class LevelItemViewModel : ILevelItemViewModel
    {
        private readonly ILevelConfig _levelConfig;
        private readonly IAddressableService _addressableService;
        
        public event Action<ILevelItemViewModel> OnSelected;

        public Color Color => _levelConfig.Color;
        public LevelCategory Category => _levelConfig.Category;
        public string ID => _levelConfig.ID;
        public string IconAddress => _levelConfig.IconAddress;
        public ILevelConfig LevelConfig => _levelConfig;
        
        public LevelItemViewModel(ILevelConfig levelConfig, IAddressableService addressableService)
        {
            _levelConfig = levelConfig;
            _addressableService = addressableService;
        }

        public async UniTask<Sprite> LoadIcon()
        {
            var spriteAtlas = await _addressableService.Load<SpriteAtlas>(AddressableConstants.AtlasShapes);
            return spriteAtlas.GetSprite(IconAddress);
        }

        public void Select()
        {
            OnSelected?.Invoke(this);
        }
    }
}