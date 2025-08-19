using Cysharp.Threading.Tasks;

using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

using R3;
using System;

namespace Origine
{
    public abstract class Reactor
    {
        private static Dictionary<string, IExpressionReactor> reactors;
        public static IReadOnlyDictionary<string, IExpressionReactor> Reactors => reactors;

        static Reactor()
        {
            reactors = new Dictionary<string, IExpressionReactor>();
            var reactorList = AssemblyCollection
                .GetTypes(t => typeof(IExpressionReactor).IsAssignableFrom(t) && !t.IsAbstract)
                .OrderBy(t => t.Name)
                .ToList();

            foreach (var type in reactorList)
            {
                var field = type.BaseType.BaseType.GetField("instance", BindingFlags.Static | BindingFlags.NonPublic);
                var reactor = field.GetValue(null);
                if (reactor is not IExpressionReactor value)
                    continue;

                var name = type.Name;
                if (type.TryGetAttribute(out DisplayNameAttribute dn)) name = dn.DisplayName;
                reactors[name] = value;
            }
        }
    }

    /// <summary>
    /// 事件反应器，用于发布和订阅事件
    /// </summary>
    /// <typeparam name="TInstance"></typeparam>
    /// <typeparam name="TEvent"></typeparam>
    public abstract class Reactor<TInstance, TEvent>
        where TInstance : Reactor<TInstance, TEvent>, new()
    {
        #region static
        protected static readonly TInstance instance = new TInstance();

        /// <summary>
        /// 触发事件
        /// </summary>
        /// <param name="evt"></param>
        public static void Notify(TEvent evt)
        {
            if (instance._disposed) return;
            instance.observable.OnNext(evt);
        }

        /// <summary>
        /// 延迟触发事件
        /// </summary>
        /// <param name="evt"></param>
        /// <param name="second"></param>
        public static async UniTask NotifyAsync(TEvent evt, float second = 0.1f)
        {
            if (instance._disposed) return;
            await UniTask.Delay(System.TimeSpan.FromSeconds(second));
            instance.observable.OnNext(evt);
        }

        /// <summary>
        /// 观察事件，订阅响应器的事件数据
        /// </summary>
        /// <returns></returns>
        public static Observable<TEvent> ObserveEvent()
        {
            if (instance._disposed) return Observable.Empty<TEvent>();
            return instance.observable;
        }

        #endregion

        protected readonly Subject<TEvent> observable = new();
        protected bool _disposed;

        public void Dispose()
        {
            observable.Dispose();
            _disposed = true;
        }

    }

    /// <summary>
    /// 无事件参数的响应器
    /// </summary>
    /// <typeparam name="TInstance"></typeparam>
    public class Reactor<TInstance> : Reactor<TInstance, Unit>
        where TInstance : Reactor<TInstance, Unit>, new()
    {
        public static void Notify() => Notify(Unit.Default);
    }
}