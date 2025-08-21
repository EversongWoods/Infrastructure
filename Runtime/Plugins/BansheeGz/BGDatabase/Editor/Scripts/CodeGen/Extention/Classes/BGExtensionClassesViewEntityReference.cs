namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesViewEntityReference : BGCodeGenClass, BGExtensionClassesForMetaObject
    {
        public BGId MetaObjectId { get; }

        public BGExtensionClassesViewEntityReference(BGMetaView view, string viewClass, string postfix)
        {
            MetaObjectId = view.Id;
            ClassName = viewClass + postfix;
            Extends = Generic( "BGViewEntityReference", viewClass);
            Add(new Attribute("Serializable"));
            view.Id.ToULongKeys(out var key1, out var key2);
            Add(new Property
            {
                ProperyName = "ViewIdConstraint",
                Type = "BGId",
                IsOverride = true,
                Getter = b => b.AppendLine("return new BGId($UL,$UL);", key1, key2)
            });
        }
    }
}