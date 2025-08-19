/*
<copyright file="BGExtensionClassesFieldEnum.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    [BGExtensionClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldEnum), typeof(BGFieldEnumByte), typeof(BGFieldEnumShort) })]
    public class BGExtensionClassesFieldEnum : BGExtensionClassesField, BGExtensionClassesField.CustomFieldTypeProvider
    {
        private BGFieldEnumI enumField;

        public override void Init(BGField field, string name, BGExtensionClassesGenerator generator)
        {
            base.Init(field, name, generator);
            enumField = (BGFieldEnumI)field;

            Type = GetFieldType();

            var fieldPropertyName = BGExtensionClassesFieldMeta.GetFieldPropertyName(name);

            Getter = b =>
            {
                b.AppendLine("return ($) $[Index];", Type, fieldPropertyName);
            };
            if (!generator.IsReadonly(field))
                Setter = b =>
                {
                    b.AppendLine("$[Index] = value;", fieldPropertyName);
                };
        }

        public string GetFieldType() => GetEnumTypeName(enumField.EnumType);

        public override object Clone() => new BGExtensionClassesFieldEnum();

        public static string GetEnumTypeName(Type type)
        {
            if (type == null) throw new BGException("Provided type is null!");
            if (!type.IsEnum) throw new BGException("Type $ is not enum!", type.FullName);
            return BGCodeGeneratorA.GetTypeName(type);
        }
    }
}