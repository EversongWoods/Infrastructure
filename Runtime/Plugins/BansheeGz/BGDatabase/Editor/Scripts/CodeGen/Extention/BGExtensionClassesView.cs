/*
<copyright file="BGExtensionClassesView.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesView : BGCodeGenInterface, BGExtensionClassesForMetaObject
    {
        public BGId MetaObjectId { get; private set; }
        public BGExtensionClassesView(BGExtensionClassesGenerator generator, BGMetaView view, BGCodeGenClasses classes)
        {
            MetaObjectId = view.Id;
            InterfaceName = generator.Addon.GetMetaType(view.Name);
            IsPartial = true;
            Extends = new[] { "BGAbstractEntityI" };
            Comment = view.Comment;

            view.DelegateMeta.ForEachField(field =>
            {
                var fieldBuilder = BGExtensionClassesMeta.GetFieldBuilder(field, generator);
                Add(new Property(
                        generator.GetFieldName(field),
                        fieldBuilder.Type,
                        generator.IsReadonly(field) ? Property.PropertyTypeEnum.GetOnly : Property.PropertyTypeEnum.GetSet
                    )
                    {
                        Comment = field.Comment
                    }
                );
            });

            var includedMetas = view.Mappings.IncludedMetas;
            foreach (var metaId in includedMetas)
            {
                var meta = generator.Addon.Repo.GetMeta(metaId);
                if (meta == null) continue;
                var metaClassName = generator.GetMetaClass(meta);
                var metaClass = classes.GetClass(metaClassName);
                if (metaClass == null) continue;
                metaClass.Add(this);
            }
            
            BGExtensionClassesAddressables.AddTo(this, view, generator.GetFieldName, "Index", "Id");
        }
    }
}