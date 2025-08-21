/*
<copyright file="BGCodeGeneratorI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using System.IO;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public partial interface BGCodeGeneratorI
    {
        string Name { get; }

        void Generate(BGCodeGeneratorIContext context);
    }

    public class BGCodeGeneratorIContext
    {
        public readonly List<string> paths;

        public BGCodeGeneratorIContext(List<string> paths)
        {
            this.paths = paths;
        }

        public void ReImport()
        {
            ReImport(paths);
        }

        public static void ReImport(List<string> paths)
        {
            if (paths == null || paths.Count == 0) return;

            //import as folders
            HashSet<string> folders = null;
            if (paths.Count > 1)
            {
                paths = new List<string>(paths);
                var foldersList = new HashSet<string>();
                for (var i = paths.Count - 1; i >= 0; i--)
                {
                    var path = paths[i];
                    var folder = Path.GetDirectoryName(path);
                    if (foldersList.Contains(folder))
                    {
                        paths.RemoveAt(i);
                        continue;
                    }

                    var folderInfo = new DirectoryInfo(folder);
                    if (!folderInfo.Exists || folderInfo.GetDirectories().Length != 0) continue;
                    paths.RemoveAt(i);
                    foldersList.Add(folder);
                }

                if (foldersList.Count > 0) folders = foldersList;
            }

            //ASSETS
            foreach (var path in paths) AssetDatabase.ImportAsset(path);

            if (folders != null)
                //FOLDERS
                foreach (var folder in folders)
                {
                    var folderInfo = new DirectoryInfo(folder);
                    var folderPath = BGEditorUtility.GetRelativePath(folderInfo.FullName);
                    AssetDatabase.ImportAsset(folderPath, ImportAssetOptions.ImportRecursive);
                }
            /*
             //NOT working in Unity 2019!!!
            var oldObjects = Selection.objects;
            try
            {
                var list = new List<Object>();
                foreach (var path in paths)
                {
                    var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(path);
                    if (asset != null) list.Add(asset);
                    else AssetDatabase.ImportAsset(path);
                }

                if (list.Count == 0) return;

                Selection.objects = list.ToArray();
                EditorApplication.ExecuteMenuItem("Assets/Reimport");
            }
            finally
            {
                Selection.objects = oldObjects;
            }
        */
        }
    }
}