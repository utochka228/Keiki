using System.Linq;
using Cysharp.Threading.Tasks;
using Keiki.Core.Infrastructure.Addressable.Interfaces;
using Keiki.Data.Configs.Level;
using Keiki.Data.Configs.UI.Style.Interfaces;
using Keiki.Features.Menu.Interfaces;
using UnityEngine;
using Zenject;

namespace Keiki.Features.Menu
{
    public class MenuRenderer : MonoBehaviour, IMenuRenderer
    {
        [SerializeField] private RectTransform _container;
        
        private IMenuViewModel _viewModel;
        private IMenuLevelsStyleResolver _menuLevelsStyleResolver;
        private IAddressableService _addressableService;


        [Inject]
        private void Construct(IMenuViewModel viewModel, IMenuLevelsStyleResolver menuLevelsStyleResolver, 
            IAddressableService addressableService)
        {
            _viewModel = viewModel;
            _menuLevelsStyleResolver = menuLevelsStyleResolver;
            _addressableService = addressableService;
        }
        
        public async UniTask RenderLevels()
        {
            var levelButtonPrefabAddress = _menuLevelsStyleResolver.ResolveButtonPrefabAddress();
            var levelCategoryContainerPrefabAddress = _menuLevelsStyleResolver.ResolveCategoryContainerPrefabAddress();

            var levelsByCategory = _viewModel.Levels.GroupBy(l => l.Category);

            foreach (var level in levelsByCategory)
                await RenderLevelCategory(level, levelCategoryContainerPrefabAddress, levelButtonPrefabAddress);
        }

        private async UniTask RenderLevelCategory(IGrouping<LevelCategory, ILevelItemViewModel> level, string levelCategoryContainerPrefabAddress,
            string levelButtonPrefabAddress)
        {
            LevelCategory levelCategory = level.Key;
            string categoryName = $"Trace {levelCategory}";
                
            var categoryContainer = await _addressableService.Instantiate(levelCategoryContainerPrefabAddress, _container);
            var menuLevelsContainer = categoryContainer.GetComponent<MenuLevelsContainer>();
            menuLevelsContainer.CategoryNameTmp.text = categoryName;
                
            foreach (var levelItemViewModel in level)
            {
                var spawnedLevelButton = await _addressableService.Instantiate(levelButtonPrefabAddress, menuLevelsContainer.LevelsContainer);
                var levelButton = spawnedLevelButton.GetComponent<MenuLevelItemButton>();
                await levelButton.Render(levelItemViewModel);
            }
        }
    }
}