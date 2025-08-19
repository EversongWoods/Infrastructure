/*
<copyright file="BGExtensionClassesIndex.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesIndex: BGCodeGenClass.Property
    {
        public BGExtensionClassesIndex(BGIndex index)
        {
            IsPublic = true;
            IsStatic = true;
            var name = index.Name;
            ProperyName = BGExtensionClassesFieldMeta.GetFieldPropertyName(name);
            Type = typeof(BGIndex).FullName;

            var indexName = "_edeht3sdad33_" + name;
            PreBuild = b =>
            {
                b.AppendLine("private static $ $;", Type, indexName);
            };
            Getter = b =>
            {
                index.Id.ToULongKeys(out var key1, out var key2);
                b.AppendLine("$ ?? ($ = BGCodeGenUtils.GetIndex($, new BGId($UL, $UL), () => $ = null));",
                    indexName, indexName, BGExtensionClassesMeta.MetaPropertyName, key1, key2, indexName );

                /*
                b.AppendLine("if($ == null)", indexName);
                using (b.Braces)
                {
                    b.AppendLine("$ = $.GetIndex(new BGId($UL,$UL));", indexName, BGExtensionClassesMeta.MetaPropertyName, key1, key2);
                    b.AppendLine("void __Unloaded(BGObject f)");
                    using (b.Braces)
                    {
                        b.AppendLine("if($ != null) $.OnUnload -= __Unloaded;", indexName, indexName);
                        b.AppendLine("$ = null;", indexName);
                    }

                    b.AppendLine("$.OnUnload += __Unloaded;", indexName);
                }

                b.AppendLine("return $;", indexName);
            */
            };
        }

        public static void AddGetMethods(BGExtensionClassesMeta classesMeta, BGExtensionClassesGenerator generator, BGIndex index)
        {
            var metaClass = generator.GetMetaClass(index.Meta);
            var metaListClass = BGCodeGenClass.GenericList(metaClass);
            var args = new BGCodeGenClass.MethodArg[2];
            args[1] = new BGCodeGenClass.MethodArg("result",metaListClass){DefaultValue = "null"};
            
            var field = index.Field;
            var fieldBuilder = BGExtensionClassesMeta.GetFieldBuilder(field.GetType(), field, generator.GetFieldName(field), generator);
            var type = fieldBuilder is BGExtensionClassesField.CustomFieldTypeProvider provider
                ? provider.GetFieldType()
                : BGCodeGeneratorA.GetValueType(field.ValueType);

            args[0] = new BGCodeGenClass.MethodArg("indexOperator", BGCodeGenClass.Generic("BGIndexOperatorRange", type) );

            classesMeta.Add(new BGCodeGenClass.Method("FindEntitiesByIndex" + index.Name, metaListClass, b =>
            {
                b.AppendLine("return $.FindEntitiesByIndex$(result, indexOperator);", BGExtensionClassesFieldMeta.GetFieldPropertyName(index.Name), "<"+metaClass +">");
            }, args) { isStatic = true });
        }
    }
}