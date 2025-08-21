/*
<copyright file="BGTableRow.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public partial class BGTableRow : BGTableEntities
    {
        public BGTableRow(BGMetaEntity meta, BGEntityViewContext context) : this(meta, context, null){}
        public BGTableRow(BGMetaEntity meta, BGEntityViewContext context, EditorWindow window) : base(meta, context, window)
        {
        }

        public override void AddEntity()
        {
            NewEntity().Name = BGEditorUtility.GenerateEntityName(Meta);
        }

        public override BGEntity NewEntity() => Meta.NewEntity();
    }
}