using System.Threading;
using UnityEngine;
using WorldShaper.Threading.Tasks;

namespace WorldShaper
{
    public abstract class BaseLocationPointer : MonoBehaviour, ILocationPointer
    {
        public virtual string Name => gameObject.name;

        public abstract void SetActive(bool status);

        public virtual async WorldShaperTask Initialize(CancellationToken token = default) => await WorldShaperTask.CompletedTask;

        public virtual async WorldShaperTask Activate(CancellationToken token = default) => await WorldShaperTask.CompletedTask;

        public virtual async WorldShaperTask Enter(CancellationToken token = default) => await WorldShaperTask.CompletedTask;

        public virtual async WorldShaperTask Exit(CancellationToken token = default) => await WorldShaperTask.CompletedTask;

        public virtual void AddInitializeBehaviour(IInitializeBehaviour behaviour) { }

        public virtual void AddActivateBehaviour(IActivateBehaviour behaviour) { }

        public virtual void AddEnterBehaviour(IEnterBehaviour behaviour) { }

        public virtual void AddExitBehaviour(IExitBehaviour behaviour) { }

        public virtual Vector3 GetPosition() => transform.position;

        public abstract string GetEndpoint();
    }
}
