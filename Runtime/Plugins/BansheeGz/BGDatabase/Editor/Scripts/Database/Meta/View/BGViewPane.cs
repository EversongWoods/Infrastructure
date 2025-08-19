/*
<copyright file="BGViewPane.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGViewPane : BGVerticalPane
    {
        private static int currentTab = 0;

        private readonly BGMetaView view;
        private readonly BGTabbedViewCompact tabs;
        private readonly BGTableMetaFields fieldsTable;

        private int fields = -1;
        private int tables = -1;
        private int incomingRelations = -1;

        public BGViewPane(BGMetaView view)
        {
            this.view = view;
            
            Add(new DefaultView(() =>
            {
                BGPaneMeta.ShowId(view);
                BGPaneMeta.EditMetaName(view);

            }));
            
            fieldsTable = new BGTableMetaFields(view.DelegateMeta);
            RemoveColumn(fieldsTable, "Required");
            RemoveColumn(fieldsTable, "Is name?");
            RemoveColumn(fieldsTable, "Default value");
            RemoveColumn(fieldsTable, "Addon");
            fieldsTable.OnAdd = () => BGNewFieldManager.Open(fieldsTable, view.DelegateMeta, BGMetaView.IsFieldTypeSupported);

            tabs = new BGTabbedViewCompact(new string[] { "", "", "Parameters", "" }, new BGView[]
            {
                fieldsTable,
                new BGViewMappingTable(view),
                new DefaultView(ShowParameters),
                new BGTableMetaRelationsIn(() => view.RelationsInbound.Cast<BGObjectWithNameI>().ToList()),
            }){ExpandHeight = true};
            Add(tabs);
            tabs.SelectedTab = currentTab;
            tabs.OnChange += () => currentTab = tabs.SelectedTab;
        }


        private void ShowParameters()
        {
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Comment", 60);
                view.Comment = EditorGUILayout.TextArea(view.Comment, 
                    new GUIStyle(BGStyle.Editor_textArea) { stretchHeight = true, stretchWidth = true }, 
                    GUILayout.Height(42));
            });
        }

        public override void Gui()
        {
            Check(view.DelegateMeta.CountFields, ref fields, "Fields", 0);
            Check(view.Mappings.MappingsCount, ref tables, "Mappings", 1);
            Check(view.RelationsInbound.Count, ref incomingRelations, "Incoming relations", 3);
            base.Gui();
        }

        private void Check(int actualNumber, ref int currentValue, string label, int index)
        {
            if (actualNumber == currentValue) return;
            currentValue = actualNumber;
            tabs.Options[index].text = GetHeader(label, currentValue);
        }

        private static void RemoveColumn(BGTableMetaFields table, string name)
        {
            var columnToRemove = table.FindColumn(column => name.Equals(column.Name));
            table.Delete(columnToRemove);
        }

        private static string GetHeader(string baseName, int count) => baseName + " [" + count + "]";
    }
}