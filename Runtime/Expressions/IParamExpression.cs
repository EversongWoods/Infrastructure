
using System.Collections.Generic;

namespace Origine
{
    /// <summary>
    /// 参数化的表达式
    /// </summary>
    /// <typeparam name="TConfig"></typeparam>
    public interface IParamExpression<out TConfig>
        where TConfig : IExpressionConfig
    {
        public string Key => Params + Expr.GetHashCode();

        string Params { get; }
        float Delay => 0f;
        TConfig Expr { get; }
    }

    /// <summary>
    /// 条件参数化表达式
    /// </summary>
    /// <typeparam name="TConfig"></typeparam>
    public interface IConditionExpression<out TConfig> : IParamExpression<TConfig>
        where TConfig : IExpressionConfig
    {
        bool NOT => false;
    }

    /// <summary>
    /// 根据执行条件来执行的参数化表达式
    /// </summary>
    /// <typeparam name="TConfig"></typeparam>
    public interface IConditionExpressionCollection<out TConfig>
        where TConfig : IExpressionConfig
    {
        IEnumerable<IConditionExpression<TConfig>> ConditionExpressions { get; }
        IEnumerable<IParamExpression<TConfig>> ActionExpressions { get; }
    }
}