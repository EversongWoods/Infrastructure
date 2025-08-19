/*
<copyright file="BGPaneFilterFunctionRoot.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPaneFilterFunctionRoot : BGPaneFilterFunctionGroup
    {
        private readonly BGTableViewFilterSortFields sortFieldsTable;
        private readonly BGFilterFunctionRoot root;
        private int sortFieldIndex;

        public BGPaneFilterFunctionRoot(BGFilterFunctionRoot root, Action<BGFilterFunctionA> onStructureChanged) : base(root, onStructureChanged)
        {
            this.root = root;
            sortFieldsTable = new BGTableViewFilterSortFields(root);
        }

        protected override void OnGui()
        {
            var meta = root.Meta;
            var notAddedFields = new List<string>();
            meta.ForEachField(field =>
            {
                if (root.SortFields.Find(sortField => sortField.FieldId == field.Id) != null) return;
                if (!typeof(IComparable).IsAssignableFrom(field.ValueType) && !root.SupportAsSortField(field)) return;
                notAddedFields.Add(field.Name);
            });
            BGEditorUtility.Horizontal(() =>
            {
                sortFieldIndex = EditorGUILayout.Popup("Sort fields", sortFieldIndex, notAddedFields.ToArray(), BGStyle.Editor_MiniPopup);
                if (BGEditorUtility.Button("Add Sort Field"))
                    if (notAddedFields.Count > sortFieldIndex)
                    {
                        root.SortFields.Add(new BGFilterFunctionRoot.SortField { FieldId = meta.GetField(notAddedFields[sortFieldIndex]).Id });
                        GUIUtility.ExitGUI();
                    }
            });
            sortFieldsTable.Gui();
        }
    }
}