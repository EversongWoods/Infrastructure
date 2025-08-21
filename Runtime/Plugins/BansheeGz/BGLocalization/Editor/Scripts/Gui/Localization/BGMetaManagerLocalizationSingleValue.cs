/*
<copyright file="BGMetaManagerLocalizationSingleValue.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGMetaManagerLocalizationSingleValue : BGMetaManagerLocalizationA
    {
        //================================================================================================
        //                                              Meta
        //================================================================================================

        public override string MetaTypeName => "Locale-S";


        public override BGPaneMeta GetMetaView(BGMetaEntity meta) => new BGPaneLocalizationMeta((BGMetaLocalizationSingleValue)meta, false, false);

        //================================================================================================
        //                                              Entity
        //================================================================================================

        public override BGView GetEntityView(BGMetaEntity meta, BGEntityViewContext context) => new BGTableLocalization((BGMetaLocalizationSingleValue)meta, context);

        protected override AddHandler NewAddHandler() => new LocalizationSingleValueAddHandler();

        protected class LocalizationSingleValueAddHandler : LocalizationAddHandlerA
        {
            public override BGMetaEntity AddMeta(string name) => new BGMetaLocalizationSingleValue(BGRepo.I, name, Fields[fieldTypeIndex]);
        }
    }
}