using Keiki.Core.Infrastructure.Addressable.Interfaces;
using Keiki.Data.Configs.UI.Style.Interfaces;
using Keiki.Features.Menu.Interfaces;
using UnityEngine;
using Zenject;
using ILogger = Keiki.Core.Logger.Interfaces.ILogger;

namespace Keiki.Features.Menu
{
    public class MenuView : MonoBehaviour, IMenuView
    {
        [SerializeField] private MonoBehaviour _menuRendererMono;
        
        private IMenuViewModel _viewModel;
        private ILogger _logger;
        private IMenuRenderer _menuRenderer;

        [Inject]
        private void Construct(IMenuViewModel viewModel, IMenuLevelsStyleResolver menuLevelsStyleResolver, 
            IAddressableService addressableService, ILogger logger)
        {
            _viewModel = viewModel;
            _logger = logger;
            _menuRenderer = _menuRendererMono.GetComponent<IMenuRenderer>();
        }

        public void Render()
        {
            _logger.Log("Rendering menu view");
            
            _menuRenderer.RenderLevels();
            
            _logger.Log("Menu view render finished");
        }
    }
}