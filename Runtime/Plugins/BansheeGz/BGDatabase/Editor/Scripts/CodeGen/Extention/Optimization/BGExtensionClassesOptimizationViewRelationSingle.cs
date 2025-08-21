namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesOptimizationViewRelationSingle : BGExtensionClassesOptimizationFactory.FieldOptimization
    {
        private readonly BGAddonCodeGen addon;
        private readonly BGFieldViewRelationSingleContract field;

        public BGExtensionClassesOptimizationViewRelationSingle(BGAddonCodeGen addon, BGFieldViewRelationSingleContract field)
        {
            this.addon = addon;
            this.field = field;
        }

        public BGCodeGenClass GetFieldClass()
        {
            var metaClass = addon.GetMetaType(field.MetaName);
            var result = new BGCodeGenClass(BGAddonCodeGen.FieldClassPrefix + field.Name)
            {
                Extends = $"BGFieldViewRelationSingleEB<{metaClass}, {addon.GetMetaType(field.View.Name)}>",
                IsSealed = true,
            };
            result.Add(new BGCodeGenClass.Attribute("Preserve"));

            result.Add(BGExtensionClassesOptimizationSimple.GetConstructor((BGField)field));

            result.Add(new BGCodeGenClass.Method("SetRawStoredValue", null, b =>
                {
                    InitNames(addon, field, out var storage, out var dirty, out var value);
                    b.AppendLine("entity.$ = value;", storage);
                    if (addon.CacheSingleRelationValues)
                    {
                        b.AppendLine("entity.$ = true;", dirty);
                        b.AppendLine("entity.$ = null;", value);
                    }
                },
                new BGCodeGenClass.MethodArg("entity", metaClass),
                new BGCodeGenClass.MethodArg("value", "BGRowRef")
            ) { IsOverride = true, IsSealed = true });
            result.Add(new BGCodeGenClass.Method("GetRawStoredValue", "BGRowRef", 
                b => b.AppendLine("return entity.$;", addon.GetStorageFieldName(field.Name)),
                new BGCodeGenClass.MethodArg("entity", metaClass)
            ) { IsOverride = true, UseExpressionBody = true, IsSealed = true  });
            return result;
        }

        public void PostProcess(BGExtensionClassesMeta metaClass)
        {
            InitNames(addon, field, out var storage, out var dirty, out var value);
            metaClass.Add(new BGCodeGenClass.Field(storage, "BGRowRef"));
            if (addon.CacheSingleRelationValues)
            {
                metaClass.Add(new BGCodeGenClass.Field(dirty, "bool")
                {
                    IsPublic = false,
                    Value = "true"
                });
                metaClass.Add(new BGCodeGenClass.Field(value, addon.GetMetaType(field.View.Name))
                {
                    IsPublic = false
                });
            }
        }

        public void SetterMethod(BGCodeGenBuilder.BuilderI b)
        {
            InitNames(addon, field, out var storage, out var dirty, out var value);
            var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldName(addon.GetFieldName(field.Name), addon.InitializationStrategy);
            b.AppendLine("$.SetRelatedEntity(this, ref $, value);", fieldPropertyName, storage);
            if (addon.CacheSingleRelationValues)
            {
                b.AppendLine("$ = false;", dirty);
                b.AppendLine("$ = value;", value);
            }
        }

        public void GetterMethod(BGCodeGenBuilder.BuilderI b)
        {
            InitNames(addon, field, out var storage, out var dirty, out var value);
            var fieldPrivateName = BGExtensionClassesFieldProperty.GetFieldName(addon.GetFieldName(field.Name), addon.InitializationStrategy);
            if (addon.CacheSingleRelationValues)
            {
                
                b.AppendLine("if($)", dirty);
                using (b.Braces)
                {
                    b.AppendLine("$ = false;", dirty);
                    b.AppendLine("$ = $.GetRelatedEntity($);", value, fieldPrivateName, storage);
                }
                b.AppendLine("return $;", value);
            }
            else b.AppendLine("$.GetRelatedEntity($);", fieldPrivateName, storage);
        }
        
        internal static void InitNames(BGAddonCodeGen addon, BGFieldViewRelationSingleContract field, out string storage, out string dirty, out string value)
        {
            const string dirtyPostfix = "_hhDirty";
            const string valuePostfix = "_hhValue";

            storage = addon.GetStorageFieldName(field.Name);
            dirty = storage + dirtyPostfix;
            value = storage + valuePostfix;
        }
    }
}