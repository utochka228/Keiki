using Cysharp.Threading.Tasks;
using Keiki.Core.Infrastructure.Addressable;
using Keiki.Core.Infrastructure.Addressable.Interfaces;
using Keiki.Data.Configs.Level.Interfaces;
using UnityEngine;
using UnityEngine.U2D;
using Zenject;

namespace Keiki.Features.Game
{
    public class LevelShapeView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _icon;
        [SerializeField] private CameraFitter _cameraFitter;
        
        private ILevelConfig _levelConfig;
        private IAddressableService _addressableService;


        [Inject]
        private void Construct(ILevelConfig levelConfig, IAddressableService addressableService)
        {
            _levelConfig = levelConfig;
            _addressableService = addressableService;
        }

        private void Start()
        {
            Render().Forget();
        }

        private async UniTask Render()
        {
            if (_icon != null)
            {
                var spriteAtlas = await _addressableService.Load<SpriteAtlas>(AddressableConstants.AtlasShapes);
                _icon.sprite = spriteAtlas.GetSprite(_levelConfig.IconAddress);

                if (_cameraFitter != null)
                    _cameraFitter.Fit();
            }
        }
    }
}