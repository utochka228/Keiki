using UnityEngine;

namespace Keiki.Core.Bootstrap
{
    public static class AppSettingsInitializer
    {
        public static void Initialize()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
    }
}