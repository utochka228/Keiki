using Keiki.Features.Menu;
using UnityEngine;
using Zenject;

namespace Keiki.Core.DI
{
    public class MenuInstaller : MonoInstaller<MenuInstaller>
    {
        [SerializeField] private MonoBehaviour _menuView;
        
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<MenuModel>().AsSingle();
            Container.BindInterfacesTo<MenuViewModel>().AsSingle();
            Container.BindInterfacesTo<MenuView>().FromInstance(_menuView).AsSingle();
        }
    }
}