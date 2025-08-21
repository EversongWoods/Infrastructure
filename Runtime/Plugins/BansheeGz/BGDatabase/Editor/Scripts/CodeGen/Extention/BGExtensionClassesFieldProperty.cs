/*
<copyright file="BGExtensionClassesFieldMeta.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public partial class BGExtensionClassesFieldProperty : BGCodeGenClass.Property
    {
        private const string FieldNamePrefix = "_ufle12jhs77_";

        public BGExtensionClassesFieldProperty(BGField field, string name, BGAddonCodeGen codeGenAddon, BGAddonCodeGen.InitializationStrategyEnum initStrategy)
        {
            IsPublic = true;
            IsStatic = true;
            ProperyName = GetFieldPropertyName(name);

            Type = BGExtensionClassesOptimizationFactory.GetFieldTypeName(field, codeGenAddon);
            
            var fieldName = GetFieldPrivateName(name);
            PreBuild = b => b.AppendLine("private static $ $;", Type, fieldName);

            switch (initStrategy)
            {
                case BGAddonCodeGen.InitializationStrategyEnum.OnDemand:
                    Getter = b =>
                    {
                        field.Id.ToULongKeys(out var key1, out var key2);
                        b.AppendLine("$ ?? ($ = BGCodeGenUtils.GetField<$>($, new BGId($UL, $UL), () => $ = null));",
                            fieldName, fieldName, Type, BGExtensionClassesMeta.MetaPropertyName, key1, key2, fieldName);
                    };                    break;
                case BGAddonCodeGen.InitializationStrategyEnum.Manual:
                case BGAddonCodeGen.InitializationStrategyEnum.OnDatabaseLoad:
                    Getter = b => b.AppendLine("return $;", fieldName);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(initStrategy), initStrategy, null);
            }
        }

        public static string GetFieldPropertyName(string name) => "_" + name;
        public static string GetFieldPrivateName(string name) => FieldNamePrefix + name;

        public static string GetFieldName(string propertyName, BGAddonCodeGen.InitializationStrategyEnum initStrategy)
        {
            return initStrategy == BGAddonCodeGen.InitializationStrategyEnum.OnDemand
                ? GetFieldPropertyName(propertyName)
                : GetFieldPrivateName(propertyName);

        }
    }
}