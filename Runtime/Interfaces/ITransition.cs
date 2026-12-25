using System.Threading;
using WorldShaper.Threading.Tasks;

namespace WorldShaper
{
    public interface ITransition 
    {
        WorldShaperTask AnimateTransitionIn(bool realTime = false, CancellationToken token = default);

        WorldShaperTask AnimateTransitionOut(bool realTime = false, CancellationToken token = default);

        void SetTransitionState(bool status);

        float GetDuration();

        TransitionIdentifier GetIdentifier();
    }
}
