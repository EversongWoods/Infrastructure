/*
<copyright file="BGExtensionClassesFieldUnityObject.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGExtensionClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldUnityObject) })]
    public class BGExtensionClassesFieldUnityObject : BGExtensionClassesField
    {
        public override void Init(BGField field, BGExtensionClassesGenerator generator)
        {
            base.Init(field, generator);
            var fieldUnityObject = (BGFieldUnityObject)field;

            if (fieldUnityObject.AssetType == null) return;


            Type = BGCodeGeneratorA.GetTypeName(fieldUnityObject.AssetType);

            var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldName(generator.GetFieldName(field), generator.Addon.InitializationStrategy);

            Getter = b =>
            {
                generator.CheckForDelete(b);
                b.AppendLine("return ($) $[Index];", Type, fieldPropertyName);
            };
        }

        public override object Clone()
        {
            return new BGExtensionClassesFieldUnityObject();
        }
    }
}