using System;

namespace Origine.BGDatabase.Editor
{
    public class BGPlaymakerActionGetByIndex : BGPlaymakerActionByIndexBase
    {
        public BGPlaymakerActionGetByIndex(BGMetaEntity meta, BGPlaymakerActionsGenerator generator) 
            : base(meta, generator.GetMetaClass(meta) + "GetByIndex", 
                "Fetch row data for $ meta from GameRepo database by row's index", 
                generator.RepoSettings.CCGetByIndexResetStart, generator.RepoSettings.CCGetByIndexResetEnd, 
                BGPlaymakerRegistry.GetCustomProcessor(meta), false, generator)
        {
            AddAdditionalIdField(this);
            AddNotFoundEvent(this);

            Add(new BGCodeGenClass.Method("OnEnter", "void", b =>
            {
                AppendNotNull(b, generator.RepoSettings.CCGetByIndexOnEnterStart);

                GetEntityByIndex(b, meta, true);

                GetAdditionalIdFieldUsingMeta(b);

                GetFields(b, meta);

                customProcessor?.OnEnterGetByIndex(generator, b);

                Finish(b);

                AppendNotNull(b, generator.RepoSettings.CCGetByIndexOnEnterEnd);
            }) { IsOverride = true });
        }
    }
}