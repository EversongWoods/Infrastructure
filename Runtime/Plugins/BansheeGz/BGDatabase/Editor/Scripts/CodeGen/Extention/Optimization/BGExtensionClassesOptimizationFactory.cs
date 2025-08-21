namespace Origine.BGDatabase.Editor
{
    public static class BGExtensionClassesOptimizationFactory
    {
        public static void Process(BGAddonCodeGen addon, BGExtensionClassesMeta metaClass, BGMetaEntity meta)
        {
            if (!addon.IsUsingCustomStorage) return;
            meta.ForEachField(field =>
            {
                var optimization = GetFieldOptimization(addon, field);
                if (optimization == null) return;
                metaClass.Add(optimization.GetFieldClass());
                optimization.PostProcess(metaClass);
            });
        }

        public static FieldOptimization GetFieldOptimization(BGAddonCodeGen addon, BGField field)
        {
            if (!addon.IsUsingCustomStorage) return null;
            if (!SupportsCustomMeta(field.Meta)) return null;

            return GetFieldHandler(addon, field);
        }

        public static bool SupportsCustomField(BGField field) => GetFieldHandler(null, field) != null;

        private static FieldOptimization GetFieldHandler(BGAddonCodeGen addon, BGField field)
        {
            switch (field)
            {
                //primitive
                case BGFieldBoolContract _: return new BGExtensionClassesOptimizationSimple(addon, field, "BGFieldBoolEB", "bool");
                case BGFieldByteContract _: return new BGExtensionClassesOptimizationSimple(addon, field, "BGFieldByteEB", "byte");
                case BGFieldDateTimeContract _: return new BGExtensionClassesOptimizationSimple(addon, field, "BGFieldDateTimeEB", "DateTime");
                case BGFieldDecimalContract _: return new BGExtensionClassesOptimizationSimple(addon, field, "BGFieldDecimalEB", "decimal");
                case BGFieldDoubleContract _: return new BGExtensionClassesOptimizationSimple(addon, field, "BGFieldDoubleEB", "double");
                case BGFieldFloatContract _: return new BGExtensionClassesOptimizationSimple(addon, field, "BGFieldFloatEB", "float");
                case BGFieldIntContract _: return new BGExtensionClassesOptimizationSimple(addon, field, "BGFieldIntEB", "int");
                case BGFieldLongContract _: return new BGExtensionClassesOptimizationSimple(addon, field, "BGFieldLongEB", "long");
                case BGFieldShortContract _: return new BGExtensionClassesOptimizationSimple(addon, field, "BGFieldShortEB", "short");

                //Unity primitive
                case BGFieldColorContract _: return new BGExtensionClassesOptimizationSimple(addon, field, "BGFieldColorEB", "UnityEngine.Color");
                case BGFieldQuaternionContract _: return new BGExtensionClassesOptimizationSimple(addon, field, "BGFieldQuaternionEB", "UnityEngine.Quaternion");
                case BGFieldVector2Contract _: return new BGExtensionClassesOptimizationSimple(addon, field, "BGFieldVector2EB", "UnityEngine.Vector2");
                case BGFieldVector3Contract _: return new BGExtensionClassesOptimizationSimple(addon, field, "BGFieldVector3EB", "UnityEngine.Vector3");
                case BGFieldVector4Contract _: return new BGExtensionClassesOptimizationSimple(addon, field, "BGFieldVector4EB", "UnityEngine.Vector4");

                //enums
                case BGFieldEnumByteContract _: return new BGExtensionClassesOptimizationEnum(addon, field, "BGFieldEnumByteEB");
                case BGFieldEnumShortContract _: return new BGExtensionClassesOptimizationEnum(addon, field, "BGFieldEnumShortEB");
                case BGFieldEnumContract _: return new BGExtensionClassesOptimizationEnum(addon, field, "BGFieldEnumEB");

                //relations
                case BGFieldRelationSingleContract rel: return new BGExtensionClassesOptimizationRelationSingle(addon, rel);
                case BGFieldRelationMultipleContract rel: return new BGExtensionClassesOptimizationRelationMultiple(addon, rel);
                case BGFieldViewRelationSingleContract rel: return new BGExtensionClassesOptimizationViewRelationSingle(addon, rel);
            }

            return null;
        }

        public static string GetMetaTypeName(BGMetaEntity meta, BGAddonCodeGen codeGenAddon)
        {
            if (codeGenAddon?.GenerateMetas == true && SupportsCustomMeta(meta)) return codeGenAddon.GetGeneratedMetaTypeWithPackage(meta);

            return BGCodeGeneratorA.GetTypeName(BGReplacementUtils.GetMetaType(meta));
        }

        public static string GetFieldTypeName(BGField field, BGAddonCodeGen codeGenAddon)
        {
            if (codeGenAddon?.IsUsingCustomStorage == true
                && SupportsCustomMeta(field.Meta)
                && SupportsCustomField(field))
                return codeGenAddon.GetNestedFieldTypeWithPackage(field);

            return BGCodeGeneratorA.GetTypeName(BGReplacementUtils.GetFieldType(field));
        }

        internal static bool SupportsCustomMeta(BGMetaEntity meta) => (meta is BGMetaRowContract || meta is BGMetaNestedContract) && string.IsNullOrEmpty(meta.Addon) && !meta.System;


        public interface FieldOptimization
        {
            BGCodeGenClass GetFieldClass();
            void PostProcess(BGExtensionClassesMeta metaClass);
            void SetterMethod(BGCodeGenBuilder.BuilderI builder);
            void GetterMethod(BGCodeGenBuilder.BuilderI builder);
        }
    }
}