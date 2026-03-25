using Cysharp.Threading.Tasks;
using Keiki.Data.Configs.Level;

namespace Keiki.Core.Infrastructure.Audio.Interfaces
{
    public interface IAudioService
    {
        UniTask PlayWelcomeSound(LevelCategory category);
        UniTask PlaySound(string soundName);
        UniTask PlayRandomSound(string label);
    }
}
