#if WORLDSHAPER_HAS_UNITASK
using TaskType = Cysharp.Threading.Tasks.UniTask;
#else
using TaskType = System.Threading.Tasks.Task;
#endif

namespace WorldShaper
{
    public interface ITransitionController
    {
        TaskType AnimateTransitionIn(bool realTime = false);

        TaskType AnimateTransitionOut(bool realTime = false);

        void SetInTransition(TransitionIdentifier transitionId);

        void SetOutTransition(TransitionIdentifier transitionId);
    }
}
