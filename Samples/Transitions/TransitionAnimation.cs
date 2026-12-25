using System;
using System.Threading;
using UnityEngine;
using WorldShaper.Threading.Tasks;

namespace WorldShaper.Samples
{
    public abstract class TransitionAnimation : MonoBehaviour, ITransition
    {
        [Header("Transition Identifier")]
        [SerializeField] protected TransitionIdentifier identifier;
        [HideInInspector] public bool animatingIn;
        [HideInInspector] public bool animatingOut;

        public Action OnTransitionIn;
        public Action OnTransitionOut;
        public Action<bool> OnTransition;

        public virtual async WorldShaperTask AnimateTransitionIn(bool realTime = false, CancellationToken token = default) { await WorldShaperTask.CompletedTask; }

        public virtual async WorldShaperTask AnimateTransitionOut(bool realTime = false, CancellationToken token = default) { await WorldShaperTask.CompletedTask; }

        public virtual void SetTransitionState(bool status) { }

        public abstract float GetDuration();

        public virtual TransitionIdentifier GetIdentifier() => identifier;
    }
}