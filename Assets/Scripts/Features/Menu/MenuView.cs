using Keiki.Features.Menu.Interfaces;
using UnityEngine;
using Zenject;

namespace Keiki.Features.Menu
{
    public class MenuView : MonoBehaviour, IMenuView
    {
        private IMenuViewModel _viewModel;
        
        
        [Inject]
        private void Construct(IMenuViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public void Render()
        {
            // get data from viewModel
            // load view from addressables
        }
    }
}