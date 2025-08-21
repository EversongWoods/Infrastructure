namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesFindEntitiesMethod : BGCodeGenClass.Method
    {
        public BGExtensionClassesFindEntitiesMethod(BGAddonCodeGen.InitializationStrategyEnum initStrategy, string metaClass, bool generateMetas)
        {
            Name = "FindEntities";
            isStatic = true;
            // UseExpressionBody = true;
            ReturnType = BGCodeGenClass.GenericList(metaClass);

            Add(new BGCodeGenClass.MethodArg("filter", BGCodeGenClass.GenericPredicate(metaClass)));
            Add(new BGCodeGenClass.MethodArg("result", BGCodeGenClass.GenericList(metaClass)) { DefaultValue = "null" });
            Add(new BGCodeGenClass.MethodArg("sort", BGCodeGenClass.GenericComparison(metaClass)) { DefaultValue = "null" });

            var metaProperty = BGExtensionClassesMetaProperty.GetMetaName(initStrategy);
            if (generateMetas) Body = b => b.AppendLine("$.FindEntitiesTyped(filter, result, sort);", metaProperty);
            else Body = b => b.AppendLine("BGCodeGenUtils.FindEntities($, filter, result, sort);", metaProperty);
           
        }
    }
}