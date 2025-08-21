/*
<copyright file="BGTableEntitiesPagerToolbar.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGTableEntitiesPagerToolbar : BGTableEntitiesToolbarA
    {
        public BGTableEntitiesPagerToolbar(BGTableEntities table) : base(table, BGSettingsEditor.Model.TBPageFolded)
        {
        }

        protected override void MyGui()
        {
            table.Pager.Gui();
        }

        protected override void SetFolded(bool value)
        {
            BGSettingsEditor.Model.TBPageFolded = value;
            BGSettingsEditor.FireChange();

        }
    }
}