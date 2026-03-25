using UnityEngine;
using Zenject;

namespace Keiki.Core.Bootstrap
{
    public class AppSettingsInitializer : IInitializable
    {
        public void Initialize()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
    }
}