/*
<copyright file="BGMetaManagerRow.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGMetaManagerRow : BGMetaManagerA
    {
        //================================================================================================
        //                                              Meta
        //================================================================================================
        public override string MetaTypeName => "Row";


        public override BGPaneMeta GetMetaView(BGMetaEntity meta) => new BGPaneEntityMeta(meta);

        //================================================================================================
        //                                              Entity
        //================================================================================================

        public override BGView GetEntityView(BGMetaEntity meta, BGEntityViewContext entityViewContext) => new BGTableRow(meta, entityViewContext);
    }
}