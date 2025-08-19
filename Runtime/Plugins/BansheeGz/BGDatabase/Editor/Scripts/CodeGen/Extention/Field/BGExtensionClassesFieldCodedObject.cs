/*
<copyright file="BGExtensionClassesFieldCodedObject.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGExtensionClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldCodedObject) })]
    public class BGExtensionClassesFieldCodedObject : BGExtensionClassesField
    {
        public override void Init(BGField field, string name, BGExtensionClassesGenerator generator)
        {
            base.Init(field, name, generator);
            var fieldSo = (BGFieldCodedObject)field;

            if (string.IsNullOrEmpty(fieldSo.ObjectType)) return;


            Type = fieldSo.ObjectType;

            var fieldPropertyName = BGExtensionClassesFieldMeta.GetFieldPropertyName(name);

            Getter = b =>
            {
                b.AppendLine("return ($) $[Index];", Type, fieldPropertyName);
            };
        }

        public override object Clone() => new BGExtensionClassesFieldCodedObject();
    }
}