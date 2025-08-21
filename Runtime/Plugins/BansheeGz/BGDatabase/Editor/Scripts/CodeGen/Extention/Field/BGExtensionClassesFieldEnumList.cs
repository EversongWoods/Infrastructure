/*
<copyright file="BGExtensionClassesFieldEnumList.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


namespace Origine.BGDatabase.Editor
{
    [BGExtensionClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldEnumList) })]
    public class BGExtensionClassesFieldEnumList : BGExtensionClassesField
    {
        public override void Init(BGField field, BGExtensionClassesGenerator generator)
        {
            base.Init(field, generator);
            var enumField = (BGFieldEnumList)field;

            var enumTypeName = BGExtensionClassesFieldEnum.GetEnumTypeName(enumField.EnumType);
            Type = BGCodeGeneratorA.GetListClass(enumTypeName);

            var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldName(generator.GetFieldName(field), generator.Addon.InitializationStrategy);

            Getter = b =>
            {
                generator.CheckForDelete(b);
                b.Append("return ");
                BuildGetter(b, enumTypeName, fieldPropertyName, "Index");
            };
            if (!generator.IsReadonly(field))
                Setter = b =>
                {
                    generator.CheckForDelete(b);
                    BuildSetter(b, enumTypeName, fieldPropertyName, "Index");
                };
        }

        public override object Clone() => new BGExtensionClassesFieldEnumList();

        public static void BuildGetter(BGCodeGenBuilder.BuilderI b, string enumTypeName, string fieldPropertyName, string index)
        {
            b.AppendLine("BGCodeGenUtils.EnumListGet<$>($, $);", enumTypeName, fieldPropertyName, index);
            /*
            b.AppendLine("var list_ertiubni = $[$];", fieldPropertyName, index);
            b.AppendLine("if (list_ertiubni == null || list_ertiubni.Count == 0) return null;");
            b.AppendLine("var result_ertiubni = new List<$>();", enumTypeName);
            b.AppendLine("for (var i = 0; i < list_ertiubni.Count; i++)");
            using (b.Braces)
            {
                b.AppendLine("var enum_ertiubni = list_ertiubni[i];");
                b.AppendLine("result_ertiubni.Add(($) enum_ertiubni);", enumTypeName);
            }

            b.AppendLine("return result_ertiubni;");
        */
        }

        public static void BuildSetter(BGCodeGenBuilder.BuilderI b, string enumTypeName, string fieldPropertyName, string index)
        {
            b.AppendLine("BGCodeGenUtils.EnumListSet<$>($, $, value);", enumTypeName, fieldPropertyName, index);
            /*
            b.AppendLine("List<Enum> result_ertiubni = null;");
            b.AppendLine("if (value != null && value.Count > 0)");
            using (b.Braces)
            {
                b.AppendLine("result_ertiubni=new List<Enum>();");
                b.AppendLine("for (var i = 0; i < value.Count; i++)");
                using (b.Braces)
                {
                    b.AppendLine("var @enum_ertiubni = value[i];");
                    b.AppendLine("result_ertiubni.Add(@enum_ertiubni);");
                }
            }

            b.AppendLine("$[$] = result_ertiubni;", fieldPropertyName, index);
        */
        }
    }
}