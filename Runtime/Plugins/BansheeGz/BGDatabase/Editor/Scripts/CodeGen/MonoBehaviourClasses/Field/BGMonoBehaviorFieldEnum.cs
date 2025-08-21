/*
<copyright file="BGMonoBehaviorFieldEnum.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGMonoBehaviorClassesGenerator.FieldBuilderForExtensionAddon(FieldTypes = new[] { typeof(BGFieldEnum), typeof(BGFieldEnumByte), typeof(BGFieldEnumShort) })]
    [BGMonoBehaviorClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldEnum), typeof(BGFieldEnumByte), typeof(BGFieldEnumShort) })]
    public class BGMonoBehaviorFieldEnum : BGMonoBehaviorField
    {
        public override void Init(BGMonoBehaviorClassesGenerator generator, BGField field, bool assignMethods)
        {
            base.Init(generator, field, false);

            var enumField = (BGFieldEnumI)field;

            Type = BGExtensionClassesFieldEnum.GetEnumTypeName(enumField.EnumType);

            //try optimizations
            TryOptimization(generator, field);

            //default
            var fieldProperty = GetMetaFieldPropertyName(generator, field);
            if (Getter == null) Getter = b => b.AppendLine("return ($) $.GetStoredValue(Entity.Index);", Type, fieldProperty);
            if (Setter == null && !generator.IsReadonly(field)) Setter = b => b.AppendLine("$.SetStoredValue(Entity.Index, ($) value);", fieldProperty, enumField.UnderlyingType);
        }

        public override object Clone() => new BGMonoBehaviorFieldEnum();
    }
}