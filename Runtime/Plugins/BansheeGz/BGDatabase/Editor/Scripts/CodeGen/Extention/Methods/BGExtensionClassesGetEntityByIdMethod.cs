namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesGetEntityByIdMethod : BGCodeGenClass.Method
    {
        public BGExtensionClassesGetEntityByIdMethod(BGAddonCodeGen.InitializationStrategyEnum initStrategy, string metaClass, bool generateMetas)
        {
            Name = "GetEntity";
            isStatic = true;
            ReturnType = metaClass;
            
            Add(new BGCodeGenClass.MethodArg("entityId", "BGId"));
            
            var metaProperty = BGExtensionClassesMetaProperty.GetMetaName(initStrategy);
            if(generateMetas) Body = b => b.AppendLine("$.GetEntityTyped(entityId);", metaProperty); 
            else Body = b => b.AppendLine("return ($) $.GetEntity(entityId);", metaClass, metaProperty);

            /*
            Add(new Method("GetEntity", metaClass,
                b => b.AppendLine("return ($) $.GetEntity(entityId);", metaClass, MetaPropertyName),
                new MethodArg("entityId", "BGId")) { isStatic = true });
                */

        }
    }
}