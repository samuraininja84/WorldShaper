using System.Threading;
using DG.Tweening;
using WorldShaper.Threading.Tasks;

namespace WorldShaper.Samples.Transitions
{
    public static class DOTweenExtensions
    {
        public static async WorldShaperTask AsyncWaitForCompletionWithCancellation(this Tween tween, CancellationToken token)
        {
            // Check if the cancellation token has already been triggered
            if (token.IsCancellationRequested)
            {
                // Kill the tween to stop the animation
                tween.Kill();

                // Throw a TaskCanceledException to indicate that the operation was canceled
                throw new System.Threading.Tasks.TaskCanceledException();
            }

            // Await the completion of the tween with cancellation support
            using (token.Register(() => tween.Kill())) await tween.AsyncWaitForCompletion();

            // Check if the cancellation token was triggered during the tween
            token.ThrowIfCancellationRequested();
        }
    }
}