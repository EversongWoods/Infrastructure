/*
<copyright file="BGExtensionClassesMetaNested.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGExtensionClassesGenerator.MetaBuilder(MetaType = typeof(BGMetaNested))]
    public partial class BGExtensionClassesMetaNested : BGExtensionClassesMeta
    {
        public override void Init(BGExtensionClassesGenerator generator, BGMetaEntity meta)
        {
            base.Init(generator, meta);

            var metaClass = generator.GetMetaClass(meta);
            var nestedMeta = (BGMetaNested)meta;
            //============================== New entity
            if (!generator.Readonly && !meta.UserDefinedReadonly)
            {
                Add(new Method("NewEntity", metaClass,
                        b =>
                        {
                            b.AppendLine("return ($) $.NewEntity(owner);", metaClass, MetaPropertyName);
                        },
                        new MethodArg("owner", generator.GetMetaClass(nestedMeta.Owner))
                    ) { isStatic = true }
                );
                Add(new Method("NewEntity", metaClass,
                        b =>
                        {
                            b.AppendLine("return ($) $.NewEntity(owner, entityId);", metaClass, MetaPropertyName);
                        }, new MethodArg("owner", generator.GetMetaClass(nestedMeta.Owner)), new MethodArg("entityId", "BGId")
                    )
                    { isStatic = true });
                Add(new Method("NewEntity", metaClass,
                    b =>
                    {
                        b.AppendLine("return ($) $.NewEntity(owner, new BGMetaEntity.NewEntityContext(entity => callback(($)entity)));", metaClass, MetaPropertyName, metaClass);
                    }, new MethodArg("owner", generator.GetMetaClass(nestedMeta.Owner)), new MethodArg("callback", GenericAction(metaClass))) { isStatic = true });

            }
        }

        public override object Clone()
        {
            return new BGExtensionClassesMetaNested();
        }
    }
}