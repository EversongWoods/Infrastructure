/*
<copyright file="BGCalcUnitLongA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// abstract long based unit with result of type T
    /// </summary>
    public abstract class BGCalcUnitLongA<T> : BGCalcUnit
    {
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
            ValueOutput(OutputCode, OutputLabel, "r", flow => Operation(flow.GetValue<long>(a)));
        }

        /// <summary>
        /// function method to receive result value
        /// </summary>
        protected abstract T Operation(long a);
    }

    /// <summary>
    /// abstract long based unit with result of type long
    /// </summary>
    public abstract class BGCalcUnitLongALong : BGCalcUnitLongA<long>
    {
        /// <inheritdoc />
        protected override BGCalcTypeCode<long> OutputCode => BGCalcTypeCodeRegistry.Long;
    }
}