using System.Threading;
using WorldShaper.Threading.Tasks;

#if WORLDSHAPER_HAS_UNITASK
using BoolTask = Cysharp.Threading.Tasks.UniTask<bool>;
#else
using BoolTask = System.Threading.Tasks.Task<bool>;
#endif

namespace WorldShaper
{
    /// <summary>
    /// Defines a contract for behavior interfaces that can be implemented by classes to provide specific behavior logic.
    /// </summary>
    public interface IBehaviour
    {
        /// <summary>
        /// Determines whether the specified status is active.
        /// </summary>
        /// <param name="status">A boolean value representing the status to evaluate.</param>
        /// <returns><see langword="true"/> if the specified status is active; otherwise, <see langword="false"/>.</returns>
        virtual BoolTask IsActive(bool status) => WorldShaperTask.FromResult(status);
    }

    public interface IInitializeBehaviour : IBehaviour
    {
        /// <summary>
        /// Executes initialization logic for the derived class. Limited to one-time setup operations for all <see cref="ILocationPointer"/>s in the context.
        /// </summary>
        /// <remarks>
        /// This method is intended to be overridden in a derived class to provide custom initialization logic. 
        /// The base implementation does nothing and completes immediately.
        /// </remarks>
        /// <param name="token">A cancellation token that can be used to cancel the initialization operation. The default value is <see langword="default"/>.</param>
        /// <returns>A <see cref="WorldShaperTask"/> that represents the asynchronous operation.</returns>
        WorldShaperTask OnInitialize(CancellationToken token = default);
    }

    public interface IActivateBehaviour : IBehaviour
    {
        /// <summary>
        /// Executes activation logic for the derived class. Limited to the <see cref="ILocationPointer"/> that is being entered from.
        /// </summary>
        /// <remarks>The default implementation completes immediately. Override this method in a derived class to provide custom activation logic.</remarks>
        /// <param name="token">A cancellation token that can be used to cancel the activation operation. The default value is <see langword="default"/>.</param>
        /// <returns>A <see cref="WorldShaperTask"/> that represents the asynchronous operation.</returns>
        WorldShaperTask OnActivate(CancellationToken token = default);
    }

    public interface IEnterBehaviour : IBehaviour
    {
        /// <summary>
        /// Executes logic when entering a specific <see cref="ILocationPointer"/>.
        /// </summary>
        /// <remarks>
        /// This method is typically invoked automatically by the <see cref="ILocationPointer"/> when the behavior is activated.
        /// Override this method to define custom behavior that should execute upon entering the <see cref="ILocationPointer"/>.
        /// </remarks>
        /// <param name="token">A cancellation token that can be used to cancel the enter operation. The default value is <see langword="default"/>.</param>
        /// <returns>A <see cref="WorldShaperTask"/> that represents the asynchronous operation. The <see cref="WorldShaperTask"/> completes when the entry logic has finished executing.</returns>
        WorldShaperTask OnEnter(CancellationToken token = default);
    }

    public interface IExitBehaviour : IBehaviour
    {
        /// <summary>
        /// Executes logic when exiting a specific <see cref="ILocationPointer"/>.
        /// </summary>
        /// <remarks>
        /// This method is typically invoked automatically by the <see cref="ILocationPointer"/> when the behavior is deactivated.
        /// Override this method to define custom behavior that should execute upon exiting the <see cref="ILocationPointer"/>.
        /// </remarks>
        /// <param name="token">A cancellation token that can be used to cancel the exit operation. The default value is <see langword="default"/>.</param>
        /// <returns>A <see cref="WorldShaperTask"/> that represents the asynchronous operation. The <see cref="WorldShaperTask"/> completes when the exit logic has finished executing.</returns>
        WorldShaperTask OnExit(CancellationToken token = default);
    }
}