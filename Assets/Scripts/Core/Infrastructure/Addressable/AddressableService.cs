using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Keiki.Core.Infrastructure.Addressable.Interfaces;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Keiki.Core.Infrastructure.Addressable
{
    public class AddressableService : IAddressableService
    {
        private readonly Dictionary<string, AsyncOperationHandle> _handles = new();
        private readonly Dictionary<GameObject, AsyncOperationHandle> _instanceHandles = new();
        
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
        
        public async UniTask<GameObject> Instantiate(string key, Transform parent = null)
        {
            var handle = Addressables.InstantiateAsync(key, parent);
            var instance = await handle.ToUniTask();

            _instanceHandles[instance] = handle;
            return instance;
        }
        
        public void ReleaseInstance(GameObject instance)
        {
            if (instance == null) return;

            if (_instanceHandles.TryGetValue(instance, out var handle))
            {
                Addressables.ReleaseInstance(handle);
                _instanceHandles.Remove(instance);
            }
            else
            {
                // fallback (if not tracked)
                Addressables.ReleaseInstance(instance);
            }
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