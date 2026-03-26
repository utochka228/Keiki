using UnityEngine;

namespace Keiki.Features.Game.Idle.Configs
{
    [CreateAssetMenu(fileName = "UserIdleTraceLineSettings", menuName = "Keiki/Game/User Idle Trace Line Settings")]
    public class UserIdleTraceLineSettings : ScriptableObject
    {
        [SerializeField] private string starAtlasAddress = "Atlas_VFX";
        [SerializeField] private string starSpriteName = "VFX_Star";
        [SerializeField] private string dotAtlasAddress = "Atlas_VFX";
        [SerializeField] private string dotSpriteName = "VFX_Dot";
        [SerializeField] private float starScale = 0.2f;
        [SerializeField] private float dotScale = 0.08f;
        [SerializeField] private float edgePadding = 0.35f;
        [SerializeField] private float dotSpacing = 0.35f;
        [SerializeField] private float startEntryAlpha = 0f;
        [SerializeField] private float startEntryDuration = 1f;
        [SerializeField] private float targetAlpha = 0.9f;
        [SerializeField] private int sortingOrder = 10;
        [SerializeField] private string objectName = "IdleTracePreview";

        public string StarAtlasAddress => starAtlasAddress;
        public string StarSpriteName => starSpriteName;
        public string DotAtlasAddress => dotAtlasAddress;
        public string DotSpriteName => dotSpriteName;
        public float StarScale => starScale;
        public float DotScale => dotScale;
        public float EdgePadding => edgePadding;
        public float DotSpacing => dotSpacing;
        public float StartEntryAlpha => startEntryAlpha;
        public float StartEntryDuration => startEntryDuration;
        public float TargetAlpha => targetAlpha;
        public int SortingOrder => sortingOrder;
        public string ObjectName => objectName;

        public static UserIdleTraceLineSettings CreateDefault() => CreateInstance<UserIdleTraceLineSettings>();
    }
}
