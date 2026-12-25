using UnityEngine;

#if WORLDSHAPER_HAS_UNITASK
using TaskType = Cysharp.Threading.Tasks.UniTask;
#else
using TaskType = System.Threading.Tasks.Task;
#endif

namespace WorldShaper
{
    public class RelocateBehaviour : MonoBehaviour, IActivateBehaviour
    {
        [Header("Intialization")]
        public ObjectLocator target = ObjectLocator.Default;
        public Vector3 positionOffset;
        public float sphereRadius = 0.1f;

        public Vector3 Position => transform.position + positionOffset;

        public virtual TaskType OnActivate()
        {
            // Ensure the target reference is valid
            target.FindIfNull();

            // Set the target position
            target.Set(Position);

            // Return a completed task
            return TaskType.CompletedTask;
        }

        private void OnDrawGizmosSelected()
        {
            // Draw the position 
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(Position, sphereRadius);
        }

        private void Reset() => target.FindIfNull();
    }
}
