/*
<copyright file="BGExtensionClassesFieldRelationSingle.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGExtensionClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldRelationSingle) })]
    public class BGExtensionClassesFieldRelationSingle : BGExtensionClassesField, BGExtensionClassesField.CustomFieldTypeProvider
    {
        private BGFieldRelationSingle relation;
        private BGExtensionClassesGenerator generator;

        public override void Init(BGField field, string name, BGExtensionClassesGenerator generator)
        {
            base.Init(field, name, generator);
            this.generator = generator;
            relation = (BGFieldRelationSingle)field;

            Type = generator.GetMetaClass(relation.To);

            var fieldPropertyName = BGExtensionClassesFieldMeta.GetFieldPropertyName(name);

            Getter = b =>
            {
                b.AppendLine("return ($) $[Index];", Type, fieldPropertyName);
            };
            if (!generator.IsReadonly(field))
                Setter = b =>
                {
                    b.AppendLine("$[Index] = value;", fieldPropertyName);
                };
        }

        public string GetFieldType() => generator.GetMetaClass(relation.To);

        public override object Clone() => new BGExtensionClassesFieldRelationSingle();
    }
}