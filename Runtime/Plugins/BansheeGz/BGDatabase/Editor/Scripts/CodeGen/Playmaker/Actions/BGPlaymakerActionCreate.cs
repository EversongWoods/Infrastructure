using System;

namespace Origine.BGDatabase.Editor
{
    public class BGPlaymakerActionCreate : BGPlaymakerActionWithFields
    {
        public BGPlaymakerActionCreate(BGMetaEntity meta,  BGPlaymakerActionsGenerator generator) 
            : base(meta, generator.GetMetaClass(meta) + "Create", "Create new row", null, null, 
                generator.RepoSettings.CCCreateResetStart, generator.RepoSettings.CCCreateResetEnd, BGPlaymakerRegistry.GetCustomProcessor(meta), true, generator)
        {
            AddAdditionalIndexField(this);

            Add(new BGCodeGenClass.Method("OnEnter", "void", b =>
            {
                AppendNotNull(b, generator.RepoSettings.CCCreateOnEnterStart);

                b.AppendLine("$.NewEntity(new BGMetaEntity.NewEntityContext(___e => {", BGExtensionClassesMeta.MetaPropertyName);
                b.Indent += 1;
                b.AppendLine("var $ = ___e.Index;", VarIndex);
                if(generator.RepoSettings.UseAddonClasses) b.AppendLine("var entity = ($) ___e;", generator.addonCodeGen.GetMetaTypeWithPackage(meta.Name));
                GetAdditionalIndexField(b, VarIndex);
                SetFields(b, meta);
                b.Indent -= 1;
                b.AppendLine("}));");

                Finish(b);

                AppendNotNull(b, generator.RepoSettings.CCCreateOnEnterEnd);
            }) { IsOverride = true });
        }
    }
}