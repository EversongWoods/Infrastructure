
namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesOptimizationMetaClass : BGCodeGenClass
    {
        private readonly BGMetaEntity meta;
        private readonly bool isNested;
        private readonly BGAddonCodeGen addon;

        private BGExtensionClassesOptimizationMetaClass(BGAddonCodeGen addon, BGMetaEntity meta)
        {
            this.meta = meta;
            this.addon = addon;
            IsSealed = true;
            ClassName = BGAddonCodeGen.MetaClassPrefix + meta.Name;
            Add(new Attribute("Preserve"));
        }

        public BGExtensionClassesOptimizationMetaClass(BGAddonCodeGen addon, BGMetaRowContract row) : this(addon, (BGMetaEntity)row) => Init();
        public BGExtensionClassesOptimizationMetaClass(BGAddonCodeGen addon, BGMetaNestedContract nested) : this(addon, (BGMetaEntity)nested)
        {
            isNested = true;
            Init();
        }

        private void Init()
        {
            var metaClass = addon.GetMetaType(meta.Name);
            Extends = isNested ? $"BGMetaNestedEB<{metaClass}>" : $"BGMetaRowEB<{metaClass}>";
            Add(new Constructor(new MethodArg("repo", "BGRepo"), new MethodArg("id", "BGId"), new MethodArg("name", "string"))
            {
                AccessLevel = AccessLevel.Private,
                Extends = "base(repo, id, name)" 
            });
        }
    }
}