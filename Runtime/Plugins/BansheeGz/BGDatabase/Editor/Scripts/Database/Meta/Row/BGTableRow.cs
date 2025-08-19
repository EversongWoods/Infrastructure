/*
<copyright file="BGTableRow.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGTableRow : BGTableEntities
    {
        public BGTableRow(BGMetaRow meta, BGEntityViewContext context) : base(meta, context)
        {
            OnAdd = () => NewEntity().Name = BGEditorUtility.GenerateEntityName(meta);
        }

        protected override BGEntity NewEntity() => Meta.NewEntity();
    }
}