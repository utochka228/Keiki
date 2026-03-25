using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Keiki.Core.Logger.Interfaces;
using Keiki.Core.Infrastructure.SceneManagement.Interfaces;
using Keiki.Features.Menu.Interfaces;

namespace Keiki.Features.Menu
{
    public class MenuViewModel : IMenuViewModel
    {
        private readonly IMenuModel _model;
        private readonly ILogger _logger;
        private readonly ILevelItemViewModel.Factory _levelItemViewModelFactory;
        private readonly ISceneManager _sceneManager;

        public event Action<ILevelItemViewModel> OnLevelSelected;
        public ILevelItemViewModel[] Levels { get; private set; }


        public MenuViewModel(IMenuModel model, ILogger logger, ILevelItemViewModel.Factory levelItemViewModelFactory, 
            ISceneManager sceneManager)
        {
            _model = model;
            _logger = logger;
            _levelItemViewModelFactory = levelItemViewModelFactory;
            _sceneManager = sceneManager;
        }

        public async UniTask LoadAsync()
        {
            _logger.Log("Loading menu view model");

            await _model.LoadAsync();
            Levels = _model.Levels.Select(level =>
            {
                var levelItemViewModel = _levelItemViewModelFactory.Create(level);
                levelItemViewModel.OnSelected += HandleLevelSelected;
                return levelItemViewModel;
            }).ToArray();

            _logger.Log("Menu view model loaded");
        }

        private void HandleLevelSelected(ILevelItemViewModel levelItemViewModel)
        {
            OnLevelSelected?.Invoke(levelItemViewModel);
            _sceneManager.LoadSceneWithDataAsync("Level", levelItemViewModel.LevelConfig).Forget();
        }
    }
}