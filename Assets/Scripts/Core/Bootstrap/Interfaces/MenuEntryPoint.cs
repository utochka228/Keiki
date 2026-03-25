using Cysharp.Threading.Tasks;
using Keiki.Features.Menu.Interfaces;

namespace Keiki.Core.Bootstrap.Interfaces
{
    public class MenuEntryPoint : IAppStartupEntryPoint
    {
        private readonly IMenuViewModel _viewModel;
        private readonly IMenuView _view;

        public MenuEntryPoint(IMenuViewModel viewModel, IMenuView view)
        {
            _viewModel = viewModel;
            _view = view;
        }
        
        public async UniTask StartAsync()
        {
            await _viewModel.LoadAsync();
            _view.Render();
        }
    }
}