using GameDevWare.Dynamic.Expressions;
using GameDevWare.Dynamic.Expressions.CSharp;

using Origine;
using Origine.BGDatabase;

using System;

using UnityEngine;

namespace Kite
{
    [BGCalcUnitDefinition("表达式/对象转参数")]
    public class ExpressionObjectToParamsUnit : BGCalcUnit
    {
        private BGCalcValueInput a;

        public override void Definition()
        {
            a = ValueInput<object>("对象", "a");
            var output = ValueOutput("参数输出", "d", flow =>
            {
                var obj = flow.GetValue<object>(a);
                if (obj is bool b)
                    return b.ToString().ToLower();
                else if (obj is Vector2 v2)
                    return $"new Vector2({v2.x}f,{v2.y}f)";
                else if (obj is Vector3 v3)
                    return $"new Vector3({v3.x}f,{v3.y}f,{v3.z}f)";
                else if (obj is Color color)
                    return $"new Color({color.r}f,{color.g}f,{color.b}f,{color.a}f)";
                else if (obj is BGId bgid)
                    return $"new BGId(\"{bgid}\")";
                else if (obj is Guid guid)
                    return $"new Guid(\"{guid}\")";
                else if (obj is UnboundExpression expr)
                    return expr.SyntaxTree.Format();
                else if (obj is Enum e)
                    return $"{e.GetType().Name}.{Enum.GetName(e.GetType(), e)}";
                else if (obj is string str)
                    return $"\"{str}\"";
                return obj.ToString();
            });
        }
    }
}
