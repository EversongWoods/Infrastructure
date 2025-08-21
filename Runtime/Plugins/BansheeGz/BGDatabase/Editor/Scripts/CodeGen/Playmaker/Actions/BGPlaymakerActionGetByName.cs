using System;

namespace Origine.BGDatabase.Editor
{
    public class BGPlaymakerActionGetByName : BGPlaymakerActionByNameBase
    {
        public BGPlaymakerActionGetByName(BGMetaEntity meta, BGPlaymakerActionsGenerator generator) 
            : base(meta, generator.GetMetaClass(meta) + "GetByName", 
                "Fetch row data for $ meta from GameRepo database by row's name", 
                generator.RepoSettings.CCGetByNameResetStart, generator.RepoSettings.CCGetByNameResetEnd, 
                BGPlaymakerRegistry.GetCustomProcessor(meta), false, generator)
        {

            AddAdditionalIndexField(this);
            AddAdditionalIdField(this);
            AddNotFoundEvent(this);

            Add(new BGCodeGenClass.Method("OnEnter", "void", b =>
            {
                AppendNotNull(b, generator.RepoSettings.CCGetByNameOnEnterStart);


                GetEntityByName(b, meta, false);

                GetAdditionalIndexField(b, VarIndex);
                GetAdditionalIdField(b);

                GetFields(b, meta);

                customProcessor?.OnEnterGetByName(generator, b);

                Finish(b);

                AppendNotNull(b, generator.RepoSettings.CCGetByNameOnEnterEnd);
            }) { IsOverride = true });
        }
    }
}