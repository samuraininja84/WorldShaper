using System.Threading;
using UnityEngine;
using DG.Tweening;
using WorldShaper.Threading.Tasks;

namespace WorldShaper.Samples.Transitions
{
    [AddComponentMenu("World Shaper/Transitions/Cross Fade")]
    public class CrossFade : TransitionAnimation
    {
        [Header("UI Elements")]
        public CanvasGroup transitionCanvasGroup;
        public float duration = 1f;

        public override async WorldShaperTask AnimateTransitionIn(bool realTime = false, CancellationToken token = default)
        {
            // If the animation is already running, exit early
            if (animatingIn) return;

            // Set the animating in flag to true
            animatingIn = true;

            // Set the alpha to 0
            transitionCanvasGroup.alpha = 0f;

            // Fade the image towards 1
            if (realTime)
            {
                // Update the alpha in real time, regardless of the time scale
                var tweener = transitionCanvasGroup.DOFade(1f, duration).SetUpdate(true);

                // Wait for the animation to complete with cancellation support
                await tweener.AsyncWaitForCompletionWithCancellation(token);
            }
            else
            {
                // Update the alpha in game time, respecting the time scale
                var tweener = transitionCanvasGroup.DOFade(1f, duration);

                // Wait for the animation to complete with cancellation support
                await tweener.AsyncWaitForCompletionWithCancellation(token);
            }

            // Set the animating in flag to false
            animatingIn = false;

            // Invoke the transition in event
            OnTransitionIn?.Invoke();

            // Return a completed task
            await WorldShaperTask.CompletedTask;
        }

        public override async WorldShaperTask AnimateTransitionOut(bool realTime = false, CancellationToken token = default)
        {
            // If the animation is already running, exit early
            if (animatingOut) return;

            // Set the animating out flag to true
            animatingOut = true;

            // Set the alpha to 1
            transitionCanvasGroup.alpha = 1f;

            // Fade the image towards 0
            if (realTime)
            {
                // Update the alpha in real time, regardless of the time scale
                var tweener = transitionCanvasGroup.DOFade(0f, duration).SetUpdate(true);

                // Wait for the animation to complete with cancellation support
                await tweener.AsyncWaitForCompletionWithCancellation(token);
            }
            else
            {
                // Update the alpha in game time, respecting the time scale
                var tweener = transitionCanvasGroup.DOFade(0f, duration);

                // Wait for the animation to complete with cancellation support
                await tweener.AsyncWaitForCompletionWithCancellation(token);
            }

            // Set the animating out flag to false
            animatingOut = false;

            // Invoke the transition out event
            OnTransitionOut?.Invoke();
        }

        public override void SetTransitionState(bool status) => transitionCanvasGroup.alpha = status ? 1f : 0f;

        public override float GetDuration() => duration;
    }
}
