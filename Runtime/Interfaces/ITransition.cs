#if WORLDSHAPER_HAS_UNITASK
using TaskType = Cysharp.Threading.Tasks.UniTask;
#else
using TaskType = System.Threading.Tasks.Task;
#endif

namespace WorldShaper
{
    public interface ITransition 
    {
        TaskType AnimateTransitionIn(bool realTime = false);

        TaskType AnimateTransitionOut(bool realTime = false);

        void SetTransitionState(bool status);

        float GetDuration();

        TransitionIdentifier GetIdentifier();
    }
}
