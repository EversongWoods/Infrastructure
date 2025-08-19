using System;
using System.Collections.Generic;
using System.Linq;

using UnityEngine;

namespace Origine
{
    public sealed class PresenterManager : GameModule, IPresenterManager
    {
        private readonly Dictionary<Type, PresenterBase> presenterDict = new Dictionary<Type, PresenterBase>();
        private readonly List<IUpdatable> presenters = new List<IUpdatable>();
        private readonly Dictionary<string, Type> typeCaches = new Dictionary<string, Type>();
        public override int Priority => 0;

        [Inject]
        private readonly IObjectResolver _objectResolver;

        public void Initialize()
        {
            var psters = _objectResolver.Resolve<IEnumerable<PresenterBase>>();
            psters = psters.OrderBy(i => i.Priority);

            foreach (var pster in psters)
            {
                try
                {
                    if (pster.Enabled) continue;
                    pster.Initialize();
                    presenterDict[pster.GetType()] = pster;
                    if (pster is IUpdatable updatable)
                        presenters.Add(updatable);
                    Debug.Log($"Initialize presenter {pster.GetType().Name}");
                }
                catch (Exception exc)
                {
                    Debug.LogError(exc);
                    continue;
                }
            }

            foreach (var pster in presenterDict.Values)
            {
                if (!pster.Enabled) continue;
                pster.AfterInitialize();
            }
        }

        public override void OnUpdate(float deltaTime)
        {
            for (int i = 0; i < presenters.Count; i++)
            {
                if (!presenters[i].Enabled) continue;
                presenters[i].OnUpdate(deltaTime);
            }
        }

        public override void OnDispose()
        {
            foreach (var pster in presenterDict.Values)
            {
                pster.Reset();
            }

            presenters.Clear();
        }

        public T Get<T>() where T : PresenterBase => (T)Get(typeof(T));

        public PresenterBase Get(Type type)
        {
            if (!presenterDict.ContainsKey(type))
                return null;

            var pster = presenterDict[type];
            if (!pster.Enabled)
                pster.Initialize();
            return pster;
        }

        public void ForEach<T>(Action<T> action, Comparison<T> comparison = null) where T : class
        {
            if (action == null)
                return;

            var psters = presenterDict.Values.OfType<T>().ToList();
            if (comparison != null)
            {
                psters.Sort(comparison);
            }

            foreach (var pster in psters)
            {
                try
                {
                    action?.Invoke(pster);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Presenter=[{pster.GetType()}] error, Detail= {ex}");
                }
            }
        }

        public PresenterBase Get(string typeName)
        {
            Type type;
            if (!typeCaches.ContainsKey(typeName))
            {
                type = AssemblyCollection.GetType(typeName);
                if (type != null) typeCaches[typeName] = type;
            }
            else
            {
                type = typeCaches[typeName];
            }

            return Get(type);
        }

        public void Reset()
        {
            foreach (var pster in presenterDict.Values)
            {
                pster.Reset();
            }
        }
    }
}
