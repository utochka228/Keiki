using Cysharp.Threading.Tasks;

namespace Keiki.Features.Menu.Interfaces
{
    public interface IMenuRenderer
    {
        UniTask RenderLevels();
    }
}