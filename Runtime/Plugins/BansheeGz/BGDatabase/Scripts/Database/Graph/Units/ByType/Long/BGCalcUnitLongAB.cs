/*
<copyright file="BGCalcUnitLongAB.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// abstract unit with two long input parameters and result of type T
    /// </summary>
    public abstract class BGCalcUnitLongAB<T> : BGCalcUnit
    {
        private BGCalcValueInput b;
        private BGCalcValueInput a;

        /// <summary>
        /// output type code
        /// </summary>
        protected abstract BGCalcTypeCode<T> OutputCode { get; }
        
        /// <summary>
        /// output label
        /// </summary>
        protected abstract string OutputLabel { get; }

        /// <inheritdoc />
        public override void Definition()
        {
            a = ValueInput(BGCalcTypeCodeRegistry.Long, "A", "a");
            b = ValueInput(BGCalcTypeCodeRegistry.Long, "B", "b");
            ValueOutput(OutputCode, OutputLabel, "r", flow => Operation(flow.GetValue<long>(a), flow.GetValue<long>(b)));
        }

        /// <summary>
        /// function method to receive result value
        /// </summary>
        protected abstract T Operation(long a, long b);
    }

    /// <summary>
    /// abstract unit with two long input parameters and result of type long
    /// </summary>
    public abstract class BGCalcUnitLongABLong : BGCalcUnitLongAB<long>
    {
        /// <inheritdoc />
        protected override BGCalcTypeCode<long> OutputCode => BGCalcTypeCodeRegistry.Long;
    }

    /// <summary>
    /// abstract unit with two long input parameters and result of type bool
    /// </summary>
    public abstract class BGCalcUnitLongABBool : BGCalcUnitLongAB<bool>
    {
        /// <inheritdoc />
        protected override BGCalcTypeCode<bool> OutputCode => BGCalcTypeCodeRegistry.Bool;
    }
}