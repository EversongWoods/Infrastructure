/*
<copyright file="BGMonoBehaviorFieldEnum.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGMonoBehaviorClassesGenerator.FieldBuilderForExtensionAddon(FieldTypes = new[] { typeof(BGFieldEnum), typeof(BGFieldEnumByte), typeof(BGFieldEnumShort) })]
    [BGMonoBehaviorClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldEnum), typeof(BGFieldEnumByte), typeof(BGFieldEnumShort) })]
    public class BGMonoBehaviorFieldEnum : BGMonoBehaviorField
    {
        public override void Init(BGMonoBehaviorClassesGenerator generator, BGField field)
        {
            base.Init(generator, field);

            var enumField = (BGFieldEnumI)field;

            Type = BGExtensionClassesFieldEnum.GetEnumTypeName(enumField.EnumType);

            var fieldProperty = GetMetaFieldPropertyName(generator, field);
            Getter = b => b.AppendLine("return ($) $[Entity.Index];", Type, fieldProperty);
            if (!generator.IsReadonly(field)) Setter = b => b.AppendLine("$[Entity.Index] = value;", fieldProperty); 
        }

        public override object Clone() => new BGMonoBehaviorFieldEnum();
    }
}