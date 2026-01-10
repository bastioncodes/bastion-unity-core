using System;

namespace Bastion.Core
{
    public static class Services
    {
        private static IServiceProvider _provider;

        /// <summary>
        /// Installs the provider. Called once during boot.
        /// </summary>
        public static void Install(IServiceProvider provider)
        {
            if (_provider != null)
                throw new InvalidOperationException("Services provider already installed. Install can only be called once.");

            _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        }
        
        /// <summary>
        /// Registers an application-level service instance.
        /// Should only be called during the configuration phase.
        /// </summary>
        public static Registration Register(object instance)
        {
            EnsureInstalled();
            return _provider.Register(instance);
        }

        /// <summary>
        /// Retrieves a registered application-level service.
        /// Assumes configuration has already completed.
        /// </summary>
        public static T Resolve<T>() where T : class
        {
            EnsureInstalled();
            return _provider.Resolve<T>();
        }

        public static bool TryResolve<T>(out T service) where T : class
        {
            if (_provider == null)
            {
                service = null;
                return false;
            }

            return _provider.TryResolve(out service);
        }

        private static void EnsureInstalled()
        {
            if (_provider == null)
                throw new InvalidOperationException(
                    "Services is not installed. " +
                    "If you're using AppBehavior, ensure it installs Services during boot. " +
                    "Otherwise call Services.Install(yourProvider) first.");
        }
    }
}
