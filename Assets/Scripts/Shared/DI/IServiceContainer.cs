namespace Shared.DI
{
    public interface IServiceContainer
    {
        void RegisterInstance<T>(T instance);
        IRegistrationBuilder Register<T>(Lifetime lifetime = Lifetime.Singleton) where T : class;
        IRegistrationBuilder Register<TService, TImplementation>(Lifetime lifetime = Lifetime.Singleton)
            where TImplementation : class, TService;
        T Resolve<T>();
        bool TryResolve<T>(out T service);
        IServiceScope CreateScope();
    }
}
