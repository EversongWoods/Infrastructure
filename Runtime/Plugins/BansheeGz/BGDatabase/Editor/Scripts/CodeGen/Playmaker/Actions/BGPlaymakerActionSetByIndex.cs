using System;

namespace Origine.BGDatabase.Editor
{
    public class BGPlaymakerActionSetByIndex : BGPlaymakerActionByIndexBase
    {
        public BGPlaymakerActionSetByIndex(BGMetaEntity meta, BGPlaymakerActionsGenerator generator) 
            : base(meta, generator.GetMetaClass(meta) + "SetByIndex", 
                "Set row data for $ meta from GameRepo database by row's index", 
                generator.RepoSettings.CCSetByIndexResetStart,  generator.RepoSettings.CCSetByIndexResetEnd, 
                null, true, generator)
        {

            Add(new BGCodeGenClass.Method("OnEnter", "void", b =>
            {
                AppendNotNull(b, generator.RepoSettings.CCSetByIndexOnEnterStart);

                GetEntityByIndex(b, meta, false);

                SetFields(b, meta);

                Finish(b);

                AppendNotNull(b, generator.RepoSettings.CCSetByIndexOnEnterEnd);
            }) { IsOverride = true });

        }
    }
}