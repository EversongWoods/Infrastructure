/*
<copyright file="BGExtensionClassesIndex.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesIndex: BGCodeGenClass.Property
    {
        private const string IndexNamePrefix = "_edeht3sdad33_";

        public BGExtensionClassesIndex(BGIndex index, BGAddonCodeGen.InitializationStrategyEnum initStrategy)
        {
            IsPublic = true;
            IsStatic = true;
            var name = index.Name;
            ProperyName = BGExtensionClassesFieldProperty.GetFieldPropertyName(name);
            Type = typeof(BGIndex).FullName;

            var indexName = GetIndexPrivateField(name);
            PreBuild = b => b.AppendLine("private static $ $;", Type, indexName);
            switch (initStrategy)
            {
                case BGAddonCodeGen.InitializationStrategyEnum.OnDemand:
                    Getter = b =>
                    {
                        index.Id.ToULongKeys(out var key1, out var key2);
                        b.AppendLine("$ ?? ($ = BGCodeGenUtils.GetIndex($, new BGId($UL, $UL), () => $ = null));",
                            indexName, indexName, BGExtensionClassesMeta.MetaPropertyName, key1, key2, indexName );
                    };
                    break;
                case BGAddonCodeGen.InitializationStrategyEnum.Manual:
                case BGAddonCodeGen.InitializationStrategyEnum.OnDatabaseLoad:
                    Getter = b => b.AppendLine("return $;", indexName);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(initStrategy), initStrategy, null);
            }
        }

        public static void AddGetMethods(BGExtensionClassesMeta classesMeta, BGExtensionClassesGenerator generator, BGIndex index)
        {
            var metaClass = generator.GetMetaClass(index.Meta);
            var metaListClass = BGCodeGenClass.GenericList(metaClass);
            var args = new BGCodeGenClass.MethodArg[2];
            args[1] = new BGCodeGenClass.MethodArg("result",metaListClass){DefaultValue = "null"};
            
            var field = index.Field;
            var fieldBuilder = BGExtensionClassesMeta.GetFieldBuilder(field,  generator);
            var type = fieldBuilder is BGExtensionClassesField.CustomFieldTypeProvider provider
                ? provider.GetFieldType()
                : BGCodeGeneratorA.GetValueType(field.ValueType);

            args[0] = new BGCodeGenClass.MethodArg("indexOperator", BGCodeGenClass.Generic("BGIndexOperatorRange", type) );

            classesMeta.Add(new BGCodeGenClass.Method("FindEntitiesByIndex" + index.Name, metaListClass, b =>
            {
                b.AppendLine("return $.FindEntitiesByIndex$(result, indexOperator);", GetIndexField(index.Name, generator.Addon.InitializationStrategy), "<"+metaClass +">");
            }, args) { isStatic = true });
        }

        public static string GetIndexPrivateField(string name) => IndexNamePrefix + name;
        public static string GetIndexField(string name, BGAddonCodeGen.InitializationStrategyEnum initStrategy) 
            => initStrategy == BGAddonCodeGen.InitializationStrategyEnum.OnDemand
                ? BGExtensionClassesFieldProperty.GetFieldPropertyName(name)
                : GetIndexPrivateField(name);
    }
}