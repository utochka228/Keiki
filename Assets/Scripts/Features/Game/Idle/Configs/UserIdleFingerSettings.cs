using UnityEngine;

namespace Keiki.Features.Game.Idle.Configs
{
    [CreateAssetMenu(fileName = "UserIdleFingerSettings", menuName = "Keiki/Game/User Idle Finger Settings")]
    public class UserIdleFingerSettings : ScriptableObject
    {
        [SerializeField] private string atlasAddress = "Atlas_Gameplay";
        [SerializeField] private string spriteName = "Finger_0";
        [SerializeField] private float alpha = 0.95f;
        [SerializeField] private float scale = 0.75f;
        [SerializeField] private float moveSpeed = 2.4f;
        [SerializeField] private float startDelay = 0.15f;
        [SerializeField] private float fadeDuration = 0.2f;
        [SerializeField] private float singlePointDelay = 0.8f;
        [SerializeField] private float loopDelay = 0.2f;
        [SerializeField] private float minSegmentDuration = 0.08f;
        [SerializeField] private int sortingOrder = 11;
        [SerializeField] private string objectName = "IdleTipFinger";

        public string AtlasAddress => atlasAddress;
        public string SpriteName => spriteName;
        public float Alpha => alpha;
        public float Scale => scale;
        public float MoveSpeed => moveSpeed;
        public float StartDelay => startDelay;
        public float FadeDuration => fadeDuration;
        public float SinglePointDelay => singlePointDelay;
        public float LoopDelay => loopDelay;
        public float MinSegmentDuration => minSegmentDuration;
        public int SortingOrder => sortingOrder;
        public string ObjectName => objectName;

        public static UserIdleFingerSettings CreateDefault() => CreateInstance<UserIdleFingerSettings>();
    }
}
