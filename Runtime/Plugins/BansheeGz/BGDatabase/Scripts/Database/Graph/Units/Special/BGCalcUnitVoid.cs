/*
<copyright file="BGCalcUnitVoid.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// void unit
    /// </summary>
    [BGCalcUnitDefinition("Special/void", true)]
    public class BGCalcUnitVoid : BGCalcUnit
    {
        public const int Code = 123;

        public override ushort TypeCode => Code;

        public override string Title => "VOID (I do not exist)";

        public override void Definition()
        {
        }
    }
}