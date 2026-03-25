using Cysharp.Threading.Tasks;
using Keiki.Core.Logger.Interfaces;
using Keiki.Features.Menu.Interfaces;

namespace Keiki.Features.Menu
{
    public class MenuModel : IMenuModel
    {
        private readonly ILogger _logger;

        public MenuModel(ILogger logger)
        {
            _logger = logger;
        }
        
        public async UniTask LoadAsync()
        {
            // Load data
            _logger.Log("Loading menu model");
            await UniTask.CompletedTask;
            _logger.Log("Menu model loaded");
        }
    }
}