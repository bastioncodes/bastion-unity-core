using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Bastion.Core.Lifecycle;
using Bastion.Core.Utilities;
using Color = Bastion.Core.Utilities.Color;

namespace Bastion.Core
{
    public abstract class AppBehaviour : Singleton<AppBehaviour>
    {
        protected UnityLifecycleHook UnityLifecycleHook { get; private set; }
        
        protected virtual int ManagerInitTimeoutMs => 10000; // 10 seconds
        
        private readonly List<Manager> _startedManagers = new();

        protected override void Awake()
        {
            base.Awake();
            Services.Install(new ServiceRegistry());
            UnityLifecycleHook = gameObject.AddComponent<UnityLifecycleHook>();
            Configure();
        }
        
        /// <summary>
        /// Register services and build your object graph here (composition root).
        /// Use local variables; avoid Resolve() during construction when possible.
        /// </summary>
        protected abstract void Configure();

        /// <summary>
        /// Called after all managers finished initialization successfully.
        /// Use this as your entry point.
        /// </summary>
        protected virtual void OnLoaded() { }

        protected virtual void OnDestroy() => Shutdown();

        /// <inheritdoc cref="Bastion.Core.Services.Register" />
        protected Registration Register(object instance) => Services.Register(instance);

        /// <inheritdoc cref="Bastion.Core.Services.Resolve" />
        protected T Resolve<T>() where T : class => Services.Resolve<T>();
        
        protected void StartManagersInOrder(params Manager[] managers)
        {
            _ = StartInOrderAsync(managers);
        }
        
        private async Task StartInOrderAsync(Manager[] managers)
        {
            var totalStopwatch = Stopwatch.StartNew();

            foreach (var manager in managers)
            {
                var stopwatch = Stopwatch.StartNew();
                var tcs = new TaskCompletionSource<bool>();
                string managerName = LogUtility.Colorize(manager.GetType().Name, Color.Blue);
                
                manager.Init(() =>
                {
                    stopwatch.Stop();
                    _startedManagers.Add(manager);
                    
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                    long elapsedTime = stopwatch.ElapsedMilliseconds;
                    string startupTime = elapsedTime == 0 ? "< 1 ms" : $"{elapsedTime} ms";
                    
                    UnityEngine.Debug.Log($"{managerName} initialized in ({startupTime}).");
#endif
                    tcs.TrySetResult(true);
                }, error =>
                {
                    UnityEngine.Debug.LogError($"{managerName} encountered errors during initialization: {error.Message}");
                    tcs.TrySetException(error);
                });
                
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                var completed = await Task.WhenAny(tcs.Task, Task.Delay(ManagerInitTimeoutMs));
                if (completed != tcs.Task)
                    UnityEngine.Debug.LogError($"{managerName} Init() timed out after {ManagerInitTimeoutMs}ms. Did you forget onComplete/onError?");
#endif
                await tcs.Task;
            }

            totalStopwatch.Stop();
            
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            UnityEngine.Debug.Log($"Managers started in {totalStopwatch.ElapsedMilliseconds} ms.");
#endif
            OnLoaded();
        }

        private void Shutdown()
        {
            for (int i = _startedManagers.Count - 1; i >= 0; i--)
            {
                var manager = _startedManagers[i];
                try
                {
                    manager?.Dispose();
                }
                catch (Exception e)
                {
                    UnityEngine.Debug.LogException(e);
                }
            }

            _startedManagers.Clear();
        }
    }
}
