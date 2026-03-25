using UnityEngine;
using ILogger = Keiki.Core.Logger.Interfaces.ILogger;

namespace Keiki.Core.Logger
{
    public class UnityLogger : ILogger
    {
        private readonly bool _enableLogs;

        public UnityLogger(bool enableLogs = true)
        {
            _enableLogs = enableLogs;
        }

        public void Log(string message)
        {
            if (!_enableLogs) return;
            Debug.Log($"[LOG] {message}");
        }

        public void LogWarning(string message)
        {
            if (!_enableLogs) return;
            Debug.LogWarning($"[WARN] {message}");
        }

        public void LogError(string message)
        {
            if (!_enableLogs) return;
            Debug.LogError($"[ERROR] {message}");
        }
    }
}