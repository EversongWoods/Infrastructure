namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesGetEntityByIndexMethod: BGCodeGenClass.Method
    {
        public BGExtensionClassesGetEntityByIndexMethod(BGAddonCodeGen.InitializationStrategyEnum initStrategy, string metaClass, bool generateMetas)
        {
            Name = "GetEntity";
            isStatic = true;
            ReturnType = metaClass;
            
            Add(new BGCodeGenClass.MethodArg("index", "int"));
            
            var metaProperty = BGExtensionClassesMetaProperty.GetMetaName(initStrategy);
            if(generateMetas) Body = b => b.AppendLine("$.GetEntityTyped(index);", metaProperty); 
            else Body = b => b.AppendLine("return ($) $[index];", metaClass, metaProperty);
        }
    }
}