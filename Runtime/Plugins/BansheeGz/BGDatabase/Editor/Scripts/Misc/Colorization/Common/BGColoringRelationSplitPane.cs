/*
<copyright file="BGColoringRelationSplitPane.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGColoringRelationSplitPane: BGSplitPane<BGColoringRelationList, BGColoringRelationPane>
    {
        public BGColoringModelCell model;
        public BGMetaEntity meta;
        internal BGColoringRelationSplitPane(BGColoringModelCell model, BGMetaEntity meta) : base(null, null)
        {
            this.model = model;
            this.meta = meta;
            var list = new BGColoringRelationList( meta);
            LeftView = list;
            RightView = new BGColoringRelationPane(list, model);
            SetLeftWidth(160);
        }
    }
}