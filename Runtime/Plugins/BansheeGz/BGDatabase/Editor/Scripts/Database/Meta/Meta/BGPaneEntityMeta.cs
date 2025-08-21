/*
<copyright file="BGPaneEntityMeta.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGPaneEntityMeta : BGPaneMeta
    {
        private static int currentTab = 0;

        private readonly BGMetaEntity meta;

        private BGTableMetaFields fieldsTable;
        private BGTabbedViewCompact tabs;


        private int fields = -1;
        private int keys = -1;
        private int indexes = -1;
        private int incomingRelations = -1;
        protected BGTableMetaFields FieldsTable => fieldsTable;

        protected virtual string Warning => null;

        private Action actionRequest;
        
        //very bad - very hacky
        private static bool throwStructureChanged;
        private static BGMetaEntity newSelectedMeta;

        public BGPaneEntityMeta(BGMetaEntity meta) : base(meta) => this.meta = meta;

        protected virtual bool Init()
        {
            if (fieldsTable != null) return false;
            Add(new DefaultView(() =>
            {
                var warning = Warning;
                if (warning == null) return;
                BGEditorUtility.HelpBox(warning, MessageType.Info);
            }));
            //correct names are assign below (Gui method)
            fieldsTable = new BGTableMetaFields(meta, false);
            tabs = new BGTabbedViewCompact(new string[] { "", "Parameters", "", "", "" }, new BGView[]
            {
                fieldsTable,
                new DefaultView(ShowParameters),
                new BGTableMetaKeys(meta),
                new BGTableMetaIndexes(meta),
                new BGTableMetaRelationsIn(() => meta.RelationsInbound.Cast<BGObjectWithNameI>().ToList()),
            }) { ExpandHeight = true };
            Add(tabs);
            tabs.SelectedTab = currentTab;
            tabs.OnChange += () => currentTab = tabs.SelectedTab;
            return true;
        }

        private void ShowParameters()
        {
            using (BGUsingEditor.DisableGUI(true))
            {
                using (BGUsingEditor.LabelWidth(LabelWidth))
                {
                    EditorGUILayout.DelayedTextField("Meta class", meta.GetType().FullName, BGStyle.Editor_textField);
                    EditorGUILayout.DelayedTextField("Addon", string.IsNullOrEmpty(meta.Addon) ? "None" : meta.Addon, BGStyle.Editor_textField);
                    EditorGUILayout.DelayedTextField("Index", "" + meta.Index, BGStyle.Editor_textField);
                }
            }

            AdditionalFields();

            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Comment", LabelWidth);
                meta.Comment = EditorGUILayout.TextArea(meta.Comment,
                    new GUIStyle(BGStyle.Editor_textArea) { stretchHeight = true, stretchWidth = true },
                    GUILayout.Height(42));
            });
            GUILayout.Space(4);


            meta.ControllerType =
                EditorGUILayout.TextField("Controller type", meta.ControllerType, BGStyle.Editor_textField);
            BGEditorUtility.Toggle(new GUIContent("Meta is readonly",
                    "This settings affects code generator only. If meta is in readonly mode, no setters will be generated." +
                    "Code generator generates classes for CodeGen addon, MonoBehaviour classes and actions/units for Playmaker, Bolt, FlowCanvas"),
                meta.UserDefinedReadonly, val => meta.UserDefinedReadonly = val);
            BGEditorUtility.Toggle("Entity name is unique", meta.UniqueName,
                val => BGEditorUtility.CatchException(() => meta.UniqueName = val));
            BGEditorUtility.Toggle("Entity is singleton", meta.Singleton,
                val => BGEditorUtility.CatchException(() => meta.Singleton = val));

            BGEditorUtility.Toggle("Entity name is empty", meta.EmptyName, val =>
            {
                if (val && !BGEditorUtility.Confirm("All [name] field values will be erased! Are you sure?")) return;
                BGEditorUtility.CatchException(() => meta.EmptyName = val);
            });

            GUILayout.FlexibleSpace();
        }

        public override void ShowAfterName()
        {
            if (!BGEditorUtility.Button("Tools >>", 70)) return;
            var currentMousePosition = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
            var menu = new GenericMenu();
            var groups = new BGMetaToolProvider().Provide(Meta);
            foreach (var group in groups)
            {
                foreach (var tool in group.Tools)
                {
                    tool.RefreshStructure = m =>
                    {
                        throwStructureChanged = true;
                        newSelectedMeta = m;
                        BGRepoWindow.RepaintInstance();
                    };
                    menu.AddItem(new GUIContent(tool.Name), false, () => tool.Run(Meta, currentMousePosition));
                }
                menu.AddSeparator("");
            }

            AddMetaTools(menu);
            AddCustomTools(menu);

            //add user extensions
            BGEditorUtility.AddMenuItems<BGMenuItemMeta, BGMetaEntity>(menu, true, meta);

            menu.ShowAsContext();
        }

        protected virtual void AddMetaTools(GenericMenu menu)
        {
        }

        private void AddCustomTools(GenericMenu menu)
        {
            var providers = BGMetaCustomToolProvider.Providers;
            if (providers.Count == 0) return;
            var tools = new List<BGMetaCustomTool>();
            foreach (var provider in providers)
            {
                var metaTools = provider.GetTools(Meta);
                if (BGUtil.IsEmpty(metaTools)) continue;
                tools.AddRange(metaTools);
            }

            if (tools.Count == 0) return;
            foreach (var tool in tools) menu.AddItem(new GUIContent(tool.Name), false, tool.Run);
        }

        protected virtual void AdditionalFields()
        {
        }

        public override void Gui()
        {
            Init();
            if (throwStructureChanged && BGEditorUtility.EventIsRepaint)
            {
                throwStructureChanged = false;
                var exception = new BGMetaManagerA.MetaStructureChanged{SelectedMeta = newSelectedMeta};
                newSelectedMeta = null;
                throw exception;
            }

            if (actionRequest != null)
            {
                try
                {
                    actionRequest();
                }
                finally
                {
                    actionRequest = null;
                }

                BGEditorUtility.ExitGui();
            }

            Check(meta.CountFields, ref fields, "Fields", 0);
            Check(meta.CountKeys, ref keys, "Keys", 2);
            Check(meta.CountIndexes, ref indexes, "Indexes", 3);
            Check(meta.RelationsInbound.Count, ref incomingRelations, "Incoming relations", 4);
            base.Gui();
        }

        private void Check(int actualNumber, ref int currentValue, string label, int index)
        {
            if (actualNumber == currentValue) return;
            currentValue = actualNumber;
            tabs.Options[index].text = GetHeader(label, currentValue);
        }

        private static string GetHeader(string baseName, int count) => baseName + " [" + count + "]";

        internal void Restore(BGPaneEntityMeta pane)
        {
            if (pane?.meta == null || meta.Id != pane.meta.Id) return;
            Init();
            fieldsTable.Restore(pane.fieldsTable);
        }
    }
}