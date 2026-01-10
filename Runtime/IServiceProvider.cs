namespace Bastion.Core
{
    public interface IServiceProvider
    {
        Registration Register(object instance);
        T Resolve<T>() where T : class;
        bool TryResolve<T>(out T service) where T : class;
    }

    // Internal hook so Registration can bind without exposing extra API publicly
    internal interface IServiceProviderInternal
    {
        void BindUnique(System.Type abstraction, object instance);
    }
    
    public readonly struct Registration
    {
        private readonly IServiceProviderInternal _internal;
        private readonly object _instance;

        internal Registration(IServiceProviderInternal internalProvider, object instance)
        {
            _internal = internalProvider;
            _instance = instance;
        }

        public Registration As<TAbstraction>() where TAbstraction : class
        {
            _internal.BindUnique(typeof(TAbstraction), _instance);
            return this;
        }

        public Registration As(System.Type abstraction)
        {
            _internal.BindUnique(abstraction, _instance);
            return this;
        }
    }
}