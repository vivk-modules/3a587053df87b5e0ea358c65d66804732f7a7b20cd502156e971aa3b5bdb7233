using System;
using System.Collections.Generic;
using System.Reflection;
using Cysharp.Threading.Tasks;
using Shared.Core.Services;
using UnityEngine;

namespace Shared.DI
{
    public sealed class ServiceContainer : IServiceContainer
    {
        private readonly Dictionary<Type, Registration> _registrations = new();
        private readonly Dictionary<Type, List<Registration>> _collectionRegistrations = new();
        private readonly List<IDisposable> _disposables = new();
        private readonly List<IInitializable> _initializables = new();
        private readonly ServiceContainer _parent;

        public ServiceContainer() { }

        private ServiceContainer(ServiceContainer parent)
        {
            _parent = parent;
        }

        public void RegisterInstance<T>(T instance)
        {
            if (instance == null)
            {
                Debug.LogError($"Cannot register null instance of type '{typeof(T).Name}'.");
                return;
            }
            _registrations[typeof(T)] = new Registration(instance);
        }

        public IRegistrationBuilder Register<T>(Lifetime lifetime = Lifetime.Singleton) where T : class
            => Register<T, T>(lifetime);

        public IRegistrationBuilder Register<TService, TImplementation>(Lifetime lifetime = Lifetime.Singleton)
            where TImplementation : class, TService
        {
            Registration reg = new(typeof(TImplementation), lifetime);
            _registrations[typeof(TService)] = reg;
            return reg;
        }

        public T Resolve<T>()
            => (T)Resolve(typeof(T));

        public bool TryResolve<T>(out T service)
        {
            if (TryFindRegistration(typeof(T), out _))
            {
                service = (T)Resolve(typeof(T));
                return true;
            }

            service = default;
            return false;
        }

        public IServiceScope CreateScope()
            => new ServiceScope(this);

        private object Resolve(Type serviceType)
        {
            if (!TryFindRegistration(serviceType, out Registration reg))
            {
                Debug.LogError($"Service '{serviceType.Name}' is not registered.");
                return null;
            }

            if (reg.Instance != null)
                return reg.Instance;

            if (reg.Lifetime == Lifetime.Singleton && reg.HasCached)
                return reg.Cached;

            object instance = CreateInstance(reg.ImplementationType, reg.ExtraArgs);

            if (reg.Lifetime == Lifetime.Singleton)
            {
                reg.Cached = instance;
                reg.HasCached = true;
            }

            TrackDisposable(instance);
            TrackInitializable(instance);
            return instance;
        }

        private bool TryFindRegistration(Type type, out Registration reg)
        {
            if (_registrations.TryGetValue(type, out reg))
                return true;
            if (_parent != null)
                return _parent.TryFindRegistration(type, out reg);
            return false;
        }

        private void TrackDisposable(object instance)
        {
            if (instance is IDisposable disposable && !IsRegisterInstance(instance))
                _disposables.Add(disposable);
        }

        private void TrackInitializable(object instance)
        {
            if (instance is IInitializable initializable && !IsRegisterInstance(instance))
                _initializables.Add(initializable);
        }

        private bool IsRegisterInstance(object instance)
        {
            foreach (Registration reg in _registrations.Values)
            {
                if (reg.Instance != null && ReferenceEquals(reg.Instance, instance))
                    return true;
            }

            return false;
        }

        private object CreateInstance(Type type, object[] extraArgs)
        {
            ConstructorInfo[] ctors = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance);
            if (ctors.Length == 0)
            {
                Debug.LogError($"No public constructor found for '{type.Name}'.");
                return null;
            }

            Array.Sort(ctors, (a, b) => b.GetParameters().Length.CompareTo(a.GetParameters().Length));

            for (int ci = 0; ci < ctors.Length; ci++)
            {
                ParameterInfo[] parameters = ctors[ci].GetParameters();
                if (parameters.Length == 0)
                    return Activator.CreateInstance(type);

                if (!TryResolveParameters(parameters, extraArgs, out object[] args))
                    continue;

                return ctors[ci].Invoke(args);
            }

            Debug.LogError(
                $"No resolvable constructor found for '{type.Name}'. " +
                "Ensure all constructor parameters are registered in the container.");
            return null;
        }

        private bool TryResolveParameters(ParameterInfo[] parameters, object[] extraArgs, out object[] args)
        {
            args = new object[parameters.Length];
            HashSet<object> usedArgs = new();

            for (int pi = 0; pi < parameters.Length; pi++)
            {
                Type paramType = parameters[pi].ParameterType;

                object extra = FindExtraArg(paramType, extraArgs, usedArgs);
                if (extra != null)
                {
                    args[pi] = extra;
                    continue;
                }

                if (TryFindRegistration(paramType, out _))
                {
                    args[pi] = Resolve(paramType);
                    continue;
                }

                args = null;
                return false;
            }

            return true;
        }

        private static object FindExtraArg(Type type, object[] extraArgs, HashSet<object> used)
        {
            if (extraArgs == null)
                return null;

            for (int i = 0; i < extraArgs.Length; i++)
            {
                if (extraArgs[i] != null && !used.Contains(extraArgs[i]) && type.IsInstanceOfType(extraArgs[i]))
                {
                    used.Add(extraArgs[i]);
                    return extraArgs[i];
                }
            }

            return null;
        }

        internal void DisposeTracked()
        {
            for (int i = _disposables.Count - 1; i >= 0; i--)
                _disposables[i].Dispose();
            _disposables.Clear();
            _initializables.Clear();
        }

        internal async UniTask InitializeTrackedAsync()
        {
            for (int i = 0; i < _initializables.Count; i++)
                await _initializables[i].InitializeAsync();
        }

        private sealed class Registration : IRegistrationBuilder
        {
            public readonly Type ImplementationType;
            public readonly Lifetime Lifetime;
            public readonly object Instance;
            public object Cached;
            public bool HasCached;
            public object[] ExtraArgs;

            public Registration(object instance)
            {
                Instance = instance;
                Lifetime = Lifetime.Singleton;
                ImplementationType = null;
            }

            public Registration(Type implType, Lifetime lifetime)
            {
                ImplementationType = implType;
                Lifetime = lifetime;
                Instance = null;
            }

            public IRegistrationBuilder WithArguments(params object[] args)
            {
                ExtraArgs = args;
                return this;
            }
        }

        private sealed class ServiceScope : IServiceScope
        {
            private readonly ServiceContainer _container;
            private bool _disposed;

            public ServiceScope(ServiceContainer parent)
            {
                _container = new ServiceContainer(parent);
            }

            public void RegisterInstance<T>(T instance)
                => _container.RegisterInstance(instance);

            public IRegistrationBuilder Register<T>(Lifetime lifetime = Lifetime.Singleton) where T : class
                => _container.Register<T>(lifetime);

            public IRegistrationBuilder Register<TService, TImplementation>(Lifetime lifetime = Lifetime.Singleton)
                where TImplementation : class, TService
                => _container.Register<TService, TImplementation>(lifetime);

            public T Resolve<T>()
                => _container.Resolve<T>();

            public bool TryResolve<T>(out T service)
                => _container.TryResolve(out service);

            public IServiceScope CreateScope()
                => _container.CreateScope();

            public UniTask InitializeAsync()
                => _container.InitializeTrackedAsync();

            public void Dispose()
            {
                if (_disposed) return;
                _container.DisposeTracked();
                _disposed = true;
            }
        }
    }
}
