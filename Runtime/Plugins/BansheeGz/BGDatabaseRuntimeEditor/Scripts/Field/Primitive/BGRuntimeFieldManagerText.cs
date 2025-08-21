/*
<copyright file="BGRuntimeFieldManagerText.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldTextContract))]
    public class BGRuntimeFieldManagerText : BGRuntimeFieldManagerWithButton
    {
        protected override void OnClick(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer) => Popup(context, cellPointer);

        public static void Popup(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer) 
        {
            var value = "" + cellPointer.Value;
            var focus = new BGTransferFocus();
            var pos = Vector2.zero;
            BGRuntimeDatabaseEditor.Popup(340, 240, "Set value", () =>
            {
                // TextField(ref value, context.DefaultPopupControlStyle);
                pos = GUILayout.BeginScrollView(pos, true, true, GUILayout.Width(320), GUILayout.Height(200));
                focus.Start();
                value = GUILayout.TextArea(value, GUI.skin.textArea, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
                focus.End();
                GUILayout.EndScrollView();
                return false;
            }, () => cellPointer.Value = value);
        }
    }
}