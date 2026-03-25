using Cysharp.Threading.Tasks;
using Keiki.Core.Bootstrap.Interfaces;
using Keiki.Core.Logger.Interfaces;
using Zenject;

namespace Keiki.Core.Bootstrap
{
    public class Bootstrapper : IInitializable
    {
        private readonly IAppStartupEntryPoint _entryPoint;
        private readonly ILogger _logger;

        public Bootstrapper(IAppStartupEntryPoint entryPoint, ILogger logger)
        {
            _entryPoint = entryPoint;
            _logger = logger;
        }
        
        public void Initialize()
        {
            _logger.Log("Initializing bootstrapper");
            _entryPoint.StartAsync().Forget();
        }
    }
}