using System;

namespace Origine.BGDatabase.Editor
{
    public class BGPlaymakerActionSetByName : BGPlaymakerActionByNameBase
    {
        public BGPlaymakerActionSetByName(BGMetaEntity meta, BGPlaymakerActionsGenerator generator) 
            : base(meta, generator.GetMetaClass(meta) + "SetByName", 
                "Set row data for $ meta from GameRepo database by row's name", 
                generator.RepoSettings.CCSetByNameResetStart, generator.RepoSettings.CCSetByNameResetEnd, 
                null, true, generator)
       {

            Add(new BGCodeGenClass.Method("OnEnter", "void", b =>
            {
                AppendNotNull(b, generator.RepoSettings.CCSetByNameOnEnterStart);


                GetEntityByName(b, meta, true);

                SetFields(b, meta);

                Finish(b);

                AppendNotNull(b, generator.RepoSettings.CCSetByNameOnEnterEnd);
            }) { IsOverride = true });

        }
    }
}