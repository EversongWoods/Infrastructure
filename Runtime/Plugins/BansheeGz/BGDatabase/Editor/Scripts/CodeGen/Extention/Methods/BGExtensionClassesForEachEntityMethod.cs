namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesForEachEntityMethod: BGCodeGenClass.Method
    {
        public BGExtensionClassesForEachEntityMethod(BGAddonCodeGen.InitializationStrategyEnum initStrategy, string metaClass, bool generateMetas)
        {
            Name = "ForEachEntity";
            isStatic = true;
            UseExpressionBody = true;
            
            Add(new BGCodeGenClass.MethodArg("action", BGCodeGenClass.GenericAction(metaClass)));
            Add(new BGCodeGenClass.MethodArg("filter", BGCodeGenClass.GenericPredicate(metaClass)){ DefaultValue = "null" });
            Add(new BGCodeGenClass.MethodArg("sort", BGCodeGenClass.GenericComparison(metaClass)){ DefaultValue = "null" });
            
            var metaProperty = BGExtensionClassesMetaProperty.GetMetaName(initStrategy);
            if(generateMetas) Body = b => b.AppendLine("$.ForEachEntityTyped(action, filter, sort);", metaProperty); 
            else Body = b => b.AppendLine("BGCodeGenUtils.ForEachEntity($, action, filter, sort);", metaProperty);
        }
    }
}