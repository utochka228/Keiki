using System;
using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;

namespace Keiki.Core.Infrastructure.SceneManagement.Interfaces
{
    public interface ISceneManager
    {
        event Action<string> OnSceneLoaded;
        event Action<string> OnSceneUnloaded;
        string CurrentSceneName { get; }
        bool IsLoading { get; }
        UniTask LoadSceneAsync(string sceneName, LoadSceneMode loadSceneMode = LoadSceneMode.Single, bool showTransition = true);
        UniTask LoadSceneWithDataAsync<T>(string sceneName, T data, LoadSceneMode loadSceneMode = LoadSceneMode.Single,
            bool showTransition = true);
        UniTask UnloadSceneAsync(string sceneName);
    }
}