using System;
using System.Collections.Generic;

namespace Origine
{
    /// <summary>
    /// 反应器接口
    /// </summary>
    public interface IExpressionReactor : IDisposable
    {
        /// <summary>
        /// 条件判断
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="exprs"></param>
        /// <param name="success"></param>
        void Condition<T>(IEnumerable<IConditionExpression<T>> exprs, bool multiple = true,
            Action<object> success = null,
            Action<object> fail = null)
                where T : IExpressionConfig;

        /// <summary>
        /// 进度报告
        /// </summary>
        /// <typeparam name="TConfig"></typeparam>
        /// <param name="conditions"></param>
        /// <param name="exprs"></param>
        /// <param name="current"></param>
        /// <param name="callback"></param>
        void Progress<T, TValue>(IConditionExpressionCollection<T> exprs,
            int index,
            ICounter<TValue> current,
            Action<ICounter<TValue>, int, IDisposable> action)
                where T : IExpressionConfig
                where TValue : struct;
    }

    public interface IExpressionReactor<TEvent>
        : IExpressionReactor
    {
        TEvent LastEvent { get; }
    }
}
