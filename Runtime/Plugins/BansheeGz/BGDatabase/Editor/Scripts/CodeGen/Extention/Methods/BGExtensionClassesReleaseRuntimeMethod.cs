namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesReleaseRuntimeMethod: BGCodeGenClass.Method
    {
        public BGExtensionClassesReleaseRuntimeMethod(BGExtensionClassesGenerator generator, BGMetaEntity meta)
        {
            Name = BGAddonCodeGen.ReleaseRuntimeMethodName;
            ReturnType = "void";
            isStatic = true;
            AccessLevel = BGCodeGenClass.AccessLevel.Public;
            Body = b =>
            {
                b.AppendLine("$ = null;", BGExtensionClassesMeta.MetaFieldName);
                meta.ForEachField(field => b.AppendLine("$ = null;", BGExtensionClassesFieldProperty.GetFieldPrivateName(generator.GetFieldName(field))));
                meta.ForEachKey(key => b.AppendLine("$ = null;", BGExtensionClassesKey.GetKeyPrivateField(key.Name)));
                meta.ForEachIndex(index => b.AppendLine("$ = null;", BGExtensionClassesIndex.GetIndexPrivateField(index.Name)));
            };
        }
    }
}