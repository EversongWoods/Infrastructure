/*
<copyright file="BGMergeSettingsEntityEditor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGMergeSettingsEntityEditor
    {
        private readonly BGMergeSettingsEntity settings;
        private readonly TreeViewSettings typesTree;

        public bool HideHeader;

        public BGMergeSettingsEntity Settings => settings;

        internal TreeViewSettings TypesTree => typesTree;

        public bool CheckSaveLoadAddonVersionController;
        public BGMergeSettingsEntityEditor(BGMergeSettingsEntity settings, Predicate<BGMetaEntity> metaFilter = null, Predicate<BGField> fieldFilter = null)
        {
            this.settings = settings;

            typesTree = new TreeViewSettings(settings, metaFilter, fieldFilter, new BGTreeViewMeta.TreeConfig
            {
                IncludeFields = true
            })
            {
                UseScrollView = false
            };
        }

        public void Gui()
        {
            if (HideHeader) GuiInternal();
            else BGEditorUtility.TabPanel("Merge settings", GuiInternal);
        }

        private void GuiInternal()
        {
            const int labelWidth = 200;
            using (BGUsingEditor.LabelWidth(labelWidth))
            {
                BGEditorUtility.Horizontal(() =>
                {
                    settings.ControllerType = EditorGUILayout.TextField(new GUIContent("Controller Type", "Controller Type is C# class, which allows row level control for merging operation"),
                        settings.ControllerType, BGStyle.Editor_textField);
                    if (BGEditorUtility.Button("Check status", 110)) CheckControllerStatus();
                });
                settings.Mode = (BGMergeModeEnum)EditorGUILayout.EnumPopup("Merge Mode", settings.Mode, BGStyle.Editor_MiniPopup);
                using (BGUsingEditor.DisableGUI(settings.Mode == BGMergeModeEnum.Transfer))
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label("Global parameters", labelWidth);
                        settings.AddMissing = GUILayout.Toggle(settings.AddMissing, "Add missing entities", BGStyle.Editor_Toggle);
                        GUILayout.Space(8);
                        settings.RemoveOrphaned = GUILayout.Toggle(settings.RemoveOrphaned, "Remove orphaned entities", BGStyle.Editor_Toggle);
                        GUILayout.Space(8);
                        settings.UpdateMatching = GUILayout.Toggle(settings.UpdateMatching, "Update matching entities", BGStyle.Editor_Toggle);
                        GUILayout.FlexibleSpace();
                    });
/*
                            settings.AddMissing = EditorGUILayout.Toggle("Add missing entities", settings.AddMissing, BGStyle.Editor_Toggle);
                            settings.RemoveOrphaned = EditorGUILayout.Toggle("Remove orphaned entities", settings.RemoveOrphaned, BGStyle.Editor_Toggle);
                            settings.UpdateMatching = EditorGUILayout.Toggle("Update matching entities", settings.UpdateMatching, BGStyle.Editor_Toggle);
*/

                    typesTree.Gui();
                }
            }
        }

        private void CheckControllerStatus()
        {
            var result = "";
            Type type = null;
            if (string.IsNullOrWhiteSpace(settings.ControllerType)) result = "Controller type name is not set!";
            else
            {
                type = BGUtil.GetType(settings.ControllerType);
                result = type == null ? $"Error: controller type {settings.ControllerType} can not be found!" : "Success: controller type is found!";
            }
            
            var interfaces = new[]
            {
                typeof(BGMergeSettingsEntity.IMergeReceiver),
                typeof(BGMergeSettingsEntity.IAddMissingReceiver),
                typeof(BGMergeSettingsEntity.IRemoveOrphanedReceiver),
                typeof(BGMergeSettingsEntity.IUpdateMatchingReceiver),
                typeof(BGMergeSettingsEntity.IUpdateMatchingFieldReceiver),
                typeof(BGMergeSettingsEntity.ISaveLoadAddonSavedEntityFilter),
                typeof(BGMergeSettingsEntity.ICopyValueProcessor)
            };

            for (var i = 0; i < interfaces.Length; i++)
            {
                var interfaceToCheck = interfaces[i];
                result += Environment.NewLine + i + ") " + interfaceToCheck.Name + ": ";
                if (type != null && interfaceToCheck.IsAssignableFrom(type)) result += "IMPLEMENTED!";
                else result += " not implemented";
            }

            if (CheckSaveLoadAddonVersionController)
            {
                //SaveLoad status
                result += Environment.NewLine;
                result += Environment.NewLine;
                result += "SaveLoad addon builtin controller status: ";
                var versionProvider = new BGSaveLoadAddonVersionHandler.VersionProvider(BGRepo.I);
                var error = versionProvider.Error;
                if (error != null) result += " error, " + error;
                else
                {
                    if (!versionProvider.AreSettingsOk(settings)) result += " error, meta " + BGSaveLoadAddonVersionHandler.MetaName + " (or its fields) is not included into settings";
                    else
                    {
                        var providers = BGSaveLoadAddonVersionHandler.GetProviders(BGRepo.I, settings);
                        result += "ok! " + providers.Count + " metas affected";
                        /*
                        if (providers.Count == 0) result += " error, no metas found";
                        else result += "ok! " + providers.Count + " metas found";
                    */
                    }
                }
            }

            BGEditorUtility.ShowInfo(result);
        }


        internal class TreeViewSettings : BGTreeViewMeta
        {
            private readonly BGMergeSettingsEntity settings;
            private readonly Predicate<BGMetaEntity> metaFilter;
            private readonly Predicate<BGField> fieldFilter;

            private GUIContent addMissingContent;
            private GUIContent removeOrphanedContent;
            private GUIContent updateMatchingContent;
            private GUIContent addCustomContent;
            private GUIContent removeCustomContent;
            private GUIContent includeFieldContent;
            private GUIContent choseFieldContent;

            public TreeViewSettings(BGMergeSettingsEntity settings, Predicate<BGMetaEntity> metaFilter, Predicate<BGField> fieldFilter, TreeConfig config) : base(config)
            {
                this.settings = settings;
                this.metaFilter = metaFilter;
                this.fieldFilter = fieldFilter;

                CustomHeader = () =>
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        //------------------- header
                        GUILayout.Label("Merge settings", BGStyle.CellHeader);

                        var lastRect = GUILayoutUtility.GetLastRect();
                        if (GUI.Button(new Rect(lastRect) { x = lastRect.x + 5, width = 80, height = 16, y = lastRect.y + 2 }, "Expand All", BGStyle.Button))
                        {
                            foreach (var root in Roots) root.Collapsed = false;
                            GUIUtility.ExitGUI();
                        }

                        if (GUI.Button(new Rect(lastRect) { x = lastRect.x + 90, width = 82, height = 16, y = lastRect.y + 2 }, "Collapse All", BGStyle.Button))
                        {
                            foreach (var root in Roots) root.Collapsed = true;
                            GUIUtility.ExitGUI();
                        }
                    });
                };
            }

            protected override void ItemUi(BGMetaObject obj, GUIStyle guiStyle, bool isCurrent)
            {
                BGEditorUtility.Assign(ref addMissingContent,
                    () => new GUIContent("Add missing", "If Destination Repo does not have some entities of Source Repo, " +
                                                        "these entities are considered to be missing and can be added to Destination Repo"));

                BGEditorUtility.Assign(ref removeOrphanedContent,
                    () => new GUIContent("Remove orphaned", "If Destination Repo has some entities, that does not exist in Source Repo, " +
                                                            "these entities are considered to be orphaned and can be removed from Destination Repo"));

                BGEditorUtility.Assign(ref updateMatchingContent,
                    () => new GUIContent("Update matching", "If Destination Repo has the same entities, that exist in Source Repo, " +
                                                            "these entities are considered to be matching and can be updated in Destination Repo"));

                BGEditorUtility.Assign(ref addCustomContent,
                    () => new GUIContent("Create custom settings", "Create custom settings for this particular meta, which will override common settings"));

                BGEditorUtility.Assign(ref removeCustomContent,
                    () => new GUIContent("Remove custom settings", "Remove custom settings for this particular meta"));

                BGEditorUtility.Assign(ref includeFieldContent,
                    () => new GUIContent("Include", "Include or exclude this particular field to/from merging. 'Update matching' should be enabled for this option to work"));

                BGEditorUtility.Assign(ref choseFieldContent,
                    () => new GUIContent("Choose fields to update", "Chose which fields should be included. 'Update matching' should be enabled for this option to work"));


                var styleNo = BGStyle.Cell;
                var styleNoLb = BGStyle.CellLB;
                var styleIncluded = BGStyle.CellIncluded;
                var cellToggleStyle = BGStyle.CellToggleLB;

                if (obj is BGMetaEntity meta)
                {
                    //================================== meta
                    var metaNotAvailable = metaFilter != null && !metaFilter(meta);
                    var style = !metaNotAvailable && settings.IsMetaIncluded(meta.Id) ? styleIncluded : styleNoLb;

                    GUILayout.Label("Meta [" + meta.DisplayName + "] " + meta.Name, style, GUILayout.ExpandWidth(true), GUILayout.Height(BGEditorUtility.MinRowHeight));

                    if (metaNotAvailable) GUILayout.Label(" [not available]", style, BGEditorUtility.MinRowHeightOption);
                    else
                    {
                        if (settings.Has(meta.Id))
                        {
                            var metaSettings = settings.GetSettings(meta.Id);
                            //custom settings
                            metaSettings.AddMissing = GUILayout.Toggle(metaSettings.AddMissing, addMissingContent, cellToggleStyle, GUILayout.Height(BGEditorUtility.MinRowHeight));
                            metaSettings.RemoveOrphaned = GUILayout.Toggle(metaSettings.RemoveOrphaned, removeOrphanedContent, cellToggleStyle, GUILayout.Height(BGEditorUtility.MinRowHeight));
                            metaSettings.UpdateMatching = GUILayout.Toggle(metaSettings.UpdateMatching, updateMatchingContent, cellToggleStyle, GUILayout.Height(BGEditorUtility.MinRowHeight));
                            using (BGUsingEditor.DisableGUI(!settings.IsUpdatingMatching(meta.Id)))
                            {
                                metaSettings.UseIncludedFields = GUILayout.Toggle(metaSettings.UseIncludedFields, choseFieldContent, cellToggleStyle, GUILayout.Height(BGEditorUtility.MinRowHeight));
                            }


                            if (GUILayout.Button(removeCustomContent, BGStyle.CellButton, GUILayout.Width(160), GUILayout.Height(BGEditorUtility.MinRowHeight)))
                            {
                                settings.Remove(meta.Id);
                                GUIUtility.ExitGUI();
                            }
                        }
                        else
                        {
                            //no settings
                            if (GUILayout.Button(addCustomContent, BGStyle.CellButton, GUILayout.Width(160), GUILayout.Height(BGEditorUtility.MinRowHeight)))
                            {
                                settings.Ensure(meta.Id);
                                GUIUtility.ExitGUI();
                            }
                        }
                    }
                }
                else
                {
                    //===================================  field
                    var fieldNotSupported = false;
                    var field = (BGField)obj;
                    var fieldNotAvailable = metaFilter != null && !metaFilter(field.Meta);
                    if (!fieldNotAvailable) fieldNotAvailable = fieldNotSupported = fieldFilter != null && !fieldFilter(field);
                    var style = !fieldNotAvailable && settings.IsFieldIncluded(field) ? styleIncluded : styleNo;

                    GUILayout.Label("Field: [" + field.DisplayName + "] " + obj.Name, style, GUILayout.ExpandWidth(true), GUILayout.Height(BGEditorUtility.MinRowHeight));

                    if (fieldNotAvailable) GUILayout.Label(fieldNotSupported ? "[not supported]" : " [not available]", style, GUILayout.Height(BGEditorUtility.MinRowHeight));
                    else
                    {
                        if (settings.Has(field.MetaId))
                        {
                            var customSettings = settings.GetSettings(field.Meta.Id);

                            if (customSettings.UseIncludedFields)
                            {
                                var value = customSettings.HasField(field.Id);
                                using (BGUsingEditor.DisableGUI(!settings.IsUpdatingMatching(field.MetaId)))
                                {
                                    var newValue = GUILayout.Toggle(value, includeFieldContent, cellToggleStyle, GUILayout.Width(100), GUILayout.Height(BGEditorUtility.MinRowHeight));
                                    if (newValue != value)
                                    {
                                        if (newValue) customSettings.AddField(field.Id);
                                        else customSettings.RemoveField(field.Id);
                                        GUIUtility.ExitGUI();
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}