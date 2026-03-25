using Cysharp.Threading.Tasks;
using Keiki.Core.Infrastructure.SceneManagement.Interfaces;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Keiki.Features.Game
{
    public class HomeButton : MonoBehaviour
    {
        [SerializeField] private Button _button;
        
        private ISceneManager _sceneManager;


        [Inject]
        private void Construct(ISceneManager sceneManager)
        {
            _sceneManager = sceneManager;
        }
        
        private void Start()
        {
            _button.onClick.AddListener(GoMenu);
        }

        private void GoMenu()
        {
            _button.onClick.RemoveListener(GoMenu);
            _sceneManager.LoadSceneAsync("Menu").Forget();
        }
    }
}