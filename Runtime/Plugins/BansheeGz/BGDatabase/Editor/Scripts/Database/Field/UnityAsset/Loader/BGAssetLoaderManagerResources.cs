/*
<copyright file="BGAssetLoaderManagerResources.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public partial class BGAssetLoaderManagerResources : BGAssetLoaderManagerA
    {
        private const string Resources = "Resources";

        public override void ChosePath(BGAssetLoaderA loader, string extensions, Action<string> newPathAction)
        {
            BGEditorUtility.OpenFileInProject("Choose file under Resources folder", BGEditorPrefs.AssetDirectory, extensions, s =>
            {
                BGEditorPrefs.AssetDirectory = s;

                var resourcesIndex = s.LastIndexOf(Resources, StringComparison.Ordinal);
                BGEditorUtility.ExitIf(resourcesIndex == -1, "File should be under Resources folder");

                var underResourcesPath = s.Substring(resourcesIndex + Resources.Length + 1);

                underResourcesPath = RemoveExtension(underResourcesPath);

                newPathAction(underResourcesPath);
                BGRepoWindow.RepaintInstance();
            });
        }

        public override string ResolvePath(BGAssetLoaderA assetLoader, Object obj)
        {
            var path = AssetDatabase.GetAssetPath(obj);
            BGException.ThrowIf(string.IsNullOrEmpty(path), "Can not find asset path for $", obj);

            var fileInfo = new FileInfo(path);
            BGException.ThrowIf(!fileInfo.Exists, "File at path $ does not exist", path);

            var processedDirectories = new List<DirectoryInfo>();
            var dirInfo = fileInfo.Directory;
            var counter = 0;
            var found = false;
            while (dirInfo != null && counter++ < 300)
            {
                if (string.Equals(dirInfo.Name, Resources))
                {
                    found = true;
                    break;
                }

                processedDirectories.Add(dirInfo);
                dirInfo = dirInfo.Parent;
            }

            BGException.ThrowIf(!found, "File is not under $ directory", Resources);

            var result = "";
            foreach (var directory in processedDirectories) result = Path.Combine(directory.Name, result);

            result = Path.Combine(result, fileInfo.Name);
            result = RemoveExtension(result);

            return result;
        }

        private static string RemoveExtension(string path)
        {
            var ext = Path.GetExtension(path);
            if (!string.IsNullOrEmpty(ext)) path = path.Substring(0, path.Length - ext.Length);
            return path;
        }
    }
}