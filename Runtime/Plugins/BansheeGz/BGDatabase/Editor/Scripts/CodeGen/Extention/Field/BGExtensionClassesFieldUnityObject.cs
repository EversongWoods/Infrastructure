/*
<copyright file="BGExtensionClassesFieldUnityObject.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGExtensionClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldUnityObject) })]
    public class BGExtensionClassesFieldUnityObject : BGExtensionClassesField
    {
        public override void Init(BGField field, string name, BGExtensionClassesGenerator generator)
        {
            base.Init(field, name, generator);
            var fieldUnityObject = (BGFieldUnityObject)field;

            if (fieldUnityObject.AssetType == null) return;


            Type = BGCodeGeneratorA.GetTypeName(fieldUnityObject.AssetType);

            var fieldPropertyName = BGExtensionClassesFieldMeta.GetFieldPropertyName(name);

            Getter = b =>
            {
                b.AppendLine("return ($) $[Index];", Type, fieldPropertyName);
            };
        }

        public override object Clone()
        {
            return new BGExtensionClassesFieldUnityObject();
        }
    }
}