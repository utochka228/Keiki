using Cysharp.Threading.Tasks;
using Keiki.Features.Menu.Interfaces;

namespace Keiki.Features.Menu
{
    public class MenuViewModel : IMenuViewModel
    {
        private IMenuModel _model;
        
        public MenuViewModel(IMenuModel model)
        {
            _model = model;
        }
        
        public async UniTask LoadAsync()
        {
            await _model.LoadAsync();
        }
    }
}