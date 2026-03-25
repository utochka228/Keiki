using Cysharp.Threading.Tasks;

namespace Keiki.Features.Menu.Interfaces
{
    /// <summary>
    /// Contains the data and business logic.
    /// </summary>
    public interface IMenuModel
    {
        UniTask LoadAsync();
    }
}