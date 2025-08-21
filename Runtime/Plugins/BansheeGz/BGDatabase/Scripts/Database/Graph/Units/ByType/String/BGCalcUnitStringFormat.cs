/*
<copyright file="BGCalcUnitStringFormat.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Text;

namespace Origine.BGDatabase
{
    /// <summary>
    /// format strings with arguments
    /// </summary>
    [BGCalcUnitDefinition("By type/string/String format")]
    public class BGCalcUnitStringFormat : BGCalcUnitWithInPortsCount
    {
        public const int Code = 145;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        private BGCalcValueInput a;
        protected override BGCalcTypeCode InPortType => BGCalcTypeCodeRegistry.Object;
        protected override BGCalcValueOutput CreateOutputPort() => ValueOutput(BGCalcTypeCodeRegistry.String, "result", "r", CreateString);

        public override void Definition()
        {
            a = ValueInput(BGCalcTypeCodeRegistry.String, "format", "a");
            base.Definition();
        }

        private string CreateString(BGCalcFlowI flow)
        {
            var count = Count;
            var args = new object[count];
            for (var i = 0; i < count; i++) args[i] = flow.GetValue(inputs[i]);

            var format = flow.GetValue<string>(a);
            return string.Format(format, args);
        }
    }
}