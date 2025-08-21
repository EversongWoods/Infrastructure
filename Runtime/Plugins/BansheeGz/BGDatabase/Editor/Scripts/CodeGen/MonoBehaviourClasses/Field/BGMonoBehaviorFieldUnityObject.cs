/*
<copyright file="BGMonoBehaviorFieldUnityObject.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGMonoBehaviorClassesGenerator.FieldBuilderForExtensionAddon(FieldTypes = new[] { typeof(BGFieldUnityObject) })]
    [BGMonoBehaviorClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldUnityObject) })]
    public class BGMonoBehaviorFieldUnityObject : BGMonoBehaviorField
    {
        public override void Init(BGMonoBehaviorClassesGenerator generator, BGField field, bool assignMethods)
        {
            base.Init(generator, field, true);

            var fieldSo = (BGFieldUnityObject)field;

            if (fieldSo.AssetType == null) return;

            Type = BGCodeGeneratorA.GetTypeName(fieldSo.AssetType);

            var fieldProperty = GetMetaFieldPropertyName(generator, field);
            Getter = b => b.AppendLine("return ($) $[Entity.Index];", Type, fieldProperty);
        }

        public override object Clone() => new BGMonoBehaviorFieldUnityObject();
    }
}