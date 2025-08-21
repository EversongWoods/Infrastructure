/*
<copyright file="BGMonoBehaviorFieldCodedObject.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGMonoBehaviorClassesGenerator.FieldBuilderForExtensionAddon(FieldTypes = new[] { typeof(BGFieldCodedObject) })]
    [BGMonoBehaviorClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldCodedObject) })]
    public class BGMonoBehaviorFieldCodedObject : BGMonoBehaviorField
    {
        public override void Init(BGMonoBehaviorClassesGenerator generator, BGField field, bool assignMethods)
        {
            base.Init(generator, field, true);

            var fieldSo = (BGFieldCodedObject)field;

            if (string.IsNullOrEmpty(fieldSo.ObjectType)) return;

            Type = fieldSo.ObjectType;

            var fieldProperty = GetMetaFieldPropertyName(generator, field);
            Getter = b => b.AppendLine("return ($) $[Entity.Index];", Type, fieldProperty);
        }

        public override object Clone() => new BGMonoBehaviorFieldCodedObject();
    }
}