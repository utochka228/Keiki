using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Keiki.Core.Infrastructure.Addressable.Interfaces;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Keiki.Core.Infrastructure.Addressable
{
    public class AddressableService : IAddressableService
    {
        private readonly Dictionary<string, AsyncOperationHandle> _handles = new();
        
        public async UniTask<T> Load<T>(string key)
        {
            if (_handles.TryGetValue(key, out var cachedHandle))
                return (T)cachedHandle.Result;

            var handle = Addressables.LoadAssetAsync<T>(key);
            var result = await handle.ToUniTask();

            _handles[key] = handle;
            return result;
        }

        public async UniTask<IList<T>> LoadAll<T>(string label)
        {
            var handle = Addressables.LoadAssetsAsync<T>(label, null);
            return await handle.ToUniTask();
        }

        public void Release(string key)
        {
            if (_handles.TryGetValue(key, out var handle))
            {
                Addressables.Release(handle);
                _handles.Remove(key);
            }
        }

        public void Release<T>(T asset)
        {
            Addressables.Release(asset);
        }
    }
}