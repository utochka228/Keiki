using Cysharp.Threading.Tasks;
using Keiki.Features.Menu.Interfaces;
using UnityEngine;
using UnityEngine.UI;

namespace Keiki.Features.Menu
{
    public class MenuLevelItemButton : MonoBehaviour
    {
        [SerializeField] private Image _icon;

        public async UniTask Render(ILevelItemViewModel levelItemViewModel)
        {
            if (_icon != null)
            {
                _icon.sprite = await levelItemViewModel.LoadIcon();
                _icon.color = levelItemViewModel.Color;
            }
        }
    }
}