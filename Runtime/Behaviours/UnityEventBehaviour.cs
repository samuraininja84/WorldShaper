using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using WorldShaper.Threading.Tasks;

namespace WorldShaper
{
    public sealed class UnityEventBehaviour : MonoBehaviour, IInitializeBehaviour, IActivateBehaviour, IEnterBehaviour, IExitBehaviour
    {
        public UnityEvent onInitialize;
        public UnityEvent onActivate;
        public UnityEvent onEnter;
        public UnityEvent onExit;

        public WorldShaperTask OnInitialize(CancellationToken token = default)
        {
            // Invoke the OnInitialize UnityEvent
            onInitialize?.Invoke();

            // Return a completed task
            return WorldShaperTask.CompletedTask;
        }

        public WorldShaperTask OnActivate(CancellationToken token = default)
        {
            // Invoke the OnActivate UnityEvent
            onActivate?.Invoke();

            // Return a completed task
            return WorldShaperTask.CompletedTask;
        }

        public WorldShaperTask OnEnter(CancellationToken token = default)
        {
            // Invoke the OnEnter UnityEvent
            onEnter?.Invoke();

            // Return a completed task
            return WorldShaperTask.CompletedTask;
        }

        public WorldShaperTask OnExit(CancellationToken token = default)
        {
            // Invoke the OnExit UnityEvent
            onExit?.Invoke();

            // Return a completed task
            return WorldShaperTask.CompletedTask;
        }
    }
}
