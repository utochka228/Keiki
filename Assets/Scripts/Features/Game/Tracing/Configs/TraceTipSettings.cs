using UnityEngine;

namespace Keiki.Features.Game.Tracing.Configs
{
    [CreateAssetMenu(fileName = "TraceTipSettings", menuName = "Keiki/Game/Trace Tip Settings")]
    public class TraceTipSettings : ScriptableObject
    {
        [SerializeField] private string atlasAddress = "Atlas_Gameplay";
        [SerializeField] private string spriteName = "Icon_Didi_Space_Ship";
        [SerializeField] private string objectName = "TraceTipShip";
        [SerializeField] private float scale = 0.35f;
        [SerializeField] private int sortingOrder = 20;

        public string AtlasAddress => atlasAddress;
        public string SpriteName => spriteName;
        public string ObjectName => objectName;
        public float Scale => scale;
        public int SortingOrder => sortingOrder;

        public static TraceTipSettings CreateDefault() => CreateInstance<TraceTipSettings>();
    }
}
