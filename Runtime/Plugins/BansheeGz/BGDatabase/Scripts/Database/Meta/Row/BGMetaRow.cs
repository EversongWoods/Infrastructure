/*
<copyright file="BGMetaRow.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// meta for row. 
    /// </summary>
    [MetaDescriptor(Name = "row", ManagerType = "Origine.BGDatabase.Editor.BGMetaManagerRow")]
    public partial class BGMetaRow : BGMetaRow<BGEntity>
    {
        //for new models
        public BGMetaRow(BGRepo repo, string name) : base(repo, name)
        {
        }

        //for existing
        internal BGMetaRow(BGRepo repo, BGId id, string name) : base(repo, id, name)
        {
        }
    }

    public abstract class BGMetaRow<T> : BGMetaEntityWithEntities<T>, BGMetaRowContract where T : BGEntity
    {
        public const ushort CodeType = 1;
        public override ushort TypeCode => CodeType;
        protected BGMetaRow(BGRepo repo, string name) : base(repo, name)
        {
        }

        protected BGMetaRow(BGRepo repo, BGId id, string name) : base(repo, id, name)
        {
        }
        //================================================================================================
        //                                              Duplication
        //================================================================================================
        /// <summary>
        /// duplicate this table, optionally copy all data
        /// </summary>
        public BGMetaRow Duplicate(string newMetaName, bool copyData) => new BGMetaRowDuplication(this, newMetaName, copyData).Execute();

        //================================================================================================
        //                                              Factory
        //================================================================================================
        protected override Func<BGRepo, BGId, string, BGMetaEntity> CreateMetaFactory() => (repo, id, name) => new BGMetaRow(repo, id, name);

    }
}