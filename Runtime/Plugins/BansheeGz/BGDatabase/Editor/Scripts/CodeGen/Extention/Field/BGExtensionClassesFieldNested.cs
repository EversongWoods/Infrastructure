/*
<copyright file="BGExtensionClassesFieldNested.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGExtensionClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldNested) })]
    public class BGExtensionClassesFieldNested : BGExtensionClassesField
    {
        public override void Init(BGField field, BGExtensionClassesGenerator generator)
        {
            base.Init(field, generator);
            var nested = (BGFieldNested)field;
            var targetType = generator.GetMetaClass(nested.NestedMeta);
            Getter = b =>
            {
                generator.CheckForDelete(b);
                b.AppendLine("return BGCodeGenUtils.GetNested<$>($, Index);", targetType,
                    BGExtensionClassesFieldProperty.GetFieldName(generator.GetFieldName(field), generator.Addon.InitializationStrategy));
            };
            Type = BGCodeGenClass.GenericList(targetType);
        }

        public override object Clone() => new BGExtensionClassesFieldNested();
    }
}