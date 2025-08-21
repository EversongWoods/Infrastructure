/*
<copyright file="IntegrationSimpleFileBrowser.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using System.Reflection;
// using SimpleFileBrowser;
using UnityEngine;

namespace Origine.BGDatabase
{
    public static class IntegrationSimpleFileBrowser
    {
        private static bool inited;
        private static Type browserType;
        private static MethodInfo loadMethod;
        private static MethodInfo saveMethod;
        private static Type onSuccessType;
        private static Type onCancelType;
        private static Type pickModeType;

        private static void Init()
        {
            if (inited) return;
            inited = true;
            try
            {
                browserType = BGUtil.GetType("SimpleFileBrowser.FileBrowser");
                if (browserType != null)
                {
                    onSuccessType = BGUtil.GetType("SimpleFileBrowser.FileBrowser+OnSuccess");
                    onCancelType = BGUtil.GetType("SimpleFileBrowser.FileBrowser+OnCancel");
                    pickModeType = BGUtil.GetType("SimpleFileBrowser.FileBrowser+PickMode");
                    if (onSuccessType != null && onCancelType != null && pickModeType != null)
                    {
                        loadMethod = browserType.GetMethod("ShowLoadDialog", BindingFlags.Public | BindingFlags.Static, null, new[]
                        {
                            onSuccessType, onCancelType, pickModeType, typeof(bool), typeof(string), typeof(string), typeof(string), typeof(string)
                        }, null);
                        saveMethod = browserType.GetMethod("ShowSaveDialog", BindingFlags.Public | BindingFlags.Static, null, new[]
                        {
                            onSuccessType, onCancelType, pickModeType, typeof(bool), typeof(string), typeof(string), typeof(string), typeof(string)
                        }, null);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.Log("Unable to initialize SimpleFileBrowser- GUI for selecting files is disabled");
                Debug.LogException(e);
                //ignore
            }
        }

        public static bool Enabled
        {
            get
            {
                Init();
                return loadMethod != null && saveMethod != null;
            }
        }

        public static void LoadDialog()
        {
            if (loadMethod == null) throw new Exception("Can not use SimpleFileBrowser, cause load method is null!");
            if (GUILayout.Button("Choose a file", BGRuntimeUtility.PopupButtonStyle))
            {
                BGRuntimeDatabaseEditor.Disabled = true;
                string initialPath = null;
                string fileName = null;
                InitPaths(ref initialPath, ref fileName);

                // FileBrowser.ShowLoadDialog(OnSuccess, OnCancel, FileBrowser.PickMode.Files, false, initialPath, fileName, "Load", "Select");
                loadMethod.Invoke(null, new[]
                {
                    Delegate.CreateDelegate(onSuccessType, ((Action<string[]>) OnSuccess).Method), 
                    Delegate.CreateDelegate(onCancelType, ((Action) OnCancel).Method),
                    Enum.ToObject(pickModeType, 0),
                    false, initialPath, fileName, "Load", "Select"
                });
            }
        }

        public static void SaveDialog()
        {
            if (saveMethod == null) throw new Exception("Can not use SimpleFileBrowser, cause save method is null!");
            if (GUILayout.Button("Choose a file", BGRuntimeUtility.PopupButtonStyle))
            {
                BGRuntimeDatabaseEditor.Disabled = true;
                string initialPath = null;
                string fileName = null;
                InitPaths(ref initialPath, ref fileName);

                // FileBrowser.ShowSaveDialog(OnSuccess, OnCancel, FileBrowser.PickMode.Files, false, initialPath, fileName, "Save", "Save");
                saveMethod.Invoke(null, new[]
                {
                    Delegate.CreateDelegate(onSuccessType, ((Action<string[]>) OnSuccess).Method), 
                    Delegate.CreateDelegate(onCancelType, ((Action) OnCancel).Method),
                    Enum.ToObject(pickModeType, 0),
                    false, initialPath, fileName, "Save", "Save"
                });
            }
        }

        private static void OnSuccess(string[] paths)
        {
            BGRuntimeDatabaseEditor.Disabled = false;
            if (paths != null && paths.Length > 0) BGRuntimeEntityToolSaveLoadA.Path = paths[0];
        }

        private static void OnCancel()
        {
            BGRuntimeDatabaseEditor.Disabled = false;
        }

        private static void InitPaths(ref string initialPath, ref string fileName)
        {
            var fullPath = BGRuntimeEntityToolSaveLoadA.Path;
            if (string.IsNullOrEmpty(fullPath)) return;
            try
            {
                initialPath = new FileInfo(fullPath).Directory.FullName;
                fileName = Path.GetFileName(fullPath);
            }
            catch
            {
                //ignore
            }
        }
    }
}