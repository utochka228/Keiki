using UnityEngine;

namespace Keiki.Features.Game.Idle.Configs
{
    [CreateAssetMenu(fileName = "UserIdleTraceLineSettings", menuName = "Keiki/Game/User Idle Trace Line Settings")]
    public class UserIdleTraceLineSettings : ScriptableObject
    {
        [SerializeField] private string traceLineAddress = "TipTraceLine";
        [SerializeField] private float startEntryAlpha = 0f;
        [SerializeField] private float startEntryDuration = 1f;
        [SerializeField] private float targetAlpha = 0.9f;
        [SerializeField] private int sortingOrder = 10;

        public string TraceLineAddress => traceLineAddress;
        public float StartEntryAlpha => startEntryAlpha;
        public float StartEntryDuration => startEntryDuration;
        public float TargetAlpha => targetAlpha;
        public int SortingOrder => sortingOrder;

        public static UserIdleTraceLineSettings CreateDefault() => CreateInstance<UserIdleTraceLineSettings>();
    }
}
