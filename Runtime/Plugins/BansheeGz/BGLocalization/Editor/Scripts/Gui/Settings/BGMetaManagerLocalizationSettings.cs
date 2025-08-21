/*
<copyright file="BGMetaManagerLocalizationSettings.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGMetaManagerLocalizationSettings : BGMetaManagerA
    {
        //================================================================================================
        //                                              Meta
        //================================================================================================

        public override BGPaneMeta GetMetaView(BGMetaEntity meta)
        {
            return new BGPaneEntityMeta((BGMetaLocalizationSettings)meta);
        }

        //================================================================================================
        //                                              Entity
        //================================================================================================

        public override BGView GetEntityView(BGMetaEntity meta, BGEntityViewContext context)
        {
            return new BGPaneLocalizationSettings((BGMetaLocalizationSettings)meta, context);
        }
    }
}