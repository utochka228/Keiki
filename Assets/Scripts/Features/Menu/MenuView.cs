using Keiki.Features.Menu.Interfaces;
using UnityEngine;
using Zenject;
using ILogger = Keiki.Core.Logger.Interfaces.ILogger;

namespace Keiki.Features.Menu
{
    public class MenuView : MonoBehaviour, IMenuView
    {
        private IMenuViewModel _viewModel;
        private ILogger _logger;


        [Inject]
        private void Construct(IMenuViewModel viewModel, ILogger logger)
        {
            _viewModel = viewModel;
            _logger = logger;
        }

        public void Render()
        {
            _logger.Log("Rendering menu view");
            // get data from viewModel
            // load view from addressables
        }
    }
}