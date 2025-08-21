/*
<copyright file="BGCalcTypeCodeDateTime.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Globalization;

namespace Origine.BGDatabase
{
    /// <summary>
    /// type code for DateTime type
    /// </summary>
    public class BGCalcTypeCodeDateTime : BGCalcTypeCode<DateTime>
    {
        public const byte Code = 29;

        /// <inheritdoc />
        public override bool SupportDefaultValue => false;

        /// <inheritdoc />
        public override byte TypeCode => Code;

        /// <inheritdoc />
        public override object DefaultValue => throw new NotImplementedException();

        /// <inheritdoc />
        public override string Name => "dateTime";

        /// <inheritdoc />
        public override void ValueToBytes(BGBinaryWriter writer, object value) => writer.AddLong(((DateTime)value).ToBinary());

        /// <inheritdoc />
        public override object ValueFromBytes(BGBinaryReader reader) => DateTime.FromBinary(reader.ReadLong());

        /// <inheritdoc />
        public override string ValueToString(object value) => BGFieldDateTime.ValueToString((DateTime)value);

        /// <inheritdoc />
        public override object ValueFromString(string value) => BGFieldDateTime.ValueFromString(value);
    }
}