/*
<copyright file="BGMetaManagerNested.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public partial class BGMetaManagerNested : BGMetaManagerA
    {
        //================================================================================================
        //                                              Meta
        //================================================================================================

        public override string MetaTypeName => "Nested";

        public override string CanBeDeleted => "Nested meta can not be deleted directly. Delete nested field to delete this meta.";

        public override BGPaneMeta GetMetaView(BGMetaEntity meta) => new BGPaneNestedMeta((BGMetaNested)meta);

        public override void PostProcess(BGTreeViewMeta metaTree) => metaTree.ForEachRoot(node => node.Parent = metaTree.Find(meta => Equals(meta, ((BGMetaNested)node.Model).Owner)), node => node.Model is BGMetaNested);


        //================================================================================================
        //                                              Entity
        //================================================================================================

        public override BGView GetEntityView(BGMetaEntity meta, BGEntityViewContext entityViewContext) => throw new NotImplementedException("Nested should not show up in the objects list");

        public override EntityChoser GetEntityChoser(BGMetaEntity meta) => new BGEntityNestedChoser(meta);
    }
}