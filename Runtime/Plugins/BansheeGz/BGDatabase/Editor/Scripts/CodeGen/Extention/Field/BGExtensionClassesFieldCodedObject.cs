/*
<copyright file="BGExtensionClassesFieldCodedObject.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGExtensionClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldCodedObject) })]
    public class BGExtensionClassesFieldCodedObject : BGExtensionClassesField
    {
        public override void Init(BGField field, BGExtensionClassesGenerator generator)
        {
            base.Init(field, generator);
            var fieldSo = (BGFieldCodedObject)field;

            if (string.IsNullOrEmpty(fieldSo.ObjectType)) return;


            Type = fieldSo.ObjectType;

            var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldName(generator.GetFieldName(field), generator.Addon.InitializationStrategy);

            Getter = b =>
            {
                generator.CheckForDelete(b);
                b.AppendLine("return ($) $[Index];", Type, fieldPropertyName);
            };
        }

        public override object Clone() => new BGExtensionClassesFieldCodedObject();
    }
}