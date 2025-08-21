namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesRuntimeInitializer : BGCodeGenClass
    {
        public BGExtensionClassesRuntimeInitializer(BGExtensionClassesGenerator generator)
        {
            ClassName = BGAddonCodeGen.RuntimeInitializerClass;
            IsStatic = true;
            Add(new Attribute("Preserve"));

            var initMethod = new Method(BGAddonCodeGen.InitializeRuntimeMethodName, "void",
                b => BGRepo.I.ForEachMeta(meta => b.AppendLine("$.$();", generator.GetMetaClass(meta),BGAddonCodeGen.InitializeRuntimeMethodName)))
            {
                isStatic = true,
            };
            initMethod.Add(new Attribute("Preserve"));
            Add(initMethod);

            var releaseMethod = new Method(BGAddonCodeGen.ReleaseRuntimeMethodName, "void",
                b => BGRepo.I.ForEachMeta(meta => b.AppendLine("$.$();", generator.GetMetaClass(meta), BGAddonCodeGen.ReleaseRuntimeMethodName))) { isStatic = true };
            releaseMethod.Add(new Attribute("Preserve"));
            Add(releaseMethod);
        }
    }
}