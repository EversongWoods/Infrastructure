using System;

namespace Origine.BGDatabase.Editor
{
    public class BGPlaymakerActionGetById : BGPlaymakerActionByIdBase
    {
        public BGPlaymakerActionGetById(BGMetaEntity meta, BGPlaymakerActionsGenerator generator) 
            : base(meta, generator.GetMetaClass(meta) + "GetById", "Fetch row data for $ meta from GameRepo database by row's id", 
                generator.RepoSettings.CCGetByIdResetStart, generator.RepoSettings.CCGetByIdResetEnd, 
                BGPlaymakerRegistry.GetCustomProcessor(meta), false, generator)
        {
            AddAdditionalIndexField(this);
            AddNotFoundEvent(this);

            Add(new BGCodeGenClass.Method("OnEnter", "void", b =>
            {
                AppendNotNull(b, generator.RepoSettings.CCGetByIdOnEnterStart);

                GetEntityById(b, meta, false);

                GetAdditionalIndexField(b, VarIndex);

                GetFields(b, meta);

                customProcessor?.OnEnterGetById(generator, b);

                Finish(b);

                AppendNotNull(b, generator.RepoSettings.CCGetByIdOnEnterEnd);
            }) { IsOverride = true });
            
            
      
        }

   
    }
}