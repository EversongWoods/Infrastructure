/*
<copyright file="BGRepoSavingContext.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGRepoSavingContext
    {
        private readonly List<SavingResource> resources = new List<SavingResource>();
        private readonly List<Action> postProcessActions = new List<Action>();
        public bool FileExport;
        
        public void Add(SavingResource resource) => resources.Add(resource);

        public void AddPostProcessAction(Action action) => postProcessActions.Add(action);

        public void Commit()
        {
            //check file access permissions
            foreach (var resource in resources)
                if (!File.Exists(resource.path))
                    using (var fs = new FileStream(resource.path, FileMode.CreateNew, FileAccess.Write)) { }
                else
                    using (var fs = new FileStream(resource.path, FileMode.Open, FileAccess.Write)) { }

            //we can use a folder to refresh assets IF more than one asset to refresh and no subfolders & no other files except database files
            DirectoryInfo folderInfo = null;
            if (resources.Count > 1)
            {
                var file = resources[0].path;
                var folder = Path.GetDirectoryName(file);
                var info = new DirectoryInfo(folder);
                if (info.Exists  && info.GetDirectories().Length == 0 && info.GetFiles().Length <= resources.Count * 2) folderInfo = info;
            }

            foreach (var resource in resources)
            {
                File.WriteAllBytes(resource.path, resource.content);
                if (folderInfo != null) continue;

                var pathToImport = resource.path;
                if (resource.IsPathAbsolute) pathToImport = BGEditorUtility.GetRelativePath(pathToImport);
                AssetDatabase.ImportAsset(pathToImport);
            }

            //batch update
            if (folderInfo != null && !FileExport)
            {
                var pathToImport = BGEditorUtility.GetRelativePath(folderInfo.FullName);
                AssetDatabase.ImportAsset(pathToImport, ImportAssetOptions.ImportRecursive);
            }

            foreach (var postProcessAction in postProcessActions) postProcessAction();

            resources.Clear();
        }

        public BGRepoSavingContext Clone(string folder)
        {
            var clone = new BGRepoSavingContext();
            foreach (var resource in resources)
            {
                var filePath = Path.GetFileName(resource.path);
                var newBasePath = Path.Combine(folder, filePath);
                clone.Add(new SavingResource(newBasePath,  resource.content, true));
            }
            return clone;
        }

        public class SavingResource
        {
            public readonly string path;
            public readonly byte[] content;
            public readonly bool IsPathAbsolute;

            public SavingResource(string path, byte[] content)
            {
                this.path = path;
                this.content = content;
            }

            public SavingResource(string path, byte[] content, bool isPathAbsolute)
            {
                this.path = path;
                this.content = content;
                IsPathAbsolute = isPathAbsolute;
            }

            public override string ToString()
            {
                return path;
            }
        }
    }
}