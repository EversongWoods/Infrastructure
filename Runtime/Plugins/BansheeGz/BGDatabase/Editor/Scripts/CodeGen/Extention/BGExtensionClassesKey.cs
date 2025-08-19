/*
<copyright file="BGExtensionClassesKey.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesKey : BGCodeGenClass.Property
    {
        public BGExtensionClassesKey(BGKey key)
        {
            IsPublic = true;
            IsStatic = true;
            var name = key.Name;
            ProperyName = BGExtensionClassesFieldMeta.GetFieldPropertyName(name);
            Type = typeof(BGKey).FullName;

            var keyName = "_edeht3sdad33_" + name;
            PreBuild = b =>
            {
                b.AppendLine("private static $ $;", Type, keyName);
            };
            Getter = b =>
            {
                key.Id.ToULongKeys(out var key1, out var key2);
                b.AppendLine("$ ?? ($ = BGCodeGenUtils.GetKey($, new BGId($UL, $UL), () => $ = null));",
                    keyName, keyName, BGExtensionClassesMeta.MetaPropertyName, key1, key2, keyName );

                /*
                b.AppendLine("if($ == null)", keyName);
                using (b.Braces)
                {
                    b.AppendLine("$ = $.GetKey(new BGId($UL,$UL));", keyName, BGExtensionClassesMeta.MetaPropertyName, key1, key2);
                    b.AppendLine("void __Unloaded(BGObject f)");
                    using (b.Braces)
                    {
                        b.AppendLine("if($ != null) $.OnUnload -= __Unloaded;", keyName, keyName);
                        b.AppendLine("$ = null;", keyName);
                    }

                    b.AppendLine("$.OnUnload += __Unloaded;", keyName);
                }

                b.AppendLine("return $;", keyName);
            */
            };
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
                    var fieldBuilder = BGExtensionClassesMeta.GetFieldBuilder(field.GetType(), field, generator.GetFieldName(field), generator);
                    var type = fieldBuilder is BGExtensionClassesField.CustomFieldTypeProvider provider
                        ? provider.GetFieldType()
                        : BGCodeGeneratorA.GetValueType(field.ValueType);

                    args[j] = new BGCodeGenClass.MethodArg(field.Name, type);

                    if (methodArgs.Length != 0) methodArgs.Append(", ");
                    methodArgs.Append(field.Name);
                }

                var methodName = "GetEntityByKey" + key.Name;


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
                        b.AppendLine("return ($) $.GetEntityByKey$($);", metaClass, BGExtensionClassesFieldMeta.GetFieldPropertyName(key.Name), genericParams, methodArgs);
                    }, args) { isStatic = true });
                }
                else
                {
                    classesMeta.Add(new BGCodeGenClass.Method(methodName, metaClass, b =>
                    {
                        b.AppendLine("return ($) $.GetEntityByKey($);", metaClass, BGExtensionClassesFieldMeta.GetFieldPropertyName(key.Name), methodArgs);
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
                            b.AppendLine("return $.GetEntitiesByKey$(result, $);", BGExtensionClassesFieldMeta.GetFieldPropertyName(key.Name), genericParams, methodArgs);
                        }, args) { isStatic = true });
                    }
                    else
                    {
                        classesMeta.Add(new BGCodeGenClass.Method(keyName, keyReturnType, b =>
                        {
                            b.AppendLine("return $.GetEntitiesByKey<$>(result, $);", BGExtensionClassesFieldMeta.GetFieldPropertyName(key.Name), metaClass, methodArgs);
                        }, args) { isStatic = true });
                    }
                }
            }
        }
    }
}