/*
<copyright file="BGExtensionClassesFieldRelationMultiple.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGExtensionClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldRelationMultipleContract) })]
    public partial class BGExtensionClassesFieldRelationMultiple : BGExtensionClassesField
    {
        public override void Init(BGField field, BGExtensionClassesGenerator generator)
        {
            base.Init(field, generator);
            var relation = (BGFieldRelationMultipleContract)field;

            var metaClass = generator.GetMetaClass(relation.To);

            Type = BGCodeGenClass.GenericList(metaClass);

            var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldName(generator.GetFieldName(field), generator.Addon.InitializationStrategy);
            var handler = BGExtensionClassesOptimizationFactory.GetFieldOptimization(generator.Addon, field);
            
            Getter = b =>
            {
                generator.CheckForDelete(b);
                if (handler != null) handler.GetterMethod(b);
                else
                {
                    b.Append("return ");
                    ConvertToList(b, fieldPropertyName, metaClass);
                }
            };
            if (!generator.IsReadonly(field))
            {
                if (handler != null) Setter = b =>
                {
                    generator.CheckForDelete(b);
                    handler.SetterMethod(b);
                };
                else Setter = b =>
                {
                    generator.CheckForDelete(b);
                    ConvertFromList(b, metaClass, fieldPropertyName);
                };
            }
        }

        //setter
        public static void ConvertFromList(BGCodeGenBuilder.BuilderI b, string metaClass, string fieldPropertyName) => 
            b.AppendLine("BGCodeGenUtils.MultipleRelationSet<$>($, Index, value);", metaClass, fieldPropertyName);

        //getter
        public static void ConvertToList(BGCodeGenBuilder.BuilderI b, string fieldPropertyName, string metaClass) => 
            b.AppendLine("BGCodeGenUtils.MultipleRelationGet<$>($, Index);", metaClass, fieldPropertyName);

        public override object Clone() => new BGExtensionClassesFieldRelationMultiple();

        public override void OnBuild(BGField field, BGExtensionClassesMeta clazz, BGExtensionClassesGenerator generator)
        {
            var relation = (BGFieldRelationMultipleContract)field;
            var metaClass = generator.GetMetaClass(relation.To);
            var propertyName = generator.GetFieldName(field);
            var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldName(propertyName, generator.Addon.InitializationStrategy);

            clazz.Add(new BGCodeGenClass.Method(propertyName + "_Add", "void", b =>
            {
                if (generator.Addon.IsUsingCustomStorage && generator.Addon.CacheManyRelationValues)
                {
                    BGExtensionClassesOptimizationRelationMultiple.InitNames(generator.Addon, relation, out var storage, out var dirty, out var value);
                    b.AppendLine("$.Add(this, ref $, related);", fieldPropertyName, storage);
                    b.AppendLine("if (!$ && $.Count == $.Count + 1) $.Add(related);", dirty, storage, value, value);
                    b.AppendLine("else $ = true;", dirty);
                }
                else b.AppendLine("BGCodeGenUtils.MultipleRelationAdd($, Index, related);", fieldPropertyName);

            }, new BGCodeGenClass.MethodArg("related", metaClass)));
 
            clazz.Add(new BGCodeGenClass.Method(propertyName + "_Remove", "void", b =>
            {
                if (generator.Addon.IsUsingCustomStorage && generator.Addon.CacheManyRelationValues)
                {
                    BGExtensionClassesOptimizationRelationMultiple.InitNames(generator.Addon, relation, out var storage, out var dirty, out var value);
                    b.AppendLine("$.Remove(this, ref $, related);", fieldPropertyName, storage);
                    b.AppendLine("if (!$)", dirty);
                    using (b.Braces)
                    {
                        b.AppendLine("$.RemoveAll(e => e.Id == related.Id);", value);
                        b.AppendLine("if ($.Count != ($?.Count ?? 0))", value, storage);
                        using (b.Braces)
                        {
                            b.AppendLine("$ = true;", dirty);
                            b.AppendLine("$.Clear();", value);
                        }
                    }
                }
                else b.AppendLine("BGCodeGenUtils.MultipleRelationRemove($, Index, related);", fieldPropertyName);
            }, new BGCodeGenClass.MethodArg("related", metaClass)));
        }
    }
}