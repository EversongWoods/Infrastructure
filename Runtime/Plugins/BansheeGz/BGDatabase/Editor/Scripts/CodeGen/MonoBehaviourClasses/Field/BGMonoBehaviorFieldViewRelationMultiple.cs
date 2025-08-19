/*
<copyright file="BGMonoBehaviorFieldViewRelationMultiple.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGMonoBehaviorClassesGenerator.FieldBuilderForExtensionAddon(FieldTypes = new[] { typeof(BGFieldViewRelationMultiple) })]
    public class BGMonoBehaviorFieldViewRelationMultiple : BGMonoBehaviorField
    {
        public override void Init(BGMonoBehaviorClassesGenerator generator, BGField field)
        {
            base.Init(generator, field);
            var relation = (BGFieldViewRelationMultiple)field;

            var codeGenAddon = BGRepo.I.Addons.Get<BGAddonCodeGen>();
            var metaClass = codeGenAddon.GetMetaTypeWithPackage(relation.View.Name);
            Type = BGCodeGenClass.GenericList(metaClass);


            var fieldProperty = GetMetaFieldPropertyName(generator, field);
            Getter = b => BGExtensionClassesFieldViewRelationMultiple.ConvertToList(b, fieldProperty, metaClass, "Entity.Index");
            if (!generator.IsReadonly(field)) Setter = b => BGExtensionClassesFieldViewRelationMultiple.ConvertFromList(b, metaClass, fieldProperty, "Entity.Index");
        }
        
        public override object Clone() => new BGMonoBehaviorFieldViewRelationMultiple();
    }
}