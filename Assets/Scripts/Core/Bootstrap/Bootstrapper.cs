using Zenject;

namespace Keiki.Core.Bootstrap
{
    public class Bootstrapper : IInitializable
    {
        public void Initialize()
        {
            AppSettingsInitializer.Initialize();
        }
    }
}