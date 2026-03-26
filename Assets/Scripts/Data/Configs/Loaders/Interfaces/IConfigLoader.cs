using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace Keiki.Data.Configs.Loaders.Interfaces
{
    public interface IConfigLoader<T>
    {
        IReadOnlyList<T> LoadedConfigs { get; }
        UniTask<IEnumerable<T>> LoadAllAsync();
    }
}