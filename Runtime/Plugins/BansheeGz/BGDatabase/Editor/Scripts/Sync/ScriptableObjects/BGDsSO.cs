/*
<copyright file="BGDsSO.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.Serialization;

namespace Origine.BGDatabase.Editor
{
    /// <summary>
    /// Data source for ScriptableObjects format
    /// </summary>
    [Descriptor(Name = "ScriptableObjects")]
    public class BGDsSO : BGDataSource
    {
        //================================================ Fields
        /// <summary>
        /// folder path
        /// </summary>
        public string Folder;

        /// <summary>
        /// integration for Editor menu for creating SO
        /// </summary>
        public string MenuItem;

        /// <summary>
        /// C# sources folder path
        /// </summary>
        public string SourcesFolder;

        /// <summary>
        /// C# classes name prefix
        /// </summary>
        public string ClassNamePrefix = "S_";

        /// <summary>
        /// include reverse relation fields
        /// </summary>
        public bool IncludeReverseRelations;

        /// <summary>
        /// should assets be renamed on export
        /// </summary>
        public bool RenameAssetsOnExport;

        /// <summary>
        /// max file name size for scriptable object asset
        /// </summary>
        public int MaxFileNameLength;

        /// <summary>
        /// which meta/fields are included?
        /// </summary>
        public BGDsSOSettings Settings =  new BGDsSOSettings();

        //================================================ Props
        /// <inheritdoc/>
        public override string Error
        {
            get
            {
                if (string.IsNullOrEmpty(Folder)) return "No folder for scriptable objects is defined";
                if (Path.IsPathRooted(Folder)) return "Folder for scriptable objects should be relative path, not absolute";
                if (!Directory.Exists(RealFolder)) return "Folder for scriptable objects does not exist: " + RealFolder;
                if (string.IsNullOrEmpty(SourcesFolder)) return "No folder for C# sources defined";
                if (Path.IsPathRooted(SourcesFolder)) return "Folder for C# sources should be relative path, not absolute";
                if (!Directory.Exists(RealSourcesFolder)) return "Folder for C# sources does not exist: " + RealSourcesFolder;
                return null;
            }
        }
        
        /// <summary>
        /// final absolute folder path
        /// </summary>
        public string RealFolder => GetRealFolder(Folder);
        
        /// <summary>
        /// final absolute folder path for C# sources
        /// </summary>
        public string RealSourcesFolder => GetRealFolder(SourcesFolder);
        
        //================================================ Methods

        public string GetClassName(BGMetaEntity meta) => string.IsNullOrEmpty(ClassNamePrefix) ? meta.Name : ClassNamePrefix + meta.Name;

        //================================================ Config
        /// <inheritdoc/>
        public override string ConfigToString()
        {
            Settings?.Trim(BGRepo.I);
            var settings = new JsonSettings
            {
                Folder = Folder,
                SourcesFolder = SourcesFolder,
                ClassNamePrefix = ClassNamePrefix,
                MenuItem = MenuItem,
                IncludeReverseRelations = IncludeReverseRelations,
                SOSettings = Settings,
                RenameAssetsOnExport = RenameAssetsOnExport,
                MaxFileNameLength = MaxFileNameLength
            };
            return JsonUtility.ToJson(settings);
        }

        /// <inheritdoc/>
        public override void ConfigFromString(string config)
        {
            var settings = JsonUtility.FromJson<JsonSettings>(config);
            Folder = settings.Folder;
            SourcesFolder = settings.SourcesFolder;
            ClassNamePrefix = settings.ClassNamePrefix;
            MenuItem = settings.MenuItem;
            IncludeReverseRelations  = settings.IncludeReverseRelations ;
            Settings = settings.SOSettings;
            RenameAssetsOnExport = settings.RenameAssetsOnExport;
            MaxFileNameLength = settings.MaxFileNameLength;
        }

        //================================================ static
        private static string GetRealFolder(string folder)
        {
            if (string.IsNullOrEmpty(folder)) return folder;
            var isPathAbsolute = Path.IsPathRooted(folder);
            if (!isPathAbsolute) folder = Path.Combine(Application.dataPath, folder);
            return folder;
        }
        
        //================================================ nested

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        private class JsonSettings 
        {
            public string Folder;
            public string SourcesFolder;
            public string ClassNamePrefix;
            public string MenuItem;
            public bool IncludeReverseRelations;
            public BGDsSOSettings SOSettings =  new BGDsSOSettings();
            public bool RenameAssetsOnExport;
            public int MaxFileNameLength = 32;
        }
    }
}