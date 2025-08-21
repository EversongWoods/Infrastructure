/*
<copyright file="BGMetaToolReorder.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMetaToolReorder : BGMetaToolPopupA
    {
        public override string Name => "Reorder metas";
        protected override Vector2 Size => new Vector2(400, 400);
        private BGReorderMetasTable table;
        protected override void Gui(BGPopup popup, BGMetaEntity meta)
        {
            if (table == null)
            {
                table = new BGReorderMetasTable(() => RefreshStructure(null))
                {
                    HeightProvider = () => 400
                };
            }
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label(
                    new GUIContent("Order for GUI",
                        "Metas order affects the order, metas are shown under Database or Configuration tabs (and in some other places) "),
                    (int)EditorGUIUtility.labelWidth);
                var newOrder = (BGSettingsEditorModel.MetaOrderEnum)EditorGUILayout.EnumPopup(BGSettingsEditor.Model.MetasOrder, BGStyle.Editor_MiniPopup);
                if (BGSettingsEditor.Model.MetasOrder != newOrder)
                {
                    BGSettingsEditor.Model.MetasOrder = newOrder;
                    BGSettingsEditor.FireChange();
                    RefreshStructure(null);
                }
            });
            table.Gui();
        }
    }
}