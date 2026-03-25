using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Keiki.Data.Configs.Level.Interfaces;

namespace Keiki.Features.Menu.Interfaces
{
    /// <summary>
    /// Contains the data and business logic.
    /// </summary>
    public interface IMenuModel
    {
        IEnumerable<ILevelConfig> Levels { get; }
        
        UniTask LoadAsync();
    }
}