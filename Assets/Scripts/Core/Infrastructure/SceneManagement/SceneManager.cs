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
            if (IsLoading) return;

            IsLoading = true;

            try
            {
                await _zenjectSceneLoader.LoadSceneAsync(sceneName, loadSceneMode).ToUniTask();

                if (loadSceneMode == LoadSceneMode.Single)
                {
                    CurrentSceneName = sceneName;
                }

                OnSceneLoaded?.Invoke(sceneName);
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