/*
<copyright file="BGMonoBehaviorFieldRelationMultiple.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGMonoBehaviorClassesGenerator.FieldBuilderForExtensionAddon(FieldTypes = new[] { typeof(BGFieldRelationMultipleContract) })]
    public class BGMonoBehaviorFieldRelationMultiple : BGMonoBehaviorField
    {
        public override void Init(BGMonoBehaviorClassesGenerator generator, BGField field, bool assignMethods)
        {
            base.Init(generator, field, false);

            var relation = (BGFieldRelationMultipleContract)field;

            var codeGenAddon = generator.CodeGenAddon;
            var metaClass = codeGenAddon.GetMetaTypeWithPackage(relation.To.Name);

            Type = BGCodeGenClass.GenericList(metaClass);

            //try optimizations
            TryOptimization(generator, field);

            //default
            var fieldProperty = GetMetaFieldPropertyName(generator, field);
            if (Getter == null) Getter = b => b.AppendLine("BGCodeGenUtils.MultipleRelationGet<$>($, Entity.Index);", metaClass, fieldProperty);
            if (Setter == null && !generator.IsReadonly(field)) Setter = b => b.AppendLine("BGCodeGenUtils.MultipleRelationSet<$>($, Entity.Index, value);", metaClass, fieldProperty);
        }

        public override object Clone() => new BGMonoBehaviorFieldRelationMultiple();
    }
}