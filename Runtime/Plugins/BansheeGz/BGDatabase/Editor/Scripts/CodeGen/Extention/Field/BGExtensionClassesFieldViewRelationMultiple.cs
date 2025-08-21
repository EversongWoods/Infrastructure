/*
<copyright file="BGExtensionClassesFieldViewRelationMultiple.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


namespace Origine.BGDatabase.Editor
{
    [BGExtensionClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldViewRelationMultiple) })]
    public class BGExtensionClassesFieldViewRelationMultiple : BGExtensionClassesField
    {
        public override void Init(BGField field, BGExtensionClassesGenerator generator)
        {
            base.Init(field, generator);
            var viewRelation = (BGFieldViewRelationMultiple)field;
            
            var metaType = generator.Addon.GetMetaType(viewRelation.View.Name);
            Type = BGCodeGenClass.GenericList(metaType);
            
            var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldName(generator.GetFieldName(field), generator.Addon.InitializationStrategy);
            Getter = b =>
            {
                generator.CheckForDelete(b);
                ConvertToList(b, fieldPropertyName, metaType, "Index");
            };
            if (!generator.IsReadonly(field)) Setter = b =>
            {
                generator.CheckForDelete(b);
                ConvertFromList(b, metaType, fieldPropertyName, "Index");
            };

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
            b.AppendLine("return BGCodeGenUtils.MultipleViewRelationGet<$>($, $);", metaClass, fieldPropertyName, index);
        }
    }
}