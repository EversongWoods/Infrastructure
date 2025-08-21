/*
<copyright file="BGRepoCustomLocation.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.IO;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static class BGRepoCustomLocation
    {
        public static string CustomDatabasePath
        {
            get
            {
                var path = AssetDatabase.GUIDToAssetPath(BGLoaderForRepoCustom.CustomDatabaseGuid);
                return string.IsNullOrEmpty(path) ? null : path;
            }
        }

        public static void ClearDatabaseFromCustomLocation()
        {
            BGRepo.SetDefaultRepoContentModel(null);
        }

        public static void LoadDatabaseFromCustomLocation()
        {
            ClearDatabaseFromCustomLocation();

            //entering play mode- no need to load here!
            if (!EditorApplication.isPlaying && EditorApplication.isPlayingOrWillChangePlaymode) return;
            //do not load if playing in editor
            if (Application.isPlaying) return;


            var path = CustomDatabasePath;
            if (path == null) return;

            var database = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path);
            if (database == null) return;

            var defaultRepoAssetPath = Path.ChangeExtension(Path.GetFileName(path), null);
            BGRepo.DefaultRepoAssetPath = defaultRepoAssetPath;
            BGRepo.DefaultRepoAssetId = database.GetInstanceID();

            var content = File.ReadAllBytes(path);
            var customLoaderModel = new BGRepoCustomLoaderModel(new BGRepoCustomLoaderModel.DatabaseResource(BGRepo.DefaultRepoAssetPath, BGRepo.DefaultRepoAssetId, content));

            var folder = Path.GetDirectoryName(path);
            var folderInfo = new DirectoryInfo(folder);

            //partitions
            // AddFiles(folderInfo, customLoaderModel, defaultRepoAssetPath + "_p_*.bytes");
            // AddFiles(folderInfo, customLoaderModel, defaultRepoAssetPath + "_v_*.bytes");

            //localization 
            // AddFiles(folderInfo, customLoaderModel, defaultRepoAssetPath + "_locale_*.bytes");
            AddFiles(folderInfo, customLoaderModel, defaultRepoAssetPath + "_*.bytes");


            BGRepo.SetDefaultRepoContentModel(customLoaderModel);
        }

        private static void AddFiles(DirectoryInfo folderInfo, BGRepoCustomLoaderModel customLoaderModel, string searchPattern)
        {
            var localeFiles = folderInfo.GetFiles(searchPattern);
            foreach (var localeFile in localeFiles) customLoaderModel.Add(Path.GetFileNameWithoutExtension(localeFile.Name), new DatabaseResourceLazyLoader(localeFile));
        }

        public static void EnsureDatabaseIsLoaded()
        {
            if (BGRepo.DefaultRepoCustomLoaderModel != null) return;
            LoadDatabaseFromCustomLocation();
        }


        //================================================================================================
        //                                              Custom database location
        //================================================================================================

        private class DatabaseResourceLazyLoader : BGRepoCustomLoaderModel.DatabaseResource
        {
            private readonly FileInfo localeFile;

            public DatabaseResourceLazyLoader(FileInfo localeFile)
            {
                this.localeFile = localeFile;
            }

            public override byte[] Content
            {
                get
                {
                    var relativePath = BGEditorUtility.GetRelativePath(localeFile.FullName);
                    return AssetDatabase.LoadAssetAtPath<TextAsset>(relativePath).bytes;
                }
            }
        }
    }
}