using System;
using System.Threading.Tasks;
using UnityEngine;

#if WORLDSHAPER_HAS_UNITASK
using TaskType = Cysharp.Threading.Tasks.UniTask;
#else
using TaskType = System.Threading.Tasks.Task;
#endif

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

        public virtual async TaskType AnimateTransitionIn(bool realTime = false) { await Task.CompletedTask; }

        public virtual async TaskType AnimateTransitionOut(bool realTime = false) { await Task.CompletedTask; }

        public virtual void SetTransitionState(bool status) { }

        public abstract float GetDuration();

        public virtual TransitionIdentifier GetIdentifier() => identifier;
    }
}