/*
<copyright file="BGMetaLocalizationSettings.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    [BGMetaEntity.MetaDescriptor(ManagerType = "Origine.BGDatabase.Editor.BGMetaManagerLocalizationSettings")]
    public partial class BGMetaLocalizationSettings : BGMetaEntityWithEntities<BGEntity>
    {
        public const ushort CodeType = 3;

        public BGMetaLocalizationSettings(BGRepo repo, string name) : base(repo, name)
        {
        }

        internal BGMetaLocalizationSettings(BGRepo repo, BGId id, string name) : base(repo, id, name)
        {
        }


        //================================================================================================
        //                                              Factory
        //================================================================================================
        protected override Func<BGRepo, BGId, string, BGMetaEntity> CreateMetaFactory()
        {
            return (repo, id, name) => new BGMetaLocalizationSettings(repo, id, name);
        }

        public override ushort TypeCode => CodeType;

        //================================================================================================
        //                                              Misc
        //================================================================================================
        public override bool IsManagingItsOwnEntities => true;

        public override bool SupportPartitioningField => false;
    }
}