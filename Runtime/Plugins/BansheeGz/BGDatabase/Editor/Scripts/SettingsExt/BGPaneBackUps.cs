/*
<copyright file="BGPaneBackUps.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPaneBackUps : BGSettingsViewA
    {
        private BackupTable table;
        private string backUpFolder;

        public override int Order => 2;

        public override string Name => "Local Backups";

        public BGPaneBackUps()
        {
            backUpFolder = BGBackups.BackUpFolderForProject;
        }

        public override void Gui()
        {
            if (table == null) table = new BackupTable();
            
            BGEditorUtility.Horizontal(() =>
            {
                EditorGUILayout.TextField(
                    new GUIContent("Backup folder (readonly)",
                        "Backup folder is a folder on your hard drive where all database backups are stored.")
                    , backUpFolder, BGStyle.Editor_textField);
                var exists = Directory.Exists(backUpFolder);
                if (!exists) GUILayout.Label("Folder does not exist", BGStyle.Attention, GUILayout.Width(140));

                if (BGEditorUtility.Button("Change", 70)) ShowCustomFolderMenu();
                
                using (BGUsingEditor.DisableGUI(!exists))
                {
                    if (BGEditorUtility.Button("Show in explorer", 120)) EditorUtility.RevealInFinder(backUpFolder);
                }

                if (BGEditorUtility.Button("Refresh data", 100)) table.Refresh();
            });

            using (BGUsingEditor.LabelWidth(200))
            {
                BGEditorUtility.TextField(new GUIContent("Number of instant backups (" + BGBackups.MinInstantBackups + "-" + BGBackups.MaxInstantBackups + ")",
                        "Instant backups take place immediately without any condition, so 5 instant backups has data for 5 most latest saves"),
                    "" + BGSettingsEditor.Model.BackUpInstant, val =>
                    {
                        if (!int.TryParse(val, out var newValue)) return;
                        BGSettingsEditor.Model.BackUpInstant = Mathf.Clamp(newValue, BGBackups.MinInstantBackups, BGBackups.MaxInstantBackups);
                        BGSettingsEditor.FireChange();
                    });

                BGEditorUtility.TextField(new GUIContent("Number of daily backups (" + BGBackups.MinDailyBackups + "-" + BGBackups.MaxDailyBackups + ")",
                        "Daily backups take place once per day the first time you save database."),
                    "" + BGSettingsEditor.Model.BackUpDaily, val =>
                    {
                        if (!int.TryParse(val, out var newValue)) return;
                        BGSettingsEditor.Model.BackUpDaily = Mathf.Clamp(newValue, BGBackups.MinDailyBackups, BGBackups.MaxDailyBackups);
                        BGSettingsEditor.FireChange();
                    });
                BGEditorUtility.EditorToggle("Do not include settings", BGSettingsEditor.Model.DoNotIncludeSettings, b =>
                {
                    BGSettingsEditor.Model.DoNotIncludeSettings = b;
                    BGSettingsEditor.FireChange();
                });
            }


            table.Gui();
        }

        private void ShowCustomFolderMenu()
        {
            var menu = new GenericMenu();
            menu.AddItem(new GUIContent("Set custom backup folder"), false, () =>
            {
                BGEditorUtility.OpenFolder("Select", null, s =>
                {
                    if (string.IsNullOrEmpty(s)) return;
                    BGEditorUtility.CatchException(() =>
                    {
                        if (!Directory.Exists(s)) throw new Exception($"Folder {s} is not found");
                        BGEditorPrefs.CustomBackupFolder = s;
                        backUpFolder = BGBackups.BackUpFolderForProject;
                        table.Refresh();
                    });
                }, false);
            });
            menu.AddItem(new GUIContent("Reset to default"), false, () =>
            {
                BGEditorPrefs.CustomBackupFolder = "";
                backUpFolder = BGBackups.BackUpFolderForProject;
                table.Refresh();
            });
            menu.ShowAsContext();
        }


        private class BackupTable : BGTableView<BGBackups.BackUpModel>
        {
            private List<BGBackups.BackUpModel> models;
            private readonly BGPager<BGBackups.BackUpModel> pager = new BGPager<BGBackups.BackUpModel>();
            private int pagerSize;

            public BackupTable() : base("Backups", null)
            {
                UseScrollView = true;
                Refresh();
                Add(new Column("Date")
                {
                    GetWidth = () => 100,
                    Gui = (model, context) => { GUILayout.Label(model.Date.ToShortDateString(), BGStyle.CellLB, context.Options); }
                });
                Add(new Column("Number of DB files")
                {
                    GetWidth = () => 110,
                    Gui = (model, context) => { GUILayout.Label("" + model.FilesCount, BGStyle.CellLB, context.Options); }
                });
                Add(new Column("Main file size")
                {
                    GetWidth = () => 140,
                    Gui = (model, context) => { GUILayout.Label(string.Format("{0:n0}", model.MainFileSize), BGStyle.CellLB, context.Options); }
                });
                Add(new Column("Main file creation time")
                {
                    GetWidth = () => 160,
                    Gui = (model, context) =>
                    {
                        GUILayout.Label("" + model.MainFileCreated.ToShortDateString() + " " + model.MainFileCreated.ToShortTimeString(), BGStyle.CellLB,
                            context.Options);
                    }
                });
                Add(new Column("Instant?")
                {
                    GetWidth = () => 80,
                    Gui = (model, context) =>
                    {
                        GUI.enabled = false;
                        try
                        {
                            GUILayout.Toggle(model.InstantIndex >= 0, "", BGStyle.CellToggle, context.Options);
                        }
                        finally
                        {
                            GUI.enabled = true;
                        }
                    }
                });
                Add(new Column("Show in explorer")
                {
                    GetWidth = () => 120,
                    Gui = (model, context) =>
                    {
                        if (!GUILayout.Button("Open folder", BGStyle.CellButton, context.Options)) return;
                        // EditorUtility.RevealInFinder(model.MainFilePath);
                        EditorUtility.OpenWithDefaultApp(model.Folder);
                    }
                });
                Provider = () => pager.Filter(models);

                pager.SizeGetter = () => pagerSize;
                pager.SizeSetter = size => pagerSize = Mathf.Clamp(size, 1, 100);
            }

            public void Refresh()
            {
                models = BGBackups.Backups;
            }

            protected override void AdditionalHeader()
            {
                BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 1, 1) }, () =>
                {
                    pager.Gui();
                    GUILayout.FlexibleSpace();
                });
            }

            public override void Gui()
            {
                if (models.Count == 0) BGEditorUtility.HelpBox("No backups found.", MessageType.Info);
                else base.Gui();
            }
        }
    }
}