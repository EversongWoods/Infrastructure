/*
<copyright file="BGCalcTypeCodeLong.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Globalization;

namespace Origine.BGDatabase
{
    /// <summary>
    /// type code for long type
    /// </summary>
    public class BGCalcTypeCodeLong : BGCalcTypeCode<long>
    {
        public const byte Code = 28;

        /// <inheritdoc />
        public override bool SupportDefaultValue => true;

        /// <inheritdoc />
        public override byte TypeCode => Code;

        /// <inheritdoc />
        public override object DefaultValue => 0L;

        /// <inheritdoc />
        public override string Name => "long";

        /// <inheritdoc />
        public override void ValueToBytes(BGBinaryWriter writer, object value) => writer.AddLong((long)value);

        /// <inheritdoc />
        public override object ValueFromBytes(BGBinaryReader reader) => reader.ReadLong();

        /// <inheritdoc />
        public override string ValueToString(object value) => ((long)value).ToString(CultureInfo.InvariantCulture);

        /// <inheritdoc />
        public override object ValueFromString(string value)
        {
            if (string.IsNullOrEmpty(value)) return 0;
            return long.Parse(value, CultureInfo.InvariantCulture);
        }

        /// <inheritdoc />
        public override bool CanBeConvertedFrom(BGCalcTypeCode otherCode)
        {
            if (otherCode == null) return false;
            switch (otherCode.TypeCode)
            {
                case BGCalcTypeCodeInt.Code:
                case BGCalcTypeCodeFloat.Code:
                case BGCalcTypeCodeShort.Code:
                case BGCalcTypeCodeByte.Code:
                case BGCalcTypeCodeSByte.Code:
                case BGCalcTypeCodeUShort.Code:
                    return true;
            }

            return false;
        }

        /// <inheritdoc />
        public override object ConvertFrom(BGCalcTypeCode otherCode, object value)
        {
            if (otherCode == null) return value;
            switch (otherCode.TypeCode)
            {
                case BGCalcTypeCodeInt.Code: return (long)(int)value;
                case BGCalcTypeCodeFloat.Code: return (long)(float)value;
                case BGCalcTypeCodeByte.Code: return (long)(byte)value;
                case BGCalcTypeCodeShort.Code: return (long)(short)value;
                case BGCalcTypeCodeSByte.Code: return (long)(sbyte)value;
                case BGCalcTypeCodeUShort.Code: return (long)(ushort)value;
            }
            return value;
        }
    }
}