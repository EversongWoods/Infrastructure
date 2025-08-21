/*
<copyright file="BGDsFormulaByValueView.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGDsFormulaByValueView: BGView
    {
        private readonly BGDsIncludedFieldsTable table;
        public BGDsFormulaByValueView(List<string> data, Action onChange)
        {
            table = new BGDsIncludedFieldsTable(null,
                BGSyncUtil.IsFormulaField,
                field => data.Contains(field.Id.ToString()),
                (field, value) =>
                {
                    var fieldId = field.Id.ToString();
                    if (value) data.Add(fieldId);
                    else data.RemoveAll(s => s == fieldId);
                    onChange();
                    BGSettingsEditor.FireChange();
                }, null);
        }

        public override void Gui()
        {
            BGEditorUtility.HelpBox("By default the formula fields (calculated and programmable), exports the formula if it exists." +
                                    " If you toggle on 'included' flag for such fields, calculated value will be exported (this value will be ignored on import)", MessageType.Info);
            table.Gui();
            if (table.Count == 0)
            {
                BGEditorUtility.HelpBox("There are no formula fields in your database", MessageType.Info);
                GUILayout.FlexibleSpace();
            }
        }
    }
}