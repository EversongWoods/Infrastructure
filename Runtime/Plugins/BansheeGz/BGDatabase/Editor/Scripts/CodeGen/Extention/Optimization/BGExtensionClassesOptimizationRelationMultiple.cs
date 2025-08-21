namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesOptimizationRelationMultiple : BGExtensionClassesOptimizationFactory.FieldOptimization
    {
        private readonly BGAddonCodeGen addon;
        private readonly BGFieldRelationMultipleContract field;

        public BGExtensionClassesOptimizationRelationMultiple(BGAddonCodeGen addon, BGFieldRelationMultipleContract field)
        {
            this.addon = addon;
            this.field = field;
        }

        public BGCodeGenClass GetFieldClass()
        {
            var metaClass = addon.GetMetaType(field.MetaName);
            var result = new BGCodeGenClass(BGAddonCodeGen.FieldClassPrefix + field.Name)
            {
                Extends = $"BGFieldRelationMultipleEB<{metaClass}, {addon.GetMetaType(field.To.Name)}>",
                IsSealed = true,
            };
            result.Add(new BGCodeGenClass.Attribute("Preserve"));

            result.Add(BGExtensionClassesOptimizationSimple.GetConstructor((BGField)field));

            InitNames(addon, field, out var storage, out var dirty, out var value);
            result.Add(new BGCodeGenClass.Method("SetRawStoredValue", null, b =>
                {
                    b.AppendLine("entity.$ = value;", storage);
                    if (addon.CacheManyRelationValues)
                    {
                        b.AppendLine("if (markDirty)");
                        using (b.Braces)
                        {
                            b.AppendLine("entity.$ = true;", dirty);
                            b.AppendLine("entity.$.Clear();", value);
                        }
                    }
                },
                new BGCodeGenClass.MethodArg("entity", metaClass),
                new BGCodeGenClass.MethodArg("value", BGCodeGenClass.GenericList("BGId")), 
                new BGCodeGenClass.MethodArg("markDirty", "bool")
            ) { IsOverride = true, UseExpressionBody = !addon.CacheManyRelationValues, IsSealed = true  });

            result.Add(new BGCodeGenClass.Method("GetRawStoredValue", BGCodeGenClass.GenericList("BGId"),
                b => b.AppendLine("return entity.$;", storage),
                new BGCodeGenClass.MethodArg("entity", metaClass)
            ) { IsOverride = true, UseExpressionBody = true, IsSealed = true  });

            if (addon.CacheManyRelationValues)
            {
                result.Extends += $", BGFieldCodeGenCachedValue<{metaClass}>";
                result.Add(new BGCodeGenClass.Method("SetDirty", null, b =>
                {
                    b.AppendLine("entity.$ = true;", dirty);
                    b.AppendLine("entity.$.Clear();", value);
                }, new BGCodeGenClass.MethodArg("entity", metaClass)));
            }

            return result;
        }

        public void PostProcess(BGExtensionClassesMeta metaClass)
        {
            InitNames(addon, field, out var storage, out var dirty, out var value);
            metaClass.Add(new BGCodeGenClass.Field(storage, BGCodeGenClass.GenericList("BGId")));
            if (addon.CacheManyRelationValues)
            {
                metaClass.Add(new BGCodeGenClass.Field(dirty, "bool")
                {
                    IsPublic = false,
                    Value = "true"
                });
                var valueListType = BGCodeGenClass.GenericList(addon.GetMetaType(field.To.Name));
                metaClass.Add(new BGCodeGenClass.Field(value, valueListType)
                {
                    IsPublic = false,
                    IsReadOnly = true,
                    Value = $"new {valueListType}()"
                });
            }
        }

        public void SetterMethod(BGCodeGenBuilder.BuilderI b)
        {
            InitNames(addon, field, out var storage, out var dirty, out var value);

            if (addon.CacheManyRelationValues)
            {
                b.AppendLine("$.SetRelatedEntities(this, ref $, value, ref $, $);",
                    BGExtensionClassesFieldProperty.GetFieldName(addon.GetFieldName(field.Name), addon.InitializationStrategy),
                    storage, dirty, value
                );
            }
            else
            {
                b.AppendLine("$.SetRelatedEntities(this, ref $, value);",
                    BGExtensionClassesFieldProperty.GetFieldName(addon.GetFieldName(field.Name), addon.InitializationStrategy),
                    storage
                );
            }
        }

        public void GetterMethod(BGCodeGenBuilder.BuilderI b)
        {
            InitNames(addon, field, out var storage, out var dirty, out var value);
            var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldName(addon.GetFieldName(field.Name), addon.InitializationStrategy);
            if (addon.CacheManyRelationValues)
            {
                b.AppendLine("if($)", dirty);
                using (b.Braces)
                {
                    b.AppendLine("$ = false;", dirty);
                    b.AppendLine("$.GetRelatedEntities($, $);", fieldPropertyName, storage, value);
                }
                b.AppendLine("return $;", value);
            }
            else
                b.AppendLine("return $.GetRelatedEntities($);", fieldPropertyName, storage);
        }

        internal static void InitNames(BGAddonCodeGen addon, BGFieldRelationMultipleContract field, out string storage, out string dirty, out string value)
        {
            const string dirtyPostfix = "_hhDirty";
            const string valuePostfix = "_hhValue";

            storage = addon.GetStorageFieldName(field.Name);
            dirty = storage + dirtyPostfix;
            value = storage + valuePostfix;
        }
    }
}