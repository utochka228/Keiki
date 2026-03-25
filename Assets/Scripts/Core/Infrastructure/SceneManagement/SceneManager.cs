using System;
using Cysharp.Threading.Tasks;
using Keiki.Core.Infrastructure.SceneManagement.Interfaces;
using UnityEngine.SceneManagement;
using Zenject;

namespace Keiki.Core.Infrastructure.SceneManagement
{
    public class SceneManager : ISceneManager
    {
        private readonly ZenjectSceneLoader _zenjectSceneLoader;

        public event Action<string> OnSceneLoaded;
        public event Action<string> OnSceneUnloaded;

        public string CurrentSceneName { get; private set; }
        public bool IsLoading { get; private set; }

        public SceneManager(ZenjectSceneLoader zenjectSceneLoader)
        {
            _zenjectSceneLoader = zenjectSceneLoader;
            CurrentSceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        }

        public async UniTask LoadSceneAsync(string sceneName, LoadSceneMode loadSceneMode = LoadSceneMode.Single,
            bool showTransition = true)
        {
            await LoadSceneInternalAsync(sceneName, loadSceneMode, null);
        }

        public async UniTask LoadSceneWithDataAsync<T>(string sceneName, T data, LoadSceneMode loadSceneMode = LoadSceneMode.Single,
            bool showTransition = true)
        {
            await LoadSceneInternalAsync(sceneName, loadSceneMode, container =>
            {
                container.BindInstance(data).AsSingle();
            });
        }

        private async UniTask LoadSceneInternalAsync(string sceneName, LoadSceneMode loadSceneMode, Action<DiContainer> extraBindings)
        {
            if (IsLoading) return;

            IsLoading = true;

            try
            {
                await _zenjectSceneLoader.LoadSceneAsync(sceneName, loadSceneMode, extraBindings).ToUniTask();

                if (loadSceneMode == LoadSceneMode.Single)
                {
                    CurrentSceneName = sceneName;
                }

                OnSceneLoaded?.Invoke(sceneName);
            }
            catch (Exception)
            {
                // Ensure we don't get stuck in IsLoading true if scene load fails (e.g. scene doesn't exist)
                throw;
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async UniTask UnloadSceneAsync(string sceneName)
        {
            await UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(sceneName).ToUniTask();
            OnSceneUnloaded?.Invoke(sceneName);
        }
    }
}