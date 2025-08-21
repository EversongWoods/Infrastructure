using System.Linq;

namespace Origine.BGDatabase.Editor
{
    public static class BGExtensionClassesRawProperties
    {
        public static void Process(BGCodeGeneratorIContext context, BGAddonCodeGen addon, BGExtensionClassesGenerator generator, BGCodeGenClasses classes)
        {
            var rawSuffix = addon.RawPropertiesSuffix; 
            addon.Repo.ForEachField(field =>
            {
                var fieldName = generator.GetFieldName(field);
                var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldName(fieldName, generator.Addon.InitializationStrategy);
                var clazz = classes.GetClass(addon.GetMetaType(field.MetaName));
                var rawSetter = new BGExtensionClassesField();
                rawSetter.Init(field, generator);
                rawSetter.ProperyName = fieldName + rawSuffix;

                if (!(addon.ReadOnly || field.ReadonlyFinal))
                {
                    if(addon.IsUsingCustomStorage && BGExtensionClassesOptimizationFactory.SupportsCustomField(field))
                        rawSetter.Setter = b => b.AppendLine("$ = value;", addon.GetStorageFieldName(field.Name));
                    else rawSetter.Setter = b => b.AppendLine("$.SetRawValue(this, value);", fieldPropertyName);
                }

                clazz.Add(rawSetter);
            }, IsSupported);
        }

        public static bool IsSupported(BGField field)
        {
            var targetType = BGReplacementUtils.GetFieldType(field);
            if (BGEditorUtility.GetGenericType(targetType, typeof(BGFieldWithRawSetter<>)) != field.ValueType) return false;
            if (field.Meta.FindKeys().Any(key => key.FindFields().Contains(field))) return false;
            if (field.Meta.FindIndexes().Any(index => index.Field.Equals(field))) return false;
            return true;
        }
    }
}