/*
<copyright file="BGCalcUnitLongParse.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Globalization;

namespace Origine.BGDatabase
{
    /// <summary>
    /// long PARSE function unit
    /// </summary>
    [BGCalcUnitDefinition("By type/long/Long parse")]
    public class BGCalcUnitLongParse : BGCalcUnit
    {
        public const int Code = 156;

        private BGCalcValueInput a;

        /// <inheritdoc />        
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        public override void Definition()
        {
            a = ValueInput(BGCalcTypeCodeRegistry.String, "A", "a");
            ValueOutput(BGCalcTypeCodeRegistry.Long, "Parse(A)", "r", flow => long.Parse(flow.GetValue<string>(a), CultureInfo.InvariantCulture));
        }
    }
}