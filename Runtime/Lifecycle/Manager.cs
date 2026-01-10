using System;
using UnityEngine;

namespace Bastion.Core.Lifecycle
{
    /// <summary>
    /// Provides a base class for managing application resources and operations, 
    /// allowing for explicit control over initialization and disposal processes.
    /// </summary>
    public abstract class Manager : IDisposable
    {
        public static event Action<Type> ManagerInitialized;
        
        /// <inheritdoc cref="Bastion.Core.Services.Resolve" />
        protected T Resolve<T>() where T : class => Services.Resolve<T>();

        /// <summary>
        /// Starts and initializes the manager.
        /// Do not override this method. Instead, override <see cref="Start"/>.
        /// </summary>
        /// <param name="onComplete">Callback invoked when initialization is successfully completed.</param>
        /// <param name="onError">Callback invoked if an initialization error occurs.</param>
        public virtual void Init(Action onComplete = null, Action<Exception> onError = null)
        {
            try
            {
                Start(() =>
                {
                    ManagerInitialized?.Invoke(GetType());
                    onComplete?.Invoke();
                }, onError);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                onError?.Invoke(e);
            }
        }
        
        /// <summary>
        /// Initializes the manager, with optional completion and error handling callbacks.
        /// </summary>
        /// <param name="onComplete">Callback invoked when initialization is successfully completed.</param>
        /// <param name="onError">Callback invoked if an initialization error occurs.</param>
        protected abstract void Start(Action onComplete = null, Action<Exception> onError = null);
        
        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public virtual void Dispose()
        {
            //
        }
    }
}
