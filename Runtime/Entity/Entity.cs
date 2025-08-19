using System;
using System.Collections.Generic;
using System.Linq;

using ObservableCollections;

using R3;

namespace Origine
{
    public partial class Entity : IDisposable
    {
        protected readonly ObservableDictionary<Type, EntityComponent> _componentsDict = new ObservableDictionary<Type, EntityComponent>();
        protected readonly ObservableDictionary<Type, HashSet<EntityComponent>> _componentInterfaces = new ObservableDictionary<Type, HashSet<EntityComponent>>();
        protected readonly List<IUpdatable> _updates = new List<IUpdatable>();
        protected bool disposed = false;

        public T AddComponent<T>() where T : EntityComponent, new() => (T)AddComponent(typeof(T));

        public EntityComponent AddComponent(string componentName)
        {
            var type = AssemblyCollection.GetType(componentName);
            return AddComponent(type);
        }

        public virtual EntityComponent AddComponent(Type componentType)
        {
            if (_componentsDict.ContainsKey(componentType))
                return _componentsDict[componentType];

            var tmpComponent = (EntityComponent)ReferencePool.Take(componentType);
            if (tmpComponent == null)
                UnityEngine.Debug.LogError($"Cannot found component {componentType}!");
            AddInstance(tmpComponent);
            return tmpComponent;
        }

        public virtual void AddInstance(EntityComponent instance)
        {
            if (_componentsDict.ContainsKey(instance.GetType()))
                return;

            if (instance is IUpdatable updateComponent)
                _updates.Add(updateComponent);

            _componentsDict.Add(instance.GetType(), instance);
            foreach (var @interface in instance.GetType().GetInterfaces())
            {
                if (!_componentInterfaces.ContainsKey(@interface))
                    _componentInterfaces[@interface] = new HashSet<EntityComponent>();
                _componentInterfaces[@interface].Add(instance);
            }

            if (instance is IInitializer initializer)
                initializer.Initialize();
            instance.OnCreate(this);
            instance.Enabled = true;
        }

        public virtual EntityComponent AddComponent<TParam>(Type componentType, TParam parameter)
        {
            var comp = AddComponent(componentType);
            if (comp is IInitializer<TParam> initializer)
                initializer.Initialize(parameter);

            return comp;
        }

        public bool HasComponent<T>() => _componentsDict.ContainsKey(typeof(T));

        public bool HasComponetAssignedFrom<T>() => _componentInterfaces.ContainsKey(typeof(T)) || _componentsDict.ContainsKey(typeof(T));

        public virtual T AddComponent<T, A>(A a) where T : EntityComponent, new()
        {
            T tmpComponent = AddComponent<T>();
            if (tmpComponent is IInitializer<A> initializer)
                initializer.Initialize(a);

            return tmpComponent;
        }

        public T AddComponent<T, A, B>(A a, B b) where T : EntityComponent, new()
        {
            T tmpComponent = AddComponent<T>();
            if (tmpComponent is IInitializer<A, B> initializer)
                initializer.Initialize(a, b);
            return tmpComponent;
        }

        public T AddComponent<T, A, B, C>(A a, B b, C c) where T : EntityComponent, new()
        {
            T tmpComponent = AddComponent<T>();
            if (tmpComponent is IInitializer<A, B, C> initializer)
                initializer.Initialize(a, b, c);
            return tmpComponent;
        }

        public T AddComponent<T, A, B, C, D>(A a, B b, C c, D d) where T : EntityComponent, new()
        {
            T tmpComponent = AddComponent<T>();
            if (tmpComponent is IInitializer<A, B, C, D> initializer)
                initializer.Initialize(a, b, c, d);
            return tmpComponent;
        }

        public T GetComponent<T>() where T : EntityComponent => (T)GetComponent(typeof(T));


        public EntityComponent GetComponent(string componentType)
        {
            var type = AssemblyCollection.GetType(componentType);
            return GetComponent(type);
        }

        public EntityComponent GetComponent(Type componentType)
        {
            if (!_componentsDict.TryGetValue(componentType, out EntityComponent tmpComponent))
                return default;

            return tmpComponent;
        }

        public bool TryGetComponentByInterface<T>(out T @interface) where T : class
        {
            @interface = _componentInterfaces.ContainsKey(typeof(T))
                ? _componentInterfaces[typeof(T)].FirstOrDefault() as T
                : default;
            return (@interface != null);
        }

        public bool TryGetComponentsByInterface<T>(out IEnumerable<T> interfaces) where T : class
        {
            var type = typeof(T);
            interfaces = _componentInterfaces.ContainsKey(type)
                ? _componentInterfaces[type].OfType<T>()
                : default;
            return interfaces != null;
        }

        public bool TryGetComponent<T>(out T comp) where T : EntityComponent
        {
            comp = GetComponent<T>();
            return comp != null;
        }

        public void RemoveComponent(string componentName)
        {
            var type = AssemblyCollection.GetType(componentName);
            RemoveComponent(type);
        }

        public void RemoveComponent<T>() where T : EntityComponent => RemoveComponent(typeof(T));

        public virtual void RemoveComponent(Type componentType)
        {
            if (!_componentsDict.TryGetValue(componentType, out EntityComponent tmpComponent))
                return;
            tmpComponent.Enabled = false;
            _componentsDict.Remove(componentType);
            if (tmpComponent is IUpdatable updateComponent)
                _updates.Remove(updateComponent);
            ReferencePool.Return(tmpComponent);
        }

        public virtual void Dispose()
        {
            foreach (var comp in _componentsDict)
            {
                comp.Value.Enabled = false;
                ReferencePool.Return(comp.Value);
            }

            _updates.Clear();
            _componentsDict.Clear();
            disposed = true;
        }

        public virtual void OnUpdate(float deltaTime)
        {
            for (int i = 0; i < _updates.Count; i++)
            {
                if (!_updates[i].Enabled) continue;
                _updates[i].OnUpdate(deltaTime);
            }
        }
    }
}
