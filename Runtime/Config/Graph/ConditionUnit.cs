using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Origine.BGDatabase;
using GameDevWare.Dynamic.Expressions;
using Origine;

namespace Kite
{
    [BGCalcUnitDefinition("表达式/条件表达式")]
    public class ConditionUnit : BGCalcUnit
    {
        private BGCalcValueInput a;
        private BGCalcValueInput b;

        public override void Definition()
        {
            a = ValueInput<string>("参数", "a");
            b = ValueInput<UnboundExpression>("表达式", "b");
            ValueOutput("条件表达式", "d", GetValue);
        }

        private bool GetValue(BGCalcFlowI flow)
        {
            var param = $"SetParam({flow.GetValue<string>(a)})";
            var expr = flow.GetValue<UnboundExpression>(b);
            return true;
        }
    }
}
