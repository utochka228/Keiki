using UnityEngine;

namespace Keiki.Features.Game.Idle.Configs
{
    [CreateAssetMenu(fileName = "UserIdleTraceLineSettings", menuName = "Keiki/Game/User Idle Trace Line Settings")]
    public class UserIdleTraceLineSettings : ScriptableObject
    {
        [SerializeField] private string traceLineAddress = "TipTraceLine";
        [SerializeField] private float alpha = 0.35f;
        [SerializeField] private int sortingOrder = 10;

        public string TraceLineAddress => traceLineAddress;
        public float Alpha => alpha;
        public int SortingOrder => sortingOrder;

        public static UserIdleTraceLineSettings CreateDefault() => CreateInstance<UserIdleTraceLineSettings>();
    }
}
