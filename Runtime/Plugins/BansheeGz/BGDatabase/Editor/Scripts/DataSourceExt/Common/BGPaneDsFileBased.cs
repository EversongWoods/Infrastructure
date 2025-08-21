/*
<copyright file="BGPaneDsFileBased.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGPaneDsFileBased : BGPaneDs
    {
        protected Action OpenDataWizard;

        public abstract string FileDialogTitle { get; }
        public abstract string FileExtension { get; }
        public abstract string DefaultExtension { get; }

        protected BGDsFileBased DataSource => (BGDsFileBased)model.DataSource;

        public override void Gui()
        {
            var ds = DataSource;
            var pathIsSet = !string.IsNullOrEmpty(ds.Path);

            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.TextField(new GUIContent("Path", "File path to excel file"), ds.Path, s =>
                {
                    ds.Path = s;
                    BGSettingsEditor.FireChange();
                });

                if (BGEditorUtility.Button("Choose a file", 92))
                {
                    string folder = null;
                    string fileName = null;
                    if (pathIsSet)
                    {
                        var path = ds.Path;
                        if (!Path.IsPathRooted(path)) path = Path.Combine(Application.dataPath, path);
                        try
                        {
                            folder = Path.GetDirectoryName(path);
                        }
                        catch
                        {
                            //ignore
                        }

                        try
                        {
                            fileName = Path.GetFileName(path);
                        }
                        catch
                        {
                            //ignore
                        }
                    }

                    BGEditorUtility.SaveFile(FileDialogTitle, folder, fileName, FileExtension, s =>
                    {
                        BGEditorUtility.ExitIf(!Directory.Exists(Path.GetDirectoryName(s)), "Folder for the file does not exist");
//                    if (BGEditorUtility.ShowError(!File.Exists(s), "File does not exist")) return;
                        if (string.IsNullOrEmpty(Path.GetExtension(s))) s = Path.ChangeExtension(s, DefaultExtension);
                        ds.Path = s;
                        BGSettingsEditor.FireChange();
                    });
                }
            });
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Utilities:", (int)EditorGUIUtility.labelWidth);
                var insideProject = false;
                if (pathIsSet)
                {
                    var path1 = Path.GetFullPath(ds.RealPath);
                    var path2 = Path.GetFullPath(Application.dataPath);
                    insideProject = path1.StartsWith(path2);
                }

                using (BGUsingEditor.DisableGUI(!insideProject))
                {
                    var message = "[Path is not under project]";
                    if (insideProject)
                    {
                        var pathRooted = Path.IsPathRooted(ds.Path);
                        message = pathRooted ? "Switch to relative" : "Switch to absolute";
                    }

                    if (BGEditorUtility.Button(new GUIContent(message, "If the file location is under project, you can switch to relative path"), 180))
                    {
                        var directoryName = Path.GetDirectoryName(ds.RealPath);
                        BGEditorUtility.ExitIf(!Directory.Exists(directoryName), "Can not switch: folder $ does not exist", directoryName);
                        var pathRooted = Path.IsPathRooted(ds.Path);
                        var path1 = Path.GetFullPath(ds.RealPath);
                        var path2 = Path.GetFullPath(Application.dataPath);
                        ds.Path = pathRooted ? path1.Substring(path2.Length + 1) : ds.RealPath;

                        BGSettingsEditor.FireChange();
                    }
                }

                using (BGUsingEditor.DisableGUI(!pathIsSet || !File.Exists(ds.RealPath)))
                {
                    if (BGEditorUtility.Button(new GUIContent("Open in editor", "Open in your file application"), 100)) 
                        Application.OpenURL(ds.RealPath);
                    
                    if (OpenDataWizard != null && BGEditorUtility.Button(new GUIContent("Open data structure wizard",
                        "Data structure wizard allow to transfer tables/fields (and optionally rows) from Excel file or GoogleSheets spreadsheet to database"
                    ), 180)) BGEditorUtility.Confirm("This wizard for transferring structure (table/fields). For transferring data(rows) use jobs instead", OpenDataWizard);
                }

                GUILayout.FlexibleSpace();
            });
            AdditionalGui();
        }

        protected virtual void AdditionalGui()
        {
        }
    }
}