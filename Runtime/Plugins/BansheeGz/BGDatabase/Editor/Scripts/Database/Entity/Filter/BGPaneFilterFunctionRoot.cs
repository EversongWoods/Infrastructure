/*
<copyright file="BGPaneFilterFunctionRoot.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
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
        // private int sortFieldIndex;

        public BGPaneFilterFunctionRoot(BGFilterFunctionRoot root, Action<BGFilterFunctionA> onStructureChanged) : base(root, onStructureChanged)
        {
            this.root = root;
            sortFieldsTable = new BGTableViewFilterSortFields(root);
        }

        protected override void OnGui()
        {
            /*
            var meta = root.Meta;
            var notAddedFields = new List<string>();
            meta.ForEachField(field =>
            {
                if (root.SortFields.Find(sortField => sortField.FieldId == field.Id) != null) return;
                if (!typeof(IComparable).IsAssignableFrom(field.ValueType) && !root.SupportAsSortField(field)) return;
                notAddedFields.Add(field.Name);
            });
            */
            BGEditorUtility.Horizontal(() =>
            {
                if (BGEditorUtility.Button("Add Sort Field"))
                {
                    var listView =new BGFBFieldsList(root.Meta, null, f =>
                    {
                        if (root.SortFields.Find(sortField => sortField.FieldId == f.Id) != null) return false;
                        if (!typeof(IComparable).IsAssignableFrom(f.ValueType) && !root.SupportAsSortField(f)) return false;
                        return true;
                    });
                    listView.OnSelect = f =>
                    {
                        if (f != null) root.SortFields.Add(new BGFilterFunctionRoot.SortField { FieldId = f.TargetField.Id });
                        listView.Close();
                    };
                    BGPopup.Popup("Choose a field", 400, BGEditorDataBinderFieldGo.DefaultListHeight, popup => listView.Gui(popup));
                }                    
            });
            sortFieldsTable.Gui();
        }
    }
}