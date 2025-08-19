using Origine.BGDatabase;

using GameDevWare.Dynamic.Expressions;

namespace Origine
{
    public interface IExpressionConfig
    {
        public string Name => string.Empty;
        BGId Id { get; }
        UnboundExpression Expression { get; }
    }
}