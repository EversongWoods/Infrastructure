namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesInitializeRuntimeMethod : BGCodeGenClass.Method
    {
        public BGExtensionClassesInitializeRuntimeMethod(BGExtensionClassesGenerator generator, BGMetaEntity meta)
        {
            Name = BGAddonCodeGen.InitializeRuntimeMethodName;
            ReturnType = "void";
            isStatic = true;
            AccessLevel = BGCodeGenClass.AccessLevel.Public;
            Body = b =>
            {
                meta.Id.ToULongKeys(out var metaKey1, out var metaKey2);
                var MetaFieldName = BGExtensionClassesMeta.MetaFieldName;
                var metaType = BGExtensionClassesOptimizationFactory.GetMetaTypeName(meta, generator.Addon);
                b.AppendLine("$ = BGCodeGenUtils.GetMeta<$>(new BGId($UL,$UL), $);", MetaFieldName, metaType, metaKey1, metaKey2, BGAddonCodeGen.ReleaseRuntimeMethodName);
                meta.ForEachField(field =>
                {
                    var fieldName = BGExtensionClassesFieldProperty.GetFieldPrivateName(generator.GetFieldName(field));
                    var Type = BGExtensionClassesOptimizationFactory.GetFieldTypeName(field, generator.Addon);
                    field.Id.ToULongKeys(out var key1, out var key2);
                    b.AppendLine("$ = BGCodeGenUtils.GetField<$>($, new BGId($UL, $UL));",
                        fieldName, Type, MetaFieldName, key1, key2);
                });
                meta.ForEachKey(key =>
                {
                    var keyName = BGExtensionClassesKey.GetKeyPrivateField(key.Name);
                    key.Id.ToULongKeys(out var key1, out var key2);
                    b.AppendLine("$ = BGCodeGenUtils.GetKey($, new BGId($UL, $UL));",
                        keyName, MetaFieldName, key1, key2);
                });
                meta.ForEachIndex(index =>
                {
                    var indexName = BGExtensionClassesIndex.GetIndexPrivateField(index.Name);
                    index.Id.ToULongKeys(out var key1, out var key2);
                    b.AppendLine("$ = BGCodeGenUtils.GetIndex($, new BGId($UL, $UL));",
                        indexName, MetaFieldName, key1, key2);
                });
            };
        }
    }
}