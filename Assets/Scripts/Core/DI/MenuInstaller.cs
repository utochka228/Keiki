using Keiki.Data.Configs.Level.Interfaces;
using Keiki.Data.Configs.UI.Style;
using Keiki.Data.Configs.UI.Style.Interfaces;
using Keiki.Features.Menu;
using Keiki.Features.Menu.Interfaces;
using UnityEngine;
using Zenject;

namespace Keiki.Core.DI
{
    public class MenuInstaller : MonoInstaller<MenuInstaller>
    {
        [SerializeField] private MonoBehaviour _menuView;
        
        public override void InstallBindings()
        {
            BindStyle();
            BindMVVM();
        }

        private void BindStyle()
        {
            Container.Bind<IMenuLevelsStyleResolver>().To<RegularMenuLevelsStyleResolver>().AsSingle();
        }

        private void BindMVVM()
        {
            Container.BindInterfacesTo<MenuModel>().AsSingle();
            Container.BindInterfacesTo<MenuViewModel>().AsSingle();
            Container.BindInterfacesTo<MenuView>().FromInstance(_menuView).AsSingle();

            Container.BindFactory<ILevelConfig, ILevelItemViewModel, ILevelItemViewModel.Factory>().To<LevelItemViewModel>();
        }
    }
}