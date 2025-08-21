namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesGetEntityByNameMethod: BGCodeGenClass.Method
    {
        public BGExtensionClassesGetEntityByNameMethod(BGAddonCodeGen.InitializationStrategyEnum initStrategy, string metaClass, bool generateMetas)
        {
            Name = "GetEntity";
            isStatic = true;
            ReturnType = metaClass;
            
            Add(new BGCodeGenClass.MethodArg("entityName", "string"));
            
            var metaProperty = BGExtensionClassesMetaProperty.GetMetaName(initStrategy);
            if(generateMetas) Body = b => b.AppendLine("$.GetEntityTyped(entityName);", metaProperty); 
            else Body = b => b.AppendLine("return ($) $.GetEntity(entityName);", metaClass, metaProperty);
        }
    }
}