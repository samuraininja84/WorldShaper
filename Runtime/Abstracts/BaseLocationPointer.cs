using UnityEngine;

#if WORLDSHAPER_HAS_UNITASK
using TaskType = Cysharp.Threading.Tasks.UniTask;
#else
using TaskType = System.Threading.Tasks.Task;
#endif

namespace WorldShaper
{
    public abstract class BaseLocationPointer : MonoBehaviour, ILocationPointer
    {
        public virtual string Name => gameObject.name;

        public abstract void SetActive(bool status);

        public virtual async TaskType Initialize() => await TaskType.CompletedTask;

        public virtual async TaskType Activate() => await TaskType.CompletedTask;

        public virtual async TaskType Enter() => await TaskType.CompletedTask;

        public virtual async TaskType Exit() => await TaskType.CompletedTask;

        public virtual void AddInitializeBehaviour(IInitializeBehaviour behaviour) { }

        public virtual void AddActivateBehaviour(IActivateBehaviour behaviour) { }

        public virtual void AddEnterBehaviour(IEnterBehaviour behaviour) { }

        public virtual void AddExitBehaviour(IExitBehaviour behaviour) { }

        public virtual Vector3 GetPosition() => transform.position;

        public abstract string GetEndpoint();
    }
}
