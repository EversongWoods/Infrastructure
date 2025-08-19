/*
<copyright file="BGFieldManagerBool.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerBool : BGFieldManagerInlinedA<bool>
    {
        protected override bool ShowEditor(bool value, BGFieldViewContext fieldContext)
        {
            return Show(value, fieldContext);
        }

        public static bool Show(bool value, BGFieldViewContext fieldContext)
        {
            return GUILayout.Toggle(value, "", fieldContext.Last ? BGStyle.CellToggle : BGStyle.CellToggleLB, fieldContext.Options);
        }
    }
}