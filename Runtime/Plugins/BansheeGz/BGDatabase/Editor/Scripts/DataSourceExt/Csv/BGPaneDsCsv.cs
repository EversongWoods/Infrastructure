/*
<copyright file="BGPaneDsCsv.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.IO;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [DS(DataSourceType = typeof(BGDsCsv))]
    public class BGPaneDsCsv : BGPaneDs
    {
        public override void Gui()
        {
            var ds = model.DataSource as BGDsCsv;
            var pathIsSet = !string.IsNullOrEmpty(ds.Folder);
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.TextField(new GUIContent("Folder", "Folder for csv files"), ds.Folder, s =>
                {
                    ds.Folder = s;
                    BGSettingsEditor.FireChange();
                });

                if (BGEditorUtility.Button("Choose a folder", 110))
                {
                    string folder = null;
                    if (pathIsSet)
                    {
                        folder = ds.Folder;
                        if (!Path.IsPathRooted(folder)) folder = Path.Combine(Application.dataPath, folder);
                    }

                    BGEditorUtility.OpenFolder("Choose a folder for csv files", folder, s =>
                    {
                        BGEditorUtility.ExitIf(!Directory.Exists(s), $"Folder does not exist {s}");
                        ds.Folder = s;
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
                    var path1 = Path.GetFullPath(ds.RealFolder);
                    var path2 = Path.GetFullPath(Application.dataPath);
                    insideProject = path1.StartsWith(path2);
                }

                using (BGUsingEditor.DisableGUI(!insideProject))
                {
                    var message = "[Path is not under project]";
                    if (insideProject)
                    {
                        var pathRooted = Path.IsPathRooted(ds.Folder);
                        message = pathRooted ? "Switch to relative" : "Switch to absolute";
                    }

                    if (BGEditorUtility.Button(new GUIContent(message, "If the file location is under project, you can switch to relative path"), 180))
                    {
                        var directoryName = ds.RealFolder;
                        BGEditorUtility.ExitIf(!Directory.Exists(directoryName), "Can not switch: folder $ does not exist", directoryName);
                        var pathRooted = Path.IsPathRooted(ds.Folder);
                        var path1 = Path.GetFullPath(ds.RealFolder);
                        var path2 = Path.GetFullPath(Application.dataPath);
                        ds.Folder = pathRooted ? path1.Substring(path2.Length + 1) : ds.RealFolder;

                        BGSettingsEditor.FireChange();
                    }
                }

                using (BGUsingEditor.DisableGUI(!pathIsSet || !Directory.Exists(ds.RealFolder)))
                {
                    if (BGEditorUtility.Button(new GUIContent("Open in file browser", "Open in your file application"), 140)) 
                        Application.OpenURL(ds.RealFolder);
                }

                GUILayout.FlexibleSpace();
            });
            
            BGEditorUtility.TextField(new GUIContent("Values separator", "[Optional] separator symbol for values, default is comma"), ds.Separator, s =>
            {
                ds.Separator = s;
                BGSettingsEditor.FireChange();
            });
        }
    }
}