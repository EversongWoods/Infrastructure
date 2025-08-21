/*
<copyright file="BGExtensionClassesKey.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Text;

namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesKey : BGCodeGenClass.Property
    {
        private const string KeyNamePrefix = "_edeht3sdad33_";
        public BGExtensionClassesKey(BGKey key, BGAddonCodeGen.InitializationStrategyEnum initStrategy)
        {
            IsPublic = true;
            IsStatic = true;
            var name = key.Name;
            ProperyName = BGExtensionClassesFieldProperty.GetFieldPropertyName(name);
            Type = typeof(BGKey).FullName;

            var keyName = GetKeyPrivateField(name);
            PreBuild = b => b.AppendLine("private static $ $;", Type, keyName);
            switch (initStrategy)
            {
                case BGAddonCodeGen.InitializationStrategyEnum.OnDemand:
                    Getter = b =>
                    {
                        key.Id.ToULongKeys(out var key1, out var key2);
                        b.AppendLine("$ ?? ($ = BGCodeGenUtils.GetKey($, new BGId($UL, $UL), () => $ = null));",
                            keyName, keyName, BGExtensionClassesMeta.MetaPropertyName, key1, key2, keyName );
                    };
                    break;
                case BGAddonCodeGen.InitializationStrategyEnum.Manual:
                case BGAddonCodeGen.InitializationStrategyEnum.OnDatabaseLoad:
                    Getter = b => b.AppendLine("return $;", keyName);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(initStrategy), initStrategy, null);
            }
        }

        public static void AddGetMethods(BGExtensionClassesMeta classesMeta, BGExtensionClassesGenerator generator, BGKey key)
        {
            var metaClass = generator.GetMetaClass(key.Meta);
            var count = key.CountFields;
            for (var i = 0; i < count; i++)
            {
                var args = new BGCodeGenClass.MethodArg[i + 1];
                var methodArgs = new StringBuilder();
                for (var j = 0; j <= i; j++)
                {
                    var field = key.GetField(j);
                    var fieldBuilder = BGExtensionClassesMeta.GetFieldBuilder(field, generator);
                    var type = fieldBuilder is BGExtensionClassesField.CustomFieldTypeProvider provider
                        ? provider.GetFieldType()
                        : BGCodeGeneratorA.GetValueType(field.ValueType);

                    args[j] = new BGCodeGenClass.MethodArg(field.Name, type);

                    if (methodArgs.Length != 0) methodArgs.Append(", ");
                    methodArgs.Append(field.Name);
                }

                var methodName = "GetEntityByKey" + key.Name;


                var keyPropertyName = GetKeyField(key.Name, generator.Addon.InitializationStrategy);
                if (args.Length <= 4)
                {
                    var genericParams = "<";
                    foreach (var arg in args)
                    {
                        if (genericParams.Length != 1) genericParams += ", ";
                        genericParams += arg.Type;
                    }

                    genericParams += ">";

                    classesMeta.Add(new BGCodeGenClass.Method(methodName, metaClass, b =>
                    {
                        b.AppendLine("return ($) $.GetEntityByKey$($);", metaClass, keyPropertyName, genericParams, methodArgs);
                    }, args) { isStatic = true });
                }
                else
                {
                    classesMeta.Add(new BGCodeGenClass.Method(methodName, metaClass, b =>
                    {
                        b.AppendLine("return ($) $.GetEntityByKey($);", metaClass, keyPropertyName, methodArgs);
                    }, args) { isStatic = true });
                }

                if (!key.IsUnique)
                {
                    var keyName = "GetEntitiesByKey" + key.Name;
                    var keyReturnType = BGCodeGenClass.GenericList(metaClass);
                    var genericParams = "<" + metaClass;
                    foreach (var arg in args)
                    {
                        genericParams += ", ";
                        genericParams += arg.Type;
                    }

                    genericParams += ">";

                    args = new List<BGCodeGenClass.MethodArg>(args) { new BGCodeGenClass.MethodArg("result", keyReturnType) { DefaultValue = "null" } }.ToArray();
                    if (args.Length <= 5)
                    {
                        classesMeta.Add(new BGCodeGenClass.Method(keyName, keyReturnType, b =>
                        {
                            b.AppendLine("return $.GetEntitiesByKey$(result, $);", keyPropertyName, genericParams, methodArgs);
                        }, args) { isStatic = true });
                    }
                    else
                    {
                        classesMeta.Add(new BGCodeGenClass.Method(keyName, keyReturnType, b =>
                        {
                            b.AppendLine("return $.GetEntitiesByKey<$>(result, $);", keyPropertyName, metaClass, methodArgs);
                        }, args) { isStatic = true });
                    }
                }
            }
        }
        public static string GetKeyPrivateField(string name) => KeyNamePrefix + name;
        public static string GetKeyField(string name, BGAddonCodeGen.InitializationStrategyEnum initStrategy) 
            => initStrategy == BGAddonCodeGen.InitializationStrategyEnum.OnDemand
            ? BGExtensionClassesFieldProperty.GetFieldPropertyName(name)
            : GetKeyPrivateField(name);
    }
}