/*
<copyright file="BGMonoBehaviorFieldEnumList.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


namespace Origine.BGDatabase.Editor
{
    [BGMonoBehaviorClassesGenerator.FieldBuilderForExtensionAddon(FieldTypes = new[] { typeof(BGFieldEnumList) })]
    [BGMonoBehaviorClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldEnumList) })]
    public class BGMonoBehaviorFieldEnumList : BGMonoBehaviorField
    {
        public override void Init(BGMonoBehaviorClassesGenerator generator, BGField field, bool assignMethods)
        {
            base.Init(generator, field, false);

            var enumField = (BGFieldEnumList)field;

            var enumTypeName = BGExtensionClassesFieldEnum.GetEnumTypeName(enumField.EnumType);
            Type = BGCodeGeneratorA.GetListClass(enumTypeName);

            var fieldProperty = GetMetaFieldPropertyName(generator, field);
            Getter = b => BGExtensionClassesFieldEnumList.BuildGetter(b, enumTypeName, fieldProperty, "Entity.Index");
            if (!generator.IsReadonly(field)) Setter = b => BGExtensionClassesFieldEnumList.BuildSetter(b, enumTypeName, fieldProperty, "Entity.Index"); 
        }

        public override object Clone() => new BGMonoBehaviorFieldEnumList();
    }
}