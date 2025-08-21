namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesEntityReference : BGCodeGenClass, BGExtensionClassesForMetaObject
    {
        public BGId MetaObjectId { get; }

        public BGExtensionClassesEntityReference(BGMetaEntity meta, string metaClass, string postfix, string extends)
        {
            MetaObjectId = meta.Id;
            ClassName = metaClass + postfix;
            Extends = Generic(extends, metaClass);
            Add(new Attribute("Serializable"));
            meta.Id.ToULongKeys(out var key1, out var key2);
            Add(new Property
            {
                ProperyName = "TargetMetaId",
                Type = "BGId",
                IsOverride = true,
                Getter = b => b.AppendLine("return new BGId($UL,$UL);", key1, key2)
            });
        }
    }
}