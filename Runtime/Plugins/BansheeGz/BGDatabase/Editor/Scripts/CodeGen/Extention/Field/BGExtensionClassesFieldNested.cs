/*
<copyright file="BGExtensionClassesFieldNested.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGExtensionClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldNested) })]
    public class BGExtensionClassesFieldNested : BGExtensionClassesField
    {
        public override void Init(BGField field, string name, BGExtensionClassesGenerator generator)
        {
            base.Init(field, name, generator);
            var nested = (BGFieldNested)field;
            var targetType = generator.GetMetaClass(nested.NestedMeta);

            // var fieldName = field.Name;
            // var listVarName = "_ufle12jhs_" + fieldName;

/*
            PreBuild = b =>
            {
                b.AppendLine("private List<$> $;", targetType, listVarName);
            };
*/
            Getter = b => b.AppendLine("BGCodeGenUtils.GetNested<$>($, Index);", targetType, BGExtensionClassesFieldMeta.GetFieldPropertyName(name));
            /*
            Getter = b =>
            {
                b.AppendLine("var val = $[Index];", BGExtensionClassesFieldMeta.GetFieldPropertyName(name));
                b.AppendLine("if(val==null || val.Count==0) return null;");
                b.AppendLine("var $ = new List<$>();", listVarName, targetType);
                b.AppendLine("for (var i = 0; i < val.Count; i++) $.Add(($) val[i]);", listVarName, targetType);
                b.AppendLine("return $;", listVarName);
            };
            */
            Type = BGCodeGenClass.GenericList(targetType);
        }

        public override object Clone()
        {
            return new BGExtensionClassesFieldNested();
        }
    }
}