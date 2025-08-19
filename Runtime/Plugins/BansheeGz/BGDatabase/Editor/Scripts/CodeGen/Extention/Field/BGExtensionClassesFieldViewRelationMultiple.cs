/*
<copyright file="BGExtensionClassesFieldViewRelationMultiple.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/


namespace Origine.BGDatabase.Editor
{
    [BGExtensionClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldViewRelationMultiple) })]
    public class BGExtensionClassesFieldViewRelationMultiple : BGExtensionClassesField
    {
        public override void Init(BGField field, string name, BGExtensionClassesGenerator generator)
        {
            base.Init(field, name, generator);
            var viewRelation = (BGFieldViewRelationMultiple)field;
            
            var metaType = generator.Addon.GetMetaType(viewRelation.View.Name);
            Type = BGCodeGenClass.GenericList(metaType);
            
            var fieldPropertyName = BGExtensionClassesFieldMeta.GetFieldPropertyName(name);
            Getter = b => ConvertToList(b, fieldPropertyName, metaType, "Index");
            if (!generator.IsReadonly(field)) Setter = b => ConvertFromList(b, metaType, fieldPropertyName, "Index");

        }
        public override object Clone() => new BGExtensionClassesFieldViewRelationMultiple();
        
        //setter
        public static void ConvertFromList(BGCodeGenBuilder.BuilderI b, string metaClass, string fieldPropertyName, string index)
        {
            b.AppendLine("BGCodeGenUtils.MultipleViewRelationSet<$>($, $, value);", metaClass, fieldPropertyName, index);
        }

        //getter
        public static void ConvertToList(BGCodeGenBuilder.BuilderI b, string fieldPropertyName, string metaClass, string index)
        {
            b.AppendLine("BGCodeGenUtils.MultipleViewRelationGet<$>($, $);", metaClass, fieldPropertyName, index);
        }
    }
}