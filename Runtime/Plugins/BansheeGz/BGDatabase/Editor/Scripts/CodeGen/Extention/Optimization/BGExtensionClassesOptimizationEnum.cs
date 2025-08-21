namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesOptimizationEnum : BGExtensionClassesOptimizationFactory.FieldOptimization
    {
        private readonly BGAddonCodeGen addon;
        private readonly BGField field;
        private readonly string baseClass;
        private string UnderlyingTypeFullName => ((BGFieldEnumI)field).UnderlyingType.FullName;
        private string EnumTypeFullName => BGCodeGeneratorA.GetTypeName(((BGFieldEnumI)field).EnumType);

        public BGExtensionClassesOptimizationEnum(BGAddonCodeGen addon, BGField field, string baseClass)
        {
            this.addon = addon;
            this.field = field;
            this.baseClass = baseClass;
        }

        public BGCodeGenClass GetFieldClass()
        {
            var metaClass = addon.GetMetaType(field.MetaName);
            var result = new BGCodeGenClass(BGAddonCodeGen.FieldClassPrefix + field.Name)
            {
                ClassName = BGAddonCodeGen.FieldClassPrefix + field.Name,
                Extends = baseClass + "<" + metaClass + ", " + EnumTypeFullName + ">",
                IsSealed = true,
            };
            result.Add(new BGCodeGenClass.Attribute("Preserve"));
            result.Add(GetConstructor(field));

            var valueType = UnderlyingTypeFullName;
            result.Add(new BGCodeGenClass.Method("SetRawStoredValue", null, b => b.AppendLine("entity.$ = value;", addon.GetStorageFieldName(field.Name)),
                new BGCodeGenClass.MethodArg("entity", metaClass),
                new BGCodeGenClass.MethodArg("value", valueType)
            ) { IsOverride = true, UseExpressionBody = true, IsSealed = true });
            result.Add(new BGCodeGenClass.Method("GetRawStoredValue", valueType, b => b.AppendLine("entity.$;", addon.GetStorageFieldName(field.Name)),
                new BGCodeGenClass.MethodArg("entity", metaClass)
            ) { IsOverride = true, UseExpressionBody = true, IsSealed = true });
            return result;
        }

        public void PostProcess(BGExtensionClassesMeta metaClass)
        {
            metaClass.Add(new BGCodeGenClass.Field(addon.GetStorageFieldName(field.Name), UnderlyingTypeFullName));
        }

        public void SetterMethod(BGCodeGenBuilder.BuilderI b) => b.AppendLine("$.SetValue(this, ref $, ($) value);", 
            BGExtensionClassesFieldProperty.GetFieldName(addon.GetFieldName(field.Name), addon.InitializationStrategy), 
            addon.GetStorageFieldName(field.Name), 
            UnderlyingTypeFullName);

        public void GetterMethod(BGCodeGenBuilder.BuilderI b) => b.AppendLine("return ($) $;", EnumTypeFullName, addon.GetStorageFieldName(field.Name));

        internal static BGCodeGenClass.Constructor GetConstructor(BGField field)
        {
            return new BGCodeGenClass.Constructor(
                new BGCodeGenClass.MethodArg("meta", BGAddonCodeGen.MetaClassPrefix + field.Meta.Name),
                new BGCodeGenClass.MethodArg("id", "BGId"),
                new BGCodeGenClass.MethodArg("name", "string"))
            {
                AccessLevel = BGCodeGenClass.AccessLevel.Private,
                Extends = "base(meta, id, name)"
            };
        }
    }
}