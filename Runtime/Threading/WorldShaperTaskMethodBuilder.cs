using System;
using System.Security;
using System.Diagnostics;
using System.Runtime.CompilerServices;

#if WORLDSHAPER_HAS_UNITASK
using Cysharp.Threading.Tasks.CompilerServices;
#else
using TaskType = System.Threading.Tasks.Task;
#endif

namespace WorldShaper.Threading.Tasks
{
    public struct WorldShaperTaskMethodBuilder
    {
        private AsyncUniTaskMethodBuilder methodBuilder;

        public WorldShaperTask Task
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            [DebuggerHidden]
            get
            {
                return methodBuilder.Task;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static AsyncUniTaskMethodBuilder GetBuilder()
        {
            return AsyncUniTaskMethodBuilder.Create();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [DebuggerHidden]
        public static WorldShaperTaskMethodBuilder Create()
        {
            return new WorldShaperTaskMethodBuilder
            {
                methodBuilder = GetBuilder()
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [DebuggerHidden]
        public void SetException(Exception exception)
        {
            methodBuilder.SetException(exception);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [DebuggerHidden]
        public void SetResult()
        {
            methodBuilder.SetResult();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [DebuggerHidden]
        public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : INotifyCompletion where TStateMachine : IAsyncStateMachine
        {
            methodBuilder.AwaitOnCompleted(ref awaiter, ref stateMachine);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [DebuggerHidden]
        [SecuritySafeCritical]
        public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : ICriticalNotifyCompletion where TStateMachine : IAsyncStateMachine
        {
            methodBuilder.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [DebuggerHidden]
        public void Start<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : IAsyncStateMachine
        {
            methodBuilder.Start(ref stateMachine);
        }

        [DebuggerHidden]
        public void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            methodBuilder.SetStateMachine(stateMachine);
        }
    }
}
