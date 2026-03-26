using System;

namespace Keiki.Features.Game.Interfaces
{
    public interface ILevelCompletionTrigger
    {
        event Action OnLevelCompleted;
    }
}