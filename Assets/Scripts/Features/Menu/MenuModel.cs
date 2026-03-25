using Cysharp.Threading.Tasks;
using Keiki.Features.Menu.Interfaces;

namespace Keiki.Features.Menu
{
    public class MenuModel : IMenuModel
    {
        public async UniTask LoadAsync()
        {
            // Load data
            
            await UniTask.CompletedTask;
        }
    }
}