using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace Keiki.Core.Infrastructure.Addressable.Interfaces
{
    public interface IAddressableService
    {
        UniTask<T> Load<T>(string key);
        UniTask<IList<T>> LoadAll<T>(string label);

        void Release(string key);
        void Release<T>(T asset);
    }
}