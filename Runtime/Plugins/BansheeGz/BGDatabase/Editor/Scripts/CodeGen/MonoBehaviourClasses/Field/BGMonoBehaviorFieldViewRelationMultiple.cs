/*
<copyright file="BGMonoBehaviorFieldViewRelationMultiple.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGMonoBehaviorClassesGenerator.FieldBuilderForExtensionAddon(FieldTypes = new[] { typeof(BGFieldViewRelationMultiple) })]
    public class BGMonoBehaviorFieldViewRelationMultiple : BGMonoBehaviorField
    {
        public override void Init(BGMonoBehaviorClassesGenerator generator, BGField field, bool assignMethods)
        {
            base.Init(generator, field, false);
            var relation = (BGFieldViewRelationMultiple)field;

            var metaClass = generator.CodeGenAddon.GetMetaTypeWithPackage(relation.View.Name);
            Type = BGCodeGenClass.GenericList(metaClass);
            
            //try optimizations
            TryOptimization(generator, field);

            //default
            var fieldProperty = GetMetaFieldPropertyName(generator, field);
            if (Getter == null) Getter = b => BGExtensionClassesFieldViewRelationMultiple.ConvertToList(b, fieldProperty, metaClass, "Entity.Index");
            if (Setter == null && !generator.IsReadonly(field)) Setter = b => BGExtensionClassesFieldViewRelationMultiple.ConvertFromList(b, metaClass, fieldProperty, "Entity.Index");
        }
        
        public override object Clone() => new BGMonoBehaviorFieldViewRelationMultiple();
    }
}