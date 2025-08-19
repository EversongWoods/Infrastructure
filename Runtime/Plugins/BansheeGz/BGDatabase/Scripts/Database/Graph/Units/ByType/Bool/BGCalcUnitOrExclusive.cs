/*
<copyright file="BGCalcUnitOrExclusive.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// OR EXCLUSIVE bool unit
    /// </summary>
    [BGCalcUnitDefinition("By type/bool/Or exclusive")]
    public class BGCalcUnitOrExclusive : BGCalcUnit
    {
        private BGCalcValueInput a;
        private BGCalcValueInput b;
        public const int Code = 4;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        public override void Definition()
        {
            a = ValueInput(BGCalcTypeCodeRegistry.Bool, "A", "a");
            b = ValueInput(BGCalcTypeCodeRegistry.Bool, "B", "b");
            ValueOutput(BGCalcTypeCodeRegistry.Bool, "A ^ B", "r", Operation);
        }

        private bool Operation(BGCalcFlowI flow) => flow.GetValue<bool>(a) ^ flow.GetValue<bool>(b);
    }
}