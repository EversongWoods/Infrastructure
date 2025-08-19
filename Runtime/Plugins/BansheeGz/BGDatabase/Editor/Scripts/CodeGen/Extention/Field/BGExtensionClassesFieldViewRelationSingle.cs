/*
<copyright file="BGExtensionClassesFieldViewRelationSingle.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGExtensionClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldViewRelationSingle) })]
    public class BGExtensionClassesFieldViewRelationSingle : BGExtensionClassesField
    {
        public override void Init(BGField field, string name, BGExtensionClassesGenerator generator)
        {
            base.Init(field, name, generator);
            var viewRelation = (BGFieldViewRelationSingle)field;
            Type = generator.Addon.GetMetaType(viewRelation.View.Name);

            var fieldPropertyName = BGExtensionClassesFieldMeta.GetFieldPropertyName(name);

            Getter = b => b.AppendLine("return ($) $[Index];", Type, fieldPropertyName);
            if (!generator.IsReadonly(field)) Setter = b => b.AppendLine("$[Index] = (BGEntity) value;", fieldPropertyName);
        }
        public override object Clone() => new BGExtensionClassesFieldViewRelationSingle();
    }
}