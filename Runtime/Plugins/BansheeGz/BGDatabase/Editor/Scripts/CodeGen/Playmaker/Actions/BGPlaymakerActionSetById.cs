using System;

namespace Origine.BGDatabase.Editor
{
    public class BGPlaymakerActionSetById : BGPlaymakerActionByIdBase
    {
        public BGPlaymakerActionSetById(BGMetaEntity meta, BGPlaymakerActionsGenerator generator) 
            : base(meta, generator.GetMetaClass(meta) + "SetById", 
                "Set row data for $ meta from GameRepo database by row's id", 
                generator.RepoSettings.CCSetByIdResetStart, generator.RepoSettings.CCSetByIdResetEnd, 
                null, true, generator)
        {
            Add(new BGCodeGenClass.Method("OnEnter", "void", b =>
            {
                AppendNotNull(b, generator.RepoSettings.CCSetByIdOnEnterStart);

                GetEntityById(b, meta, true);

                SetFields(b, meta);

                Finish(b);

                AppendNotNull(b, generator.RepoSettings.CCSetByIdOnEnterEnd);
            }) { IsOverride = true });
        }
    }
}