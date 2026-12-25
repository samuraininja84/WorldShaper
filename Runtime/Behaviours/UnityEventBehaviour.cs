using UnityEngine;
using UnityEngine.Events;

#if WORLDSHAPER_HAS_UNITASK
using TaskType = Cysharp.Threading.Tasks.UniTask;
#else
using TaskType = System.Threading.Tasks.Task;
#endif

namespace WorldShaper
{
    public sealed class UnityEventBehaviour : MonoBehaviour, IInitializeBehaviour, IActivateBehaviour, IEnterBehaviour, IExitBehaviour
    {
        public UnityEvent onInitialize;
        public UnityEvent onActivate;
        public UnityEvent onEnter;
        public UnityEvent onExit;

        public TaskType OnInitialize()
        {
            // Invoke the OnInitialize UnityEvent
            onInitialize?.Invoke();

            // Return a completed task
            return TaskType.CompletedTask;
        }

        public TaskType OnActivate()
        {
            // Invoke the OnActivate UnityEvent
            onActivate?.Invoke();

            // Return a completed task
            return TaskType.CompletedTask;
        }

        public TaskType OnEnter()
        {
            // Invoke the OnEnter UnityEvent
            onEnter?.Invoke();

            // Return a completed task
            return TaskType.CompletedTask;
        }

        public TaskType OnExit()
        {
            // Invoke the OnExit UnityEvent
            onExit?.Invoke();

            // Return a completed task
            return TaskType.CompletedTask;
        }
    }
}
