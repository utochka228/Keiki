using Cysharp.Threading.Tasks;

namespace Keiki.Core.Bootstrap.Interfaces
{
    public interface IAppStartupEntryPoint
    {
        UniTask StartAsync();
    }
}