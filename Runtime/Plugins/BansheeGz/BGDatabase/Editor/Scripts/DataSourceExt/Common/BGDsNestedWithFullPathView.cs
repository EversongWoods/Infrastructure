/*
<copyright file="BGDsNestedWithFullPath.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGDsNestedWithFullPathView : BGView
    {
        private readonly BGDsIncludedFieldsTable table;
        public BGDsNestedWithFullPathView(List<string> data, Action onChange)
        {
            table = new BGDsIncludedFieldsTable(null,
                field => BGSyncUtil.IsNestedOwnerRelation(field) && CalculateLevel((BGFieldRelationSingleContract)field) > 1,
                field => data.Contains(field.Id.ToString()),
                (field, value) =>
                {
                    var fieldId = field.Id.ToString();
                    if (value) data.Add(fieldId);
                    else data.RemoveAll(s => s == fieldId);
                    onChange();
                    BGSettingsEditor.FireChange();
                }, theTable => theTable.Add(new BGTableView<BGField>.ColumnInt("Level", field => CalculateLevel((BGFieldRelationSingleContract)field))
                {
                    GetWidth = () => 80
                }));
        }

        private int CalculateLevel(BGFieldRelationSingleContract relation)
        {
            var level = 0;
            while (relation != null && BGSyncUtil.IsNestedOwnerRelation(relation))
            {
                level++;
                if (relation.To is BGMetaNestedContract nested) relation = nested.OwnerRelation;
                else relation = null;
            }
            return level;
        }

        public override void Gui()
        {
            BGEditorUtility.HelpBox("By default the nested table relations, referencing parents, includes only immediate parent row names." +
                                    " If you toggle on 'included' flag for relation with level > 1, all parent names will be included, up to the top level", MessageType.Info);
            table.Gui();
            if (table.Count == 0)
            {
                BGEditorUtility.HelpBox("There are no nested fields in your database", MessageType.Info);
                GUILayout.FlexibleSpace();
            }

        }
    }
}