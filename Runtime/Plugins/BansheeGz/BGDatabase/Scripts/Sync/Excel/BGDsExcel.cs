/*
<copyright file="BGDsExcel.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

//DO NOT CHANGE NAMESPACE! we are stuck here because class is stored inside settings

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    /// <summary>
    /// Data source for Excel file
    /// </summary>
    [Descriptor(Name = "Excel")]
    public partial class BGDsExcel : BGDsFileBased, BGSyncNameMapConfig.BGNameConfigOwner
    {
        public const string ImplementationType = "Origine.BGDatabase.Editor.BGExcelService";
        public const string PluginPage = "https://www.Origine.com/BGDatabase/Downloads/EditorExcel";

        public BGSyncNameMapConfig NameMapConfig { get; set; }
        public bool NameMapConfigEnabled { get; set; }
        public BGSyncIdConfig IdConfig { get; set; }
        public bool IdConfigEnabled { get; set; }
        public BGSyncRelationsConfig RelationsConfig { get; set; }
        public bool RelationsConfigEnabled { get; set; }
        public BGSyncDisabledConfig DisabledConfig { get; set; }
        
        public bool AssetsConfigEnabled { get; set; }
        public BGSyncAssetsConfig AssetsConfig { get; set; }

        public List<string> NestedIdsFullPath = new List<string>();
        public List<string> FormulaIdsByValue = new List<string>();

        public BGSyncHeaderRowConfig HeaderRowConfig { get; set; }
        public bool HeaderRowConfigEnabled { get; set; }
        public string ControllerClass;
        
        /// <summary>
        /// Initialize Excel delegate implementation if it's available
        /// </summary>
        public static BGExcelServiceI Service
        {
            get
            {
                var type = BGUtil.GetType(ImplementationType);
                if (type == null) return null;
                try
                {
                    var service = Activator.CreateInstance(type) as BGExcelServiceI;
                    return service;
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                    return null;
                }
            }
        }

        public object Controller
        {
            get
            {
                if (string.IsNullOrEmpty(ControllerClass)) return null;
                var controllerType = BGUtil.GetType(ControllerClass);
                if (controllerType == null) throw new Exception("Can not load controller type " + ControllerClass);
                return Activator.CreateInstance(controllerType);
            }
        }

        /// <inheritdoc/>
        public override string ConfigToString()
        {
            if (NameMapConfigEnabled && NameMapConfig != null) NameMapConfig.Trim();
            return JsonUtility.ToJson(new Settings
            {
                Path = Path,
                NameMapConfig = NameMapConfig,
                NameMapConfigEnabled = NameMapConfigEnabled,
                IdConfig = IdConfigEnabled ? IdConfig : null,
                IdConfigEnabled = IdConfigEnabled,
                RelationsConfig = RelationsConfigEnabled ? RelationsConfig : null,
                RelationsConfigEnabled = RelationsConfigEnabled,
                DisabledConfig = DisabledConfig,
                ActionsType = ActionsType,
                AssetsConfig = AssetsConfigEnabled ? AssetsConfig : null,
                AssetsConfigEnabled = AssetsConfigEnabled,
                NestedIdsFullPath = NestedIdsFullPath,
                FormulaIdsByValue = FormulaIdsByValue,
                
                HeaderRowConfigEnabled = HeaderRowConfigEnabled,
                HeaderRowConfig = HeaderRowConfig,
                ControllerClass = ControllerClass, 
            });
        }

        /// <inheritdoc/>
        public override void ConfigFromString(string config)
        {
            var settings = JsonUtility.FromJson<Settings>(config);
            Path = settings.Path;
            NameMapConfig = settings.NameMapConfig;
            NameMapConfigEnabled = settings.NameMapConfigEnabled;
            IdConfig = settings.IdConfig;
            IdConfigEnabled = settings.IdConfigEnabled;
            RelationsConfig = settings.RelationsConfig;
            RelationsConfigEnabled = settings.RelationsConfigEnabled;
            DisabledConfig = settings.DisabledConfig;
            ActionsType = settings.ActionsType;
            AssetsConfigEnabled = settings.AssetsConfigEnabled;
            AssetsConfig = settings.AssetsConfig;
            NestedIdsFullPath = settings.NestedIdsFullPath;
            FormulaIdsByValue = settings.FormulaIdsByValue;
            
            HeaderRowConfigEnabled = settings.HeaderRowConfigEnabled;
            HeaderRowConfig = settings.HeaderRowConfig;
            ControllerClass = settings.ControllerClass;
        }

        /// <summary>
        /// if the Excel file is xml based 
        /// </summary>
        public static bool UseXml(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            var extension = System.IO.Path.GetExtension(path);
            return ".xlsx".Equals(extension, StringComparison.OrdinalIgnoreCase) || "xlsx".Equals(extension, StringComparison.OrdinalIgnoreCase);
        }
        public void TrimNestedIdsFullPath() => BGSyncUtil.TrimFields(NestedIdsFullPath, BGSyncUtil.IsNestedOwnerRelation);

        public void TrimFormulaIdsByValue() => BGSyncUtil.TrimFields(FormulaIdsByValue, BGSyncUtil.IsFormulaField);

        [Serializable]
        protected class Settings : BGDsFileBased.Settings
        {
            public ActionsTypeEnum ActionsType;
            public BGSyncNameMapConfig NameMapConfig;
            public bool NameMapConfigEnabled;
            public bool IdConfigEnabled;
            public bool RelationsConfigEnabled;
            public BGSyncIdConfig IdConfig;
            public BGSyncDisabledConfig DisabledConfig;
            public BGSyncRelationsConfig RelationsConfig;
            public BGSyncAssetsConfig AssetsConfig;
            public bool AssetsConfigEnabled;
            public List<string> NestedIdsFullPath = new List<string>();
            public List<string> FormulaIdsByValue = new List<string>();
            public BGSyncHeaderRowConfig HeaderRowConfig;
            public bool HeaderRowConfigEnabled;
            public string ControllerClass;

        }
    }
}