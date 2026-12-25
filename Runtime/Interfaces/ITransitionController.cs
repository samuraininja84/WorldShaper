using System.Threading;
using WorldShaper.Threading.Tasks;

namespace WorldShaper
{
    public interface ITransitionController
    {
        WorldShaperTask AnimateTransitionIn(bool realTime = false, CancellationToken token = default);

        WorldShaperTask AnimateTransitionOut(bool realTime = false, CancellationToken token = default);

        void SetInTransition(TransitionIdentifier transitionId);

        void SetOutTransition(TransitionIdentifier transitionId);
    }
}
