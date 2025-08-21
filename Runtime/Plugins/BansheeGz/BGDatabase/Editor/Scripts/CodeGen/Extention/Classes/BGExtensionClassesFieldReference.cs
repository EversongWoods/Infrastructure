namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesFieldReference : BGCodeGenClass, BGExtensionClassesForMetaObject
    {
        public BGId MetaObjectId { get; }

        public BGExtensionClassesFieldReference(BGMetaEntity meta, string metaClass, string postfix)
        {
            MetaObjectId = meta.Id;
            ClassName = metaClass + postfix;
            Extends = "BGFieldReference";
            Add(new Attribute("Serializable"));
            meta.Id.ToULongKeys(out var key1, out var key2);
            Add(new Property
            {
                ProperyName = "MetaIdConstraint",
                Type = "BGId",
                IsOverride = true,
                Getter = b => b.AppendLine("return new BGId($UL,$UL);", key1, key2)
            });
        }
    }
}