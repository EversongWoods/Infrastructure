namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesFindEntityMethod : BGCodeGenClass.Method
    {
        public BGExtensionClassesFindEntityMethod(BGAddonCodeGen.InitializationStrategyEnum initStrategy, string metaClass, bool useGeneratedMeta)
        {
            Name = "FindEntity";
            isStatic = true;
            UseExpressionBody = true;
            ReturnType = metaClass;
            
            Add(new BGCodeGenClass.MethodArg("filter", BGCodeGenClass.GenericPredicate(metaClass)));
            
            var metaProperty = BGExtensionClassesMetaProperty.GetMetaName(initStrategy);
            if(useGeneratedMeta) Body = b => b.AppendLine("$.FindEntityTyped(filter);", metaProperty); 
            else Body = b => b.AppendLine("BGCodeGenUtils.FindEntity($, filter);", metaProperty);
            
            /*
Add(new Method("FindEntity", metaClass,
    b => b.AppendLine("BGCodeGenUtils.FindEntity(MetaDefault, filter);"),
    new MethodArg("filter", GenericPredicate(metaClass))) { isStatic = true, UseExpressionBody = true });
    */

        }
    }
}