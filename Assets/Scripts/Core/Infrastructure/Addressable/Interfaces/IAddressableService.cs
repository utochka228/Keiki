using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Keiki.Core.Infrastructure.Addressable.Interfaces
{
    public interface IAddressableService
    {
        UniTask<T> Load<T>(string key);
        UniTask<IList<T>> LoadAll<T>(string label);
        
        UniTask<GameObject> Instantiate(string key, Transform parent = null);
        void ReleaseInstance(GameObject instance);

        void Release(string key);
        void Release<T>(T asset);
    }
}