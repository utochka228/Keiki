using Cysharp.Threading.Tasks;
using Keiki.Core.Bootstrap.Interfaces;
using Zenject;

namespace Keiki.Core.Bootstrap
{
    public class Bootstrapper : IInitializable
    {
        private readonly IAppStartupEntryPoint _entryPoint;
        
        public Bootstrapper(IAppStartupEntryPoint entryPoint)
        {
            _entryPoint = entryPoint;
        }
        
        public void Initialize()
        {
            _entryPoint.StartAsync().Forget();
        }
    }
}