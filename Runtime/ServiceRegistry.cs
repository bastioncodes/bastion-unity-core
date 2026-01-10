using System;
using System.Collections.Generic;

namespace Bastion.Core
{
    public sealed class ServiceRegistry : IServiceProvider, IServiceProviderInternal
    {
        private readonly Dictionary<Type, object> _services = new();

        public Registration Register(object instance)
        {
            if (instance == null) throw new ArgumentNullException(nameof(instance));
            
            // self-bind by default
            BindUnique(instance.GetType(), instance);

            return new Registration(this, instance);
        }

        public T Resolve<T>() where T : class
        {
            return TryResolve(out T s) ? s : throw new KeyNotFoundException($"Service not registered: {typeof(T).FullName}");
        }

        public bool TryResolve<T>(out T service) where T : class
        {
            if (_services.TryGetValue(typeof(T), out var obj) && obj is T typed)
            {
                service = typed;
                return true;
            }

            service = null;
            return false;
        }

        void IServiceProviderInternal.BindUnique(Type abstraction, object instance)
        {
            BindUnique(abstraction, instance);
        }

        private void BindUnique(Type abstraction, object instance)
        {
            if (abstraction == null) throw new ArgumentNullException(nameof(abstraction));
            if (instance == null) throw new ArgumentNullException(nameof(instance));

            if (!abstraction.IsInstanceOfType(instance))
            {
                throw new InvalidOperationException(
                    $"Cannot bind {abstraction.FullName} to instance of {instance.GetType().FullName}.");
            }

            if (_services.TryGetValue(abstraction, out var existing))
            {
                throw new InvalidOperationException(
                    $"Service already registered for {abstraction.FullName}.\n" +
                    $"Existing: {existing.GetType().FullName}\n" +
                    $"New:      {instance.GetType().FullName}");
            }

            _services.Add(abstraction, instance);
        }
    }
}
