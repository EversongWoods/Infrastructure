/*
<copyright file="BGCalcTypeCodeColor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    public class BGCalcTypeCodeColor : BGCalcTypeCode<Color>
    {
        public const byte Code = 27;
    
        /// <inheritdoc />
        public override bool SupportDefaultValue => true;
        
        /// <inheritdoc />
        public override byte TypeCode => Code;
        
        /// <inheritdoc />
        public override object DefaultValue => Color.clear;

        /// <inheritdoc />
        public override string Name => "color";

        /// <inheritdoc />
        public override void ValueToBytes(BGBinaryWriter writer, object value)
        {
            var vector = (Color)value;
            writer.AddFloat(vector.r);
            writer.AddFloat(vector.g);
            writer.AddFloat(vector.b);
            writer.AddFloat(vector.a);
        }

        /// <inheritdoc />
        public override object ValueFromBytes(BGBinaryReader reader) => new Color(reader.ReadFloat(), reader.ReadFloat(), reader.ReadFloat(), reader.ReadFloat());

        /// <inheritdoc />
        public override string ValueToString(object value) => BGFieldColor.ValueToString((Color)value);

        /// <inheritdoc />
        public override object ValueFromString(string value) => BGFieldColor.ValueFromString(value);
    }
}