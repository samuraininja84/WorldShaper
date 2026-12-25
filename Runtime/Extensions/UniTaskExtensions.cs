using System;
using System.Linq;
using System.Collections.Generic;

#if WORLDSHAPER_HAS_UNITASK

using Cysharp.Threading.Tasks;

namespace WorldShaper
{
    public static class UniTaskExtensions
    {
        /// <summary>
        /// Wraps the provided object into a completed UniTask.
        /// </summary>
        /// <param name="obj">The object to be wrapped in a UniTask.</param>
        /// <typeparam name="T">The type of the object.</typeparam>
        /// <returns>A completed UniTask containing the object.</returns>
        public static UniTask<T> AsCompletedUniTask<T>(this T obj) => UniTask.FromResult(obj);

        /// <summary>
        /// Waits for all the UniTasks in the provided collection to complete.
        /// </summary>
        /// <remarks>
        /// This method is useful for scenarios where you need to wait for multiple asynchronous operations to complete. 
        /// If any of the UniTasks in the collection fail, the returned UniTask will also fail and propagate the first encountered exception.
        /// </remarks>
        /// <param name="tasks">A collection of UniTasks to wait for. The collection must not be null, and its elements must not be null.</param>
        /// <returns>
        /// A UniTask that represents the completion of all the UniTasks in the collection. 
        /// If the collection is empty, the returned UniTask is already completed.
        /// </returns>
        public static UniTask Combine(this IEnumerable<UniTask> tasks)
        {
            // If there are no UniTasks, return a completed UniTask.
            if (tasks == null || !tasks.Any()) return UniTask.CompletedTask;

            // Return a UniTask that completes when all provided UniTasks are completed.
            return UniTask.WhenAll(tasks);
        }
    }
}

#endif