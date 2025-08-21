/*
<copyright file="BGMetaToolDuplicate.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMetaToolDuplicate : BGMetaToolA
    {
        public override string Name => "Duplicate";
        public override bool Comply(BGMetaEntity meta) => meta is BGMetaRowContract;

        public override void Run(BGMetaEntity meta, Vector2 currentMousePosition)
        {
            var newName = BGUtil.DuplicateMetaName(meta);
            var copyRows = false;
            BGPopup.Popup("Duplicate meta", 320, 100, popup =>
            {
                newName = EditorGUILayout.TextField("Meta name", newName, BGStyle.Editor_textField);
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Label("Copy rows", (int)EditorGUIUtility.labelWidth);
                    copyRows = GUILayout.Toggle(copyRows, "", BGStyle.Editor_toggle);
                });
                BGEditorUtility.Horizontal(() =>
                {
                    GUILayout.FlexibleSpace();
                    if (GUILayout.Button("Duplicate", BGStyle.Button))
                    {
                        BGMetaEntity duplicateMeta = null;
                        if (BGEditorUtility.CatchException(() => duplicateMeta = ((BGMetaRowContract)meta).Duplicate(newName, copyRows))) return;
                        popup.Close();
                        RefreshStructure(duplicateMeta);
                    }
                });
            }, null, () => currentMousePosition);
        }
    }
}