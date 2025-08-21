/*
<copyright file="BGPlasticSCMStateDbA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGPlasticSCMStateDbA
    {
        public readonly BGPlasticSCMState state;
        public List<string> Files;

        protected BGPlasticSCMStateDbA(BGPlasticSCMState state) => this.state = state;

        public virtual void Reset() => Files = null;

        public static string GetFolder(string file) => Path.GetDirectoryName(file).Replace('\\', '/');
        public static string Combine(string path1, string path2) => Path.Combine(path1, path2).Replace('\\', '/');
        public static string ProjectRoot => Directory.GetParent(Application.dataPath).FullName;

        public abstract void Update();
        
        public static bool FilterDbFiles(List<string> files)
        {
            var mainFileFound = false;
            for (var i = files.Count - 1; i >= 0; i--)
            {
                var file = files[i];
                if (!file.EndsWith(BGPlasticSCMConstants.DbFileExtension) || !file.StartsWith(BGPlasticSCMConstants.DbFilePrefix)) files.RemoveAt(i);
                else if (!mainFileFound && file.Equals(BGPlasticSCMConstants.MainDbFileName)) mainFileFound = true;
            }

            return mainFileFound;
        }

        public static string GetBranchByCs(BGPlasticSCMCliHelper cli, int changeSet)
        {
            // cm log cs:## --csformat={branch}
            var branch = cli.ExecuteWithStringResult($"cm log cs:{changeSet} --csformat={{branch}}");
            if (branch.StartsWith("/")) branch = branch.Substring(1, branch.Length - 1);
            return branch;
        }

    }
}