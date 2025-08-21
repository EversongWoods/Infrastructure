namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesOptimizationSimple : BGExtensionClassesOptimizationFactory.FieldOptimization
    {
        private readonly BGAddonCodeGen addon;
        private readonly BGField field;
        private readonly string baseClass;
        private readonly string valueType;

        public BGExtensionClassesOptimizationSimple(BGAddonCodeGen addon, BGField field,
            string baseClass, string valueType)
        {
            this.addon = addon;
            this.field = field;
            this.baseClass = baseClass;
            this.valueType = valueType;
        }

        public BGCodeGenClass GetFieldClass()
        {
            var metaClass = addon.GetMetaType(field.Meta.Name);
            var result = new BGCodeGenClass(BGAddonCodeGen.FieldClassPrefix + field.Name)
            {
                ClassName = BGAddonCodeGen.FieldClassPrefix + field.Name,
                Extends = baseClass + "<" + metaClass + ">",
                IsSealed = true,
            };
            result.Add(new BGCodeGenClass.Attribute("Preserve"));
            result.Add(GetConstructor(field));

            result.Add(new BGCodeGenClass.Method("SetRawValue", null, b => b.AppendLine("entity.$ = value;", addon.GetStorageFieldName(field.Name)),
                new BGCodeGenClass.MethodArg("entity", metaClass),
                new BGCodeGenClass.MethodArg("value", valueType)
            ) { IsOverride = true, UseExpressionBody = true, IsSealed = true  });
            result.Add(new BGCodeGenClass.Method("GetRawValue", valueType, b 
                    => b.AppendLine("return entity.$;", addon.GetStorageFieldName(field.Name)),
                new BGCodeGenClass.MethodArg("entity", metaClass)
            ) { IsOverride = true, UseExpressionBody = true, IsSealed = true  });
            return result;
        }

        public void PostProcess(BGExtensionClassesMeta metaClass)
        {
            metaClass.Add(new BGCodeGenClass.Field(addon.GetStorageFieldName(field.Name), valueType));
        }

        public void SetterMethod(BGCodeGenBuilder.BuilderI b) =>
            b.AppendLine("$.SetValue(this, ref $, value);",
                BGExtensionClassesFieldProperty.GetFieldName(addon.GetFieldName(field.Name), addon.InitializationStrategy), addon.GetStorageFieldName(field.Name)
            );

        public void GetterMethod(BGCodeGenBuilder.BuilderI b) => b.AppendLine("return $;", addon.GetStorageFieldName(field.Name));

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