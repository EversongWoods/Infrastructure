/*
<copyright file="BGTableEntitiesSelectToolbar.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGTableEntitiesSelectToolbar : BGTableEntitiesToolbarA
    {
        public BGTableEntitiesSelectToolbar(BGTableEntities table) : base(table, BGSettingsEditor.Model.TBSelectFolded)
        {
        }

        protected override void MyGui()
        {
            using (BGUsingEditor.DisableGUI(table.DataProtectionUi.PaintEnabled)) table.EntitySelection.Gui(table);
        }

        protected override void SetFolded(bool value)
        {
            BGSettingsEditor.Model.TBSelectFolded = value;
            BGSettingsEditor.FireChange();
        }
    }
}