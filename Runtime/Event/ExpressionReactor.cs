using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using R3;

using UnityEngine;

namespace Origine
{
    /// <summary>
    /// 表达式事件反应器执行条件和进度处理逻辑
    /// </summary>
    /// <typeparam name="TInstance"></typeparam>
    /// <typeparam name="TEvent"></typeparam>
    public abstract class ExpressionReactor<TInstance, TEvent> : Reactor<TInstance, TEvent>, IExpressionReactor<TEvent>
        where TInstance : Reactor<TInstance, TEvent>, new()
    {
        public TEvent LastEvent { get; private set; }

        /// <summary>
        /// 给定条件表达式，执行判断
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="exprs"></param>
        /// <param name="success"></param>
        public void Condition<T>(IEnumerable<IConditionExpression<T>> exprs,
            bool multiple = true,
            Action<object> success = null,
            Action<object> fail = null) where T : IExpressionConfig
        {
            var disposable = Disposable.Empty;
            disposable = observable
                .Subscribe(evt =>
                {
                    try
                    {
                        LastEvent = evt;
                        var result = exprs.RunConditions(evt);
                        if (result)
                        {
                            success?.Invoke(evt);
                            if (multiple)
                                return;
                            disposable.Dispose();
                        }
                        else
                        {
                            fail?.Invoke(evt);
                        }
                    }
                    catch (Exception e)
                    {
                        PrintExprsError(exprs, e);
                        fail?.Invoke(evt);
                    }
                });
        }

        /// <summary>
        /// 给定统计表达式，报告进度
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="paramExpr"></param>
        /// <param name="current"></param>
        /// <param name="action"></param>
        public void Progress<T, TValue>(IConditionExpressionCollection<T> exprs,
            int index,
            ICounter<TValue> current,
            Action<ICounter<TValue>, int, IDisposable> action)
                where T : IExpressionConfig
                where TValue : struct
        {
            var disposable = Disposable.Empty;
            disposable = observable
                .Where(evt =>
                {
                    try
                    {
                        LastEvent = evt;
                        var condition = exprs.ConditionExpressions.RunConditions(evt);
                        return condition;
                    }
                    catch (Exception e)
                    {
                        PrintExprsError(exprs.ConditionExpressions, e);
                        return false;
                    }
                })
                .Subscribe(evt =>
                {
                    try
                    {
                        foreach (var expr in exprs.ActionExpressions)
                        {
                            var cacheExpr = ExprUtility.CacheParams(expr);
                            var counter = cacheExpr.Bind<TEvent, ICounter<TValue>>("obj").Invoke(evt);
                            current.Add(counter);
                        }
                        action?.Invoke(current, index, disposable);
                        if (current.IsCompleted)
                            disposable.Dispose();
                    }
                    catch (Exception e)
                    {
                        PrintExprsError(exprs.ActionExpressions, e);
                    }
                });
        }

        public void PrintExprsError<T>(IEnumerable<IParamExpression<T>> exprs, Exception e) where T : IExpressionConfig
        {
            var sb = new StringBuilder();
            foreach (var expr in exprs) sb.Append($"| Param={expr.Params},Expr={expr.Expr.Expression.SyntaxTree.ToCSharpExpression()}");
            Debug.LogError($"Express Error in {GetType().FullName}, Detail={e}, Exprs={sb}");
        }
    }
}