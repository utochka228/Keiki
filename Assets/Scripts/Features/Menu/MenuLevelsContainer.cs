using TMPro;
using UnityEngine;

namespace Keiki.Features.Menu
{
    public class MenuLevelsContainer : MonoBehaviour
    {
        [field: SerializeField] public TMP_Text CategoryNameTmp { get; private set; }
        [field: SerializeField] public RectTransform LevelsContainer { get; private set; }
    }
}