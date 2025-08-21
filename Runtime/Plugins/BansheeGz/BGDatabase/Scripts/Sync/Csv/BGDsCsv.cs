/*
<copyright file="BGDsCsv.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Data source for Csv format
    /// </summary>
    [Descriptor(Name = "Csv")]
    public class BGDsCsv : BGDataSource
    {
       
        /// <summary>
        /// folder path
        /// </summary>
        public string Folder;

        /// <summary>
        /// separator for values (comma is default)
        /// </summary>
        public string Separator;

        /// <inheritdoc/>
        public override string Error
        {
            get
            {
                if (string.IsNullOrEmpty(Folder)) return "No folder defined";
                if (!Directory.Exists(RealFolder)) return "Folder does not exist: " + Folder;
                return null;
            }
        }
        
        /// <summary>
        /// final absolute folder path
        /// </summary>
        public string RealFolder
        {
            get
            {
                var path = Folder;
                if (string.IsNullOrEmpty(path)) return path;
                var isPathAbsolute = System.IO.Path.IsPathRooted(path);
                if (!isPathAbsolute) path = System.IO.Path.Combine(Application.dataPath, path);
                return path;
            }
        }
        
        /// <inheritdoc/>
        public override string ConfigToString()
        {
            var settings = new Settings
            {
                Folder = Folder,
                Separator = Separator,
            };
            return JsonUtility.ToJson(settings);
        }

        /// <inheritdoc/>
        public override void ConfigFromString(string config)
        {
            var settings = JsonUtility.FromJson<Settings>(config);
            Folder = settings.Folder;
            Separator = settings.Separator;
        }

        
        [Serializable]
        protected class Settings 
        {
            public string Folder;
            public string Separator;
        }


    }
}