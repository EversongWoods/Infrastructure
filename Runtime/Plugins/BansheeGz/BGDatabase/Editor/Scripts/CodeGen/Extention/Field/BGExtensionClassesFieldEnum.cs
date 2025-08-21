/*
<copyright file="BGExtensionClassesFieldEnum.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    [BGExtensionClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldEnum), typeof(BGFieldEnumByte), typeof(BGFieldEnumShort) })]
    public class BGExtensionClassesFieldEnum : BGExtensionClassesField, BGExtensionClassesField.CustomFieldTypeProvider
    {
        private BGFieldEnumI enumField;

        public override void Init(BGField field, BGExtensionClassesGenerator generator)
        {
            base.Init(field, generator);
            enumField = (BGFieldEnumI)field;

            Type = GetFieldType();

            var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldName(generator.GetFieldName(field), generator.Addon.InitializationStrategy);
            var handler = BGExtensionClassesOptimizationFactory.GetFieldOptimization(generator.Addon, field);
            
            Getter = b =>
            {
                generator.CheckForDelete(b);
                if (handler != null) handler.GetterMethod(b);
                else b.AppendLine("return ($) $.GetStoredValue(Index);", Type, fieldPropertyName);
            };
            if (!generator.IsReadonly(field))
                Setter = b =>
                {
                    generator.CheckForDelete(b);
                    if (handler != null) handler.SetterMethod(b);
                    else b.AppendLine("$.SetStoredValue(Index, ($) value);", fieldPropertyName, enumField.UnderlyingType);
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