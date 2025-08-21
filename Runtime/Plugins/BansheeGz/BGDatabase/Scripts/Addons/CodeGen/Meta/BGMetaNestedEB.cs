using System;

namespace Origine.BGDatabase
{
    [MetaDescriptor(Name = "nested", ManagerType = "Origine.BGDatabase.Editor.BGMetaManagerNested", SkipInList = true)]
    public abstract class BGMetaNestedEB<T> : BGMetaNested<T>, BGMetaReplacementI where T : BGEntity
    {
        //for existing
        protected BGMetaNestedEB(BGRepo repo, BGId id, string name) : base(repo, id, name)
        {
        }

        public Type ReplacementForMeta => typeof(BGMetaNested);
    }
}