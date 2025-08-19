/*
<copyright file="BGPaneEntityMeta.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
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

        private readonly BGTableMetaFields fieldsTable;
        private readonly BGTabbedViewCompact tabs;
        private readonly BGMetaEntity meta;

        private int fields = -1;
        private int keys = -1;
        private int indexes = -1;
        private int incomingRelations = -1;
        public BGTableMetaFields FieldsTable => fieldsTable;

        protected virtual string Warning => null;

        public BGPaneEntityMeta(BGMetaEntity meta) : base(meta)
        {
            this.meta = meta;

            /*
            fieldsTable = new BGTableMetaFields(meta);
            Add(fieldsTable);
            Add(new DefaultView(() => GUILayout.Space(4)));
            Add(new BGTableMetaRelationsIn(meta));
            Add(new DefaultView(() => GUILayout.Space(4)));
            Add(new BGTableMetaKeys(meta));
            Add(new DefaultView(() => GUILayout.Space(4)));
            Add(new BGTableMetaIndexes(meta));
            Add(new DefaultView(() => GUILayout.Space(8)));
        */
            // Add(new DefaultView(() => GUILayout.Space(4)));
            Add(new DefaultView(() =>
            {
                var warning = Warning;
                if (warning == null) return;
                BGEditorUtility.HelpBox(warning, MessageType.Info);
            }));
            //correct names are assign below (Gui method)
            fieldsTable = new BGTableMetaFields(meta);
            tabs = new BGTabbedViewCompact(new string[] { "", "Parameters", "", "", "" }, new BGView[]
            {
                fieldsTable,
                new DefaultView(ShowParameters),
                new BGTableMetaKeys(meta),
                new BGTableMetaIndexes(meta),
                new BGTableMetaRelationsIn(() => meta.RelationsInbound.Cast<BGObjectWithNameI>().ToList()),
            }){ExpandHeight = true};
            Add(tabs);
            tabs.SelectedTab = currentTab;
            tabs.OnChange += () => currentTab = tabs.SelectedTab;
        }

        private void ShowParameters()
        {
            AdditionalFields();

            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Comment", 60);
                meta.Comment = EditorGUILayout.TextArea(meta.Comment, new GUIStyle(BGStyle.Editor_textArea) { stretchHeight = true, stretchWidth = true }, GUILayout.Height(42));
            });
            GUILayout.Space(4);

            using (BGUsingEditor.DisableGUI(true))
            {
                using (BGUsingEditor.LabelWidth(LabelWidth))
                {
                    EditorGUILayout.DelayedTextField("Addon", string.IsNullOrEmpty(meta.Addon) ? "None" : meta.Addon, BGStyle.Editor_textField);
                }
            }

            using (BGUsingEditor.DisableGUI(true))
            {
                using (BGUsingEditor.LabelWidth(LabelWidth))
                {
                    EditorGUILayout.DelayedTextField("Index", "" + meta.Index, BGStyle.Editor_textField);
                }
            }

            if (BGEditorUtility.Button("Tools >>", 60))
            {
                var currentMousePosition = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
                var menu = new GenericMenu();
                menu.AddItem(new GUIContent("Move up"), false, () =>
                {
                    if (BGEditorUtility.ShowInfo(meta.Index == 0, "Meta already on top")) return;
                    meta.Repo.SwapMetas(meta.Index, meta.Index - 1);
                    // throwStructureChanged = true; <- no sense cause meta tree is sorted alphabetically
                });
                menu.AddItem(new GUIContent("Move down"), false, () =>
                {
                    if (BGEditorUtility.ShowInfo(meta.Index == meta.Repo.CountMeta - 1, "Meta already at the bottom")) return;
                    meta.Repo.SwapMetas(meta.Index, meta.Index + 1);
                    // throwStructureChanged = true; <- no sense cause meta tree is sorted alphabetically
                });
                menu.AddSeparator("");
                menu.AddItem(new GUIContent("Clear entities names"), false, () =>
                {
                    if (!BGEditorUtility.Confirm("Are you sure you want to clear " + meta.CountEntities + " entities names?")) return;
                    meta.Repo.Events.Batch(() =>
                    {
                        meta.ForEachEntity(entity => entity.Name = null);
                    });
                    BGEditorUtility.ShowInfo("$ entity names was cleared", meta.CountEntities);
                });
                if (DuplicateSupported)
                {
                    menu.AddItem(new GUIContent("Duplicate"), false, () =>
                    {
                        if (BGEditorUtility.CatchException(() =>
                        {
                            if (!(Meta is BGMetaRow)) throw new Exception("Only ROW metas support duplication!");
                        })) return;
                        var newName = BGUtil.DuplicateMetaName(Meta);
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
                                    MetaStructure?.UpdateTree();
                                    if (BGEditorUtility.CatchException(() => ((BGMetaRow)Meta).Duplicate(newName, copyRows))) return;
                                    popup.Close();
                                }
                            });
                        }, null, () => currentMousePosition);
                    });
                }

                menu.AddItem(new GUIContent("Data structure extraction wizard"), false, () => BGFieldsExtractionWizard.Open(Meta));
                AddMetaTools(menu);
                AddCustomTools(menu);
                
                menu.ShowAsContext();
            }

            GUILayout.Space(8);

            BGEditorUtility.Toggle(new GUIContent("Meta is readonly",
                    "This settings affects code generator only. If meta is in readonly mode, no setters will be generated." +
                    "Code generator generates classes for CodeGen addon, MonoBehaviour classes and actions/units for Playmaker, Bolt, FlowCanvas"),
                meta.UserDefinedReadonly, val => meta.UserDefinedReadonly = val);
            BGEditorUtility.Toggle("Entity name is unique", meta.UniqueName, val => BGEditorUtility.CatchException(() => meta.UniqueName = val));
            BGEditorUtility.Toggle("Entity is singleton", meta.Singleton, val => BGEditorUtility.CatchException(() => meta.Singleton = val));

            BGEditorUtility.Toggle("Entity name is empty", meta.EmptyName, val =>
            {
                if (val && !BGEditorUtility.Confirm("All [name] field values will be erased! Are you sure?")) return;
                BGEditorUtility.CatchException(() => meta.EmptyName = val);
            });

            GUILayout.FlexibleSpace();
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
                if(BGUtil.IsEmpty(metaTools)) continue;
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
    }
}