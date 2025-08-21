/*
<copyright file="BGPlasticSCMStateDb1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using System.IO;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGPlasticSCMStateDb1 : BGPlasticSCMStateDbA
    {
        public string Folder;

        public BGPlasticSCMStateDb1(BGPlasticSCMState state) : base(state)
        {
        }

        public override void Reset()
        {
            base.Reset();
            Folder = null;
        }

        // should be run on main thread
        public void UpdateOnMainThread()
        {
            if (BGRepo.DefaultRepoAssetId != 0)
            {
                var assetPath = AssetDatabase.GetAssetPath(BGRepo.DefaultRepoAssetId);
                if (assetPath != null)
                {
                    Folder = GetFolder(assetPath);
                    var files = Directory.GetFiles(Folder, $"{BGPlasticSCMConstants.DbFilePrefix}*{BGPlasticSCMConstants.DbFileExtension}", SearchOption.TopDirectoryOnly);
                    Files = new List<string>();
                    foreach (var file in files) Files.Add(Path.GetFileName(file));
                }
            }
        }

        public override void Update()
        {
        }

        public string LocalDbFilePath => GetLocalFilePath(BGPlasticSCMConstants.MainDbFileName);
        public string GetLocalFilePath(string fileName) => Path.Combine(Path.Combine(ProjectRoot, Folder), fileName);
    }
}