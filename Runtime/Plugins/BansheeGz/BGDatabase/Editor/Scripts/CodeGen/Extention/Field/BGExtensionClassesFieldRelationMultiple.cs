/*
<copyright file="BGExtensionClassesFieldRelationMultiple.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGExtensionClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldRelationMultiple) })]
    public partial class BGExtensionClassesFieldRelationMultiple : BGExtensionClassesField
    {
        public override void Init(BGField field, string name, BGExtensionClassesGenerator generator)
        {
            base.Init(field, name, generator);
            var relation = (BGFieldRelationMultiple)field;

            var metaClass = generator.GetMetaClass(relation.To);

            Type = BGCodeGenClass.GenericList(metaClass);
/*
            PreBuild = b =>
            {
                b.AppendLine("private List<$> $;", metaClass, listVarName);
            };
*/

            var fieldPropertyName = BGExtensionClassesFieldMeta.GetFieldPropertyName(name);
            Getter = b => ConvertToList(b, fieldPropertyName, metaClass);
            if (!generator.IsReadonly(field)) Setter = b => ConvertFromList(b, metaClass, fieldPropertyName);
        }

        //setter
        public static void ConvertFromList(BGCodeGenBuilder.BuilderI b, string metaClass, string fieldPropertyName) => b.AppendLine("BGCodeGenUtils.MultipleRelationSet<$>($, Index, value);", metaClass, fieldPropertyName);

        //getter
        public static void ConvertToList(BGCodeGenBuilder.BuilderI b, string fieldPropertyName, string metaClass) => b.AppendLine("BGCodeGenUtils.MultipleRelationGet<$>($, Index);", metaClass, fieldPropertyName);

        public override object Clone() => new BGExtensionClassesFieldRelationMultiple();

        public override void OnBuild(BGField field, BGExtensionClassesMeta clazz, BGExtensionClassesGenerator generator)
        {
            var relation = (BGFieldRelationMultiple)field;
            var metaClass = generator.GetMetaClass(relation.To);
            var propertyName = generator.GetFieldName(field);
            var fieldPropertyName = BGExtensionClassesFieldMeta.GetFieldPropertyName(propertyName);

            clazz.Add(new BGCodeGenClass.Method(propertyName + "_Add", "void", b => b.AppendLine("BGCodeGenUtils.MultipleRelationAdd($, Index, related);", fieldPropertyName), new BGCodeGenClass.MethodArg("related", metaClass)));
            /*
            b.AppendLine("if(related == null) throw new Exception(\"Can not add a related entity, cause value is null\");");
            b.AppendLine("var val = $[Index];", fieldPropertyName);
            b.AppendLine("if(val == null) val = new List<BGEntity>{related};", metaClass);
            b.AppendLine("else val.Add(related);");
            b.AppendLine("$[Index] = val;", fieldPropertyName);
            */

            clazz.Add(new BGCodeGenClass.Method(propertyName + "_Remove", "void", b => b.AppendLine("BGCodeGenUtils.MultipleRelationRemove($, Index, related);", fieldPropertyName), new BGCodeGenClass.MethodArg("related", metaClass)));
            /*
            b.AppendLine("if(related == null) throw new Exception(\"Can not remove a related entity, cause value is null\");");
            b.AppendLine("var val = $[Index];", fieldPropertyName);
            b.AppendLine("if(val != null)");
            using (b.Braces)
            {
                b.AppendLine("val.RemoveAll(e => Equals(e, related));");
                b.AppendLine("$[Index] = val.Count == 0 ? null : val;", fieldPropertyName);
            }
            */

        }
    }
}