using System;

namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesMetaProperty : BGCodeGenClass.Property
    {
        public BGExtensionClassesMetaProperty(BGMetaEntity meta, BGAddonCodeGen codeGenAddon, BGAddonCodeGen.InitializationStrategyEnum initStrategy)
        {
            IsPublic = true;
            IsStatic = true;
            ProperyName = BGExtensionClassesMeta.MetaPropertyName;
            
            Type = BGExtensionClassesOptimizationFactory.GetMetaTypeName(meta, codeGenAddon);
            
            PreBuild = b => b.AppendLine("private static $ $;", Type, BGExtensionClassesMeta.MetaFieldName);

            switch (initStrategy)
            {
                case BGAddonCodeGen.InitializationStrategyEnum.OnDemand:
                    Getter = b =>
                    {
                        meta.Id.ToULongKeys(out var key1, out var key2);
                        b.AppendLine("$ ?? ($ = BGCodeGenUtils.GetMeta<$>(new BGId($UL,$UL), () => $ = null));", 
                            BGExtensionClassesMeta.MetaFieldName, BGExtensionClassesMeta.MetaFieldName, Type, key1, key2, BGExtensionClassesMeta.MetaFieldName);
                    };
                    break;
                case BGAddonCodeGen.InitializationStrategyEnum.Manual:
                case BGAddonCodeGen.InitializationStrategyEnum.OnDatabaseLoad:
                    Getter = b => b.AppendLine("return $;", BGExtensionClassesMeta.MetaFieldName);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(initStrategy), initStrategy, null);
            }
        }
        public static string GetMetaName(BGAddonCodeGen.InitializationStrategyEnum initStrategy)
        {
            return initStrategy == BGAddonCodeGen.InitializationStrategyEnum.OnDemand
                ? BGExtensionClassesMeta.MetaPropertyName
                : BGExtensionClassesMeta.MetaFieldName;

        }

    }
}