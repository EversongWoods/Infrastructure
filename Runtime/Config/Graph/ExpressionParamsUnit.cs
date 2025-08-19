using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Origine.BGDatabase;
using GameDevWare.Dynamic.Expressions;
using Origine;

namespace Kite
{
    [BGCalcUnitDefinition("表达式/两个参数")]
    public class ExpressionParamsUnitTwo : BGCalcUnit
    {
        private BGCalcValueInput a;
        private BGCalcValueInput b;

        public override void Definition()
        {
            a = ValueInput<string>("参数", "a");
            b = ValueInput<string>("参数", "b");
            ValueOutput("参数输出", "d", flow => $"{flow.GetValue<string>(a)}`" +
                $"{flow.GetValue<string>(b) ?? string.Empty}");
        }
    }

    [BGCalcUnitDefinition("表达式/三个参数")]
    public class ExpressionParamsUnitThree : BGCalcUnit
    {
        private BGCalcValueInput a;
        private BGCalcValueInput b;
        private BGCalcValueInput c;

        public override void Definition()
        {
            a = ValueInput<string>("参数", "a");
            b = ValueInput<string>("参数", "b");
            c = ValueInput<string>("参数", "c");
            ValueOutput("参数输出", "d", flow => $"{flow.GetValue<string>(a)}`" +
                $"{flow.GetValue<string>(b) ?? string.Empty}`" +
                $"{flow.GetValue<string>(c) ?? string.Empty}");
        }
    }

}
