/*
<copyright file="BGExtensionClassesFieldUnityObjectList.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGExtensionClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldUnityObjectList) })]
    public class BGExtensionClassesFieldUnityObjectList : BGExtensionClassesField
    {
        public override void Init(BGField field, BGExtensionClassesGenerator generator)
        {
            base.Init(field, generator);
            var fieldUnityObject = (BGFieldUnityObjectList)field;

            if (fieldUnityObject.AssetType == null) return;

            var itemType = BGCodeGeneratorA.GetTypeName(fieldUnityObject.AssetType);
            Type = BGCodeGenClass.GenericList(itemType);

            var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldName(generator.GetFieldName(field), generator.Addon.InitializationStrategy);

            Getter = b =>
            {
                generator.CheckForDelete(b);
                b.AppendLine("return BGCodeGenUtils.CastList<$>($[Index]);", itemType, fieldPropertyName);
            };
        }

        public override object Clone() => new BGExtensionClassesFieldUnityObjectList();
    }
}