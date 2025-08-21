/*
<copyright file="BGPaneDsSO.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [DS(DataSourceType = typeof(BGDsSO))]
    public class BGPaneDsSO : BGPaneDs
    {
        private BGTabbedViewCompact tabbedView;
        private BGPaneDsSOSettingsTable table;

        public override void Gui()
        {
            var ds = model.DataSource as BGDsSO;

            if (tabbedView == null)
            {
                table = new BGPaneDsSOSettingsTable(ds);
                tabbedView = new BGTabbedViewCompact(new[] { "Main", "Meta settings" },
                    new BGView[]
                    {
                        new DefaultView(() =>
                        {
                            GUILayout.Space(4);
                            using (BGUsingEditor.LabelWidth(160))
                            {
                                BGEditorUtility.TabPanel("Scriptable object C# sources", () =>
                                {
                                    BGPaneSettingsCodeGen.EditClassNamePrefix(ds.ClassNamePrefix, s => ds.ClassNamePrefix = s);
                                    ShowFolder(ds.SourcesFolder, s => ds.SourcesFolder = s, "C# sources folder",
                                        "Folder for scriptable object C# sources. Select an empty folder to avoid possible conflicts");

                                    BGEditorUtility.TextField(new GUIContent("Editor menu item",
                                            "Creates Editor menu items for each scriptable object under 'Create' menu in Project view for creating scriptable object assets"),
                                        ds.MenuItem, s =>
                                        {
                                            ds.MenuItem = s;
                                            BGSettingsEditor.FireChange();
                                        });
                                    BGEditorUtility.EditorToggle(new GUIContent("Reverse relation navigation",
                                            "Toggle on this parameter only if you want to generate additional C# fields for navigating relations in reverse direction." +
                                            " These fields will be ignored on import, but during export related assets will be assigned to these fields." +
                                            ""),
                                        ds.IncludeReverseRelations, s =>
                                        {
                                            ds.IncludeReverseRelations = s;
                                            BGSettingsEditor.FireChange();
                                        });

                                    BGEditorUtility.Horizontal(() =>
                                    {
                                        GUILayout.FlexibleSpace();
                                        if (BGEditorUtility.Button("Generate С# source files"))
                                        {
                                            BGEditorUtility.CatchException(() =>
                                            {
                                                BGEditorUtility.Throw(Application.isPlaying, "Please exit playmode before running code generation");
                                                BGEditorUtility.Throw(BGRepoWindow.Instance.RepoChanged, "Please save or revert database changes before generating classes");
                                                BGEditorUtility.Throw(BGRepoWindow.Instance.SettingsChanged, "Please save settings before generating classes");

                                                new BGCodeGeneratorSO().Generate(ds);
                                            });
                                        }
                                    });
                                });
                                GUILayout.Space(4);
                                BGEditorUtility.TabPanel("Scriptable object assets", () =>
                                {
                                    ShowFolder(ds.Folder, s => ds.Folder = s, "Assets folder",
                                        "Folder for scriptable object assets. Select an empty folder to avoid possible conflicts");
                                    BGEditorUtility.EditorToggle(new GUIContent("Rename assets on export",
                                            "Toggle this on if you want existing assets to be renamed during export. " +
                                            "Renaming only occurs if there isn’t another asset with the same name. The job log contains a warning if renaming was skipped."),
                                        ds.RenameAssetsOnExport, s =>
                                        {
                                            ds.RenameAssetsOnExport = s;
                                            BGSettingsEditor.FireChange();
                                        });
                                    var newSize = EditorGUILayout.IntSlider(new GUIContent("Maximum file name length",
                                            "Maximum file name length for assets. " +
                                            "Be aware that there are limitations on both file name and full path lengths, so increase this value at your own discretion."),
                                        ds.MaxFileNameLength, 32, 250);
                                    if (newSize != ds.MaxFileNameLength)
                                    {
                                        ds.MaxFileNameLength = newSize;
                                        BGSettingsEditor.FireChange();
                                        
                                    }
                                });
                            }
                        }),
                        new DefaultView(() =>
                        {
                            BGEditorUtility.Toggle(new GUIContent("Metas are excluded by default", "Toggle on to exclude all metas by default"),
                                ds.Settings.MetasExcludedByDefault, value =>
                            {
                                ds.Settings.MetasExcludedByDefault = value;
                                BGSettingsEditor.FireChange();
                            });

                            table.Gui();
                        }),
                    }
                )
                {
                    ExpandHeight = true
                };
            }

            GUILayout.Space(4);
            tabbedView.Gui();
        }

        private static void ShowFolder(string folder, Action<string> setter, string label, string description)
        {
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.TextField(new GUIContent(label, description), folder, s =>
                {
                    setter(s);
                    BGSettingsEditor.FireChange();
                });

                if (BGEditorUtility.Button("Choose a folder", 110))
                {
                    if (!string.IsNullOrEmpty(folder) && !Path.IsPathRooted(folder)) folder = Path.Combine(Application.dataPath, folder);

                    BGEditorUtility.OpenFolderInProject("Choose a folder", folder, s =>
                    {
                        BGEditorUtility.ExitIf(!Directory.Exists(s), $"Folder does not exist {s}");
                        const string assetsFolderName = "Assets";
                        if (s.StartsWith(assetsFolderName, StringComparison.InvariantCultureIgnoreCase) && s.Length >= assetsFolderName.Length) s = s.Substring(assetsFolderName.Length);
                        if (!string.IsNullOrEmpty(s) && (s.StartsWith("/") || s.StartsWith("\\"))) s = s.Substring(1);
                        BGEditorUtility.ExitIf(string.IsNullOrEmpty(s), "Root folder is not allowed");
                        setter(s);
                        BGSettingsEditor.FireChange();
                    });
                }
            });
        }
    }
}