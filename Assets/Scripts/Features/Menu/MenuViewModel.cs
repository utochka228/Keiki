using Cysharp.Threading.Tasks;
using Keiki.Core.Logger.Interfaces;
using Keiki.Features.Menu.Interfaces;

namespace Keiki.Features.Menu
{
    public class MenuViewModel : IMenuViewModel
    {
        private IMenuModel _model;
        private readonly ILogger _logger;

        public MenuViewModel(IMenuModel model, ILogger logger)
        {
            _model = model;
            _logger = logger;
        }
        
        public async UniTask LoadAsync()
        {
            _logger.Log("Loading menu view model");
            await _model.LoadAsync();
            _logger.Log("Menu view model loaded");
        }
    }
}