using Keiki.Data.Configs.UI.Style.Interfaces;

namespace Keiki.Data.Configs.UI.Style
{
    public class RegularMenuLevelsStyleResolver : IMenuLevelsStyleResolver
    {
        private const string ButtonPrefabAddress = "menu_level_button_regular";
        private const string CategoryContainerPrefabAddress = "menu_level_category_container_regular";
        
        
        public string ResolveButtonPrefabAddress() => ButtonPrefabAddress;

        public string ResolveCategoryContainerPrefabAddress() => CategoryContainerPrefabAddress;
    }
}