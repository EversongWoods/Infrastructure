/*
<copyright file="BGExtensionClassesView.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesView : BGCodeGenInterface
    {
        public BGExtensionClassesView(BGExtensionClassesGenerator generator, BGMetaView view, BGCodeGenClasses classes)
        {
            InterfaceName = generator.Addon.GetMetaType(view.Name);
            IsPartial = true;
            Extends = new[] { "BGAbstractEntityI" };
            Comment = view.Comment;

            view.DelegateMeta.ForEachField(field =>
            {
                var fieldBuilder = BGExtensionClassesMeta.GetFieldBuilder(field.GetType(), field, generator.GetFieldName(field), generator);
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
        }
    }
}