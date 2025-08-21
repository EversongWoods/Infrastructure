using System;

namespace Origine.BGDatabase
{
    [MetaDescriptor(Name = "row", ManagerType = "Origine.BGDatabase.Editor.BGMetaManagerRow")]
    public abstract class BGMetaRowEB<T> : BGMetaRow<T>, BGMetaEntityEB<T>, BGMetaReplacementI where T : BGEntity
    {
        //for existing
        protected BGMetaRowEB(BGRepo repo, BGId id, string name) : base(repo, id, name)
        {
        }

        public Type ReplacementForMeta => typeof(BGMetaRow);
    }
}