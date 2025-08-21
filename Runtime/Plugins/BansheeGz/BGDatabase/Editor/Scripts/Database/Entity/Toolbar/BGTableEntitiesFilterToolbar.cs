/*
<copyright file="BGTableEntitiesFilterToolbar.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGTableEntitiesFilterToolbar: BGTableEntitiesToolbarA
    {
        public BGTableEntitiesFilterToolbar(BGTableEntities table) : base(table, BGSettingsEditor.Model.TBFilterFolded)
        {
        }

        protected override void MyGui()
        {
            table.TextFilter.Gui();
        }

        protected override void SetFolded(bool value)
        {
            BGSettingsEditor.Model.TBFilterFolded = value;
            BGSettingsEditor.FireChange();
        }
    }
}