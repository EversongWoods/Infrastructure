/*
<copyright file="BGMetaManagerLocalization.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGMetaManagerLocalization : BGMetaManagerLocalizationA
    {
        //================================================================================================
        //                                              Meta
        //================================================================================================

        public override string MetaTypeName => BGLocalizationDna.FieldLocales;


        public override BGPaneMeta GetMetaView(BGMetaEntity meta) => new BGPaneLocalizationMeta((BGMetaLocalization)meta, true, true);

        //================================================================================================
        //                                              Entity
        //================================================================================================

        public override BGView GetEntityView(BGMetaEntity meta, BGEntityViewContext context) => new BGTableLocalization((BGMetaLocalization)meta, context);

        protected override AddHandler NewAddHandler() => new LocalizationAddHandler();

        protected class LocalizationAddHandler : LocalizationAddHandlerA
        {
            public override BGMetaEntity AddMeta(string name) => new BGMetaLocalization(BGRepo.I, name, Fields[fieldTypeIndex]);
        }
    }
}