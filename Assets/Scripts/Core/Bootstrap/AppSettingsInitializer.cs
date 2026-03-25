using UnityEngine;
using Zenject;
using ILogger = Keiki.Core.Logger.Interfaces.ILogger;

namespace Keiki.Core.Bootstrap
{
    public class AppSettingsInitializer : IInitializable
    {
        private readonly ILogger _logger;

        public AppSettingsInitializer(ILogger logger)
        {
            _logger = logger;
        }
        
        public void Initialize()
        {
            _logger.Log("Initializing app settings");
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
    }
}