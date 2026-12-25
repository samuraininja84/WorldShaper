using System;
using System.Linq;
using System.Threading;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

#if WORLDSHAPER_HAS_UNITASK
using Cysharp.Threading.Tasks;
using TaskType = Cysharp.Threading.Tasks.UniTask;
using Awaiter = Cysharp.Threading.Tasks.UniTask.Awaiter;
using UniTaskStatus = Cysharp.Threading.Tasks.UniTaskStatus;
using AsyncOperationHandle = UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle;
#else
using TaskType = System.Threading.Tasks.Task;
#endif

namespace WorldShaper.Threading.Tasks
{
    [AsyncMethodBuilder(typeof(WorldShaperTaskMethodBuilder))]
    public readonly struct WorldShaperTask
    {
        private readonly TaskType _task;

        public TaskType Task => _task;

        public static WorldShaperTask CompletedTask => new(TaskType.CompletedTask);

        public WorldShaperTask(TaskType task) => _task = task;

        public static async TaskType Yield() => await TaskType.Yield();

        public static TaskType WhenAll(params TaskType[] tasks) => WhenAll((IEnumerable<TaskType>)tasks);

        public static async TaskType WhenAll(IEnumerable<TaskType> tasks)
        {
            var list = new List<TaskType>();
            foreach (TaskType task in tasks) list.Add(task);
            await TaskType.WhenAll(list.ToArray());
        }

        public static implicit operator TaskType(WorldShaperTask value) => value._task;

#if WORLDSHAPER_HAS_UNITASK

        public static Cysharp.Threading.Tasks.UniTask<T> FromResult<T>(T value) => Cysharp.Threading.Tasks.UniTask.FromResult(value);

        public static implicit operator WorldShaperTask(Cysharp.Threading.Tasks.UniTask task) => new(task);

        public static implicit operator WorldShaperTask(System.Threading.Tasks.Task task) => new(task.AsUniTask());

        public static implicit operator WorldShaperTask(Awaitable awaitable) => new(awaitable.AsUniTask());

        public static TaskType Delay(int milliseconds, CancellationToken token = default) => Delay(TimeSpan.FromMilliseconds(milliseconds), token);

        public static TaskType Delay(TimeSpan timeSpan, CancellationToken token = default) => TaskType.Delay(timeSpan, ignoreTimeScale: false, PlayerLoopTiming.Update, token);

        public static TaskType WaitUntil(Func<bool> predicate, CancellationToken token = default) => TaskType.WaitUntil(predicate, PlayerLoopTiming.Update, token);

        public static TaskType WaitUntilCanceled(CancellationToken token) => TaskType.WaitUntilCanceled(token);

        public static IEnumerator ToCoroutine(Func<TaskType> factory) => TaskType.ToCoroutine(async delegate { await factory(); });

        public static async TaskType WaitForAsyncOperation(AsyncOperationHandle operationHandle, CancellationToken cancellationToken) => await operationHandle.ToUniTask(null, PlayerLoopTiming.Update, cancellationToken);

        public Awaiter GetAwaiter() => Task.GetAwaiter();

        public readonly bool IsCompleted() => Task.Status != UniTaskStatus.Pending;

        public readonly bool IsCompletedSuccessfully() => Task.Status == UniTaskStatus.Succeeded;

        public readonly void Forget() => Task.Forget();

#else
        public static System.Threading.Tasks.Task<T> FromResult<T>(T value) => new(TaskType.FromResult(value));

        public static TaskType Delay(int milliseconds, CancellationToken token = default) => System.Threading.Tasks.Task.Delay(TimeSpan.FromMilliseconds(milliseconds), token);
#endif
    }

#if WORLDSHAPER_HAS_UNITASK
    
    [AsyncMethodBuilder(typeof(WorldShaperTaskMethodBuilder))]
    public struct WorldShaperTask<T>
    {
        public UniTask<T> _task;

        public static UniTask<T> FromResult(T value) => UniTask.FromResult(value);

        public readonly UniTask<T>.Awaiter GetAwaiter() => _task.GetAwaiter();

        public readonly bool IsCompleted() => _task.Status != UniTaskStatus.Pending;

        public readonly bool IsCompletedSuccessfully() => _task.Status == UniTaskStatus.Succeeded;

        public static implicit operator UniTask<T>(WorldShaperTask<T> task) => task._task;

        public static implicit operator WorldShaperTask<T>(UniTask<T> task) => new()
        {
            _task = task
        };

        public static implicit operator WorldShaperTask<T>(System.Threading.Tasks.Task<T> task) => new()
        {
            _task = task.AsUniTask()
        };

        public static implicit operator WorldShaperTask<T>(Awaitable<T> awaitable) => new()
        {
            _task = awaitable.AsUniTask()
        };

        public readonly void Forget() => _task.Forget();
    }

#endif

    /// <summary>
    /// Provides extension methods for combining WorldShaperTask instances.
    /// </summary>
    public static class WorldShaperTaskExtensions
    {
        public static WorldShaperTask Combine(this IEnumerable<WorldShaperTask> tasks) => new(WorldShaperTask.WhenAll(tasks.Select(t => t.Task)));
    }
}
