/*
<copyright file="BGSettingsEditorModel.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    [Serializable]
    public partial class BGSettingsEditorModel : BGEditorSettingsI, ISerializationCallbackReceiver
    {
        public enum MetaOrderEnum : byte
        {
            Alphabetical,
            Physical
        }

        public const string DefaultRepoDnaGenerator = "Origine.BGDatabase.Editor.BGRepoDnaGenerator";
        public const string DefaultMonoBehaviorClassesGenerator = "Origine.BGDatabase.Editor.BGMonoBehaviorClassesGenerator";
        public const string DefaultPlaymakerActionsGenerator = "Origine.BGDatabase.Editor.BGPlaymakerActionsGenerator";
        public const string DefaultBoltUnitsGenerator = "Origine.BGDatabase.Editor.BGBoltUnitsGenerator";
        public const string DefaultFlowCanvasUnitsGenerator = "Origine.BGDatabase.Editor.BGFlowCanvasNodesGenerator";
        public const string DefaultBehaviorGenerator = "Origine.BGDatabase.Editor.BGBehaviorActionsGenerator";

        //popup entity select windows
        public const int SRWidthMin = 600;
        public const int SRHeightMin = 600;
        public const int MRWidthMin = 900;
        public const int MRHeightMin = 400;

        public string Version = "1.0";

        public float SRWidth = SRWidthMin;
        public float SRHeight = SRHeightMin;
        public float MRWidth = MRWidthMin;
        public float MRHeight = MRHeightMin;

        public float SRWidthProp
        {
            get => Math.Max(SRWidth, SRWidthMin);
            set
            {
                if (Mathf.Approximately(SRWidth, value)) return;
                SRWidth = Math.Min(Math.Max(value, SRWidthMin), Screen.currentResolution.width);
                BGSettingsEditor.FireChange();
            }
        }

        public float SRHeightProp
        {
            get => Math.Max(SRHeight, SRHeightMin);
            set
            {
                if (Mathf.Approximately(SRHeight, value)) return;
                SRHeight = Math.Min(Math.Max(value, SRHeightMin), Screen.currentResolution.height);
                BGSettingsEditor.FireChange();
            }
        }

        public float MRWidthProp
        {
            get => Math.Max(MRWidth, MRWidthMin);
            set
            {
                if (Mathf.Approximately(MRWidth, value)) return;
                MRWidth = Math.Min(Math.Max(value, MRWidthMin), Screen.currentResolution.width);
                BGSettingsEditor.FireChange();
            }
        }

        public float MRHeightProp
        {
            get => Math.Max(MRHeight, MRHeightMin);
            set
            {
                if (Mathf.Approximately(MRHeight, value)) return;
                MRHeight = Math.Min(Math.Max(value, MRHeightMin), Screen.currentResolution.height);
                BGSettingsEditor.FireChange();
            }
        }

        //split panes
        public float DatabaseLeftWidth = 300;
        public float ConfigLeftWidth = 300;
        public float SceneExplorerLeftWidth = 300;

        public float ExportLeftWidth = 300;

        // public float DataSourceLeftWidth = 300;
        public float PluginsLeftWidth = 300;
        public float AddonLeftWidth = 300;
        public float SettingsLeftWidth = 300;
        public float FilterLeftWidth = 200;

        //entity view
        public int EntityPagerSize = 40;

        //scriptable objects binding
        public bool InjectScriptableObjects;
        public bool SODetailedLog;

        //column widths
        public float ColumnWidthFieldId = 100;
        public float ColumnWidthFieldName = 200;
        public float ColumnWidthFieldIsSystem = 50;
        public float ColumnWidthFieldReadonly = 60;
        public float ColumnWidthFieldRequired = 50;
        public float ColumnWidthFieldIsName = 50;
        public float ColumnWidthFieldComment = 70;
        public float ColumnWidthFieldType = 150;
        public float ColumnWidthFieldAddon = 100;
        public float ColumnWidthFieldDefault = 100;
        public float ColumnWidthFieldSettings = 150;

        //related metas table columns
        public float ColumnWidthRelationInId = 100;
        public float ColumnWidthRelationInName = 250;
        public float ColumnWidthRelationInFrom = 150;


        //code generation settings
        public BGCodeGenDnaModel CodeGenRepoDna = new BGCodeGenDnaModel();
        public BGCodeGenMonoBehaviourModel CodeGenMonoBehaviorClasses = new BGCodeGenMonoBehaviourModel();
        public BGCodeGenPlaymakerModel CodeGenPlaymaker = new BGCodeGenPlaymakerModel();
        public BGCodeGenMTModel CodeGenMT = new BGCodeGenMTModel();
        public BGCodeGenBoltModel CodeGenBolt = new BGCodeGenBoltModel();
        public BGCodeGenFlowCanvasModel CodeGenFlowCanvas = new BGCodeGenFlowCanvasModel();
        public BGCodeGenBehaviorModel CodeGenBehavior = new BGCodeGenBehaviorModel();

        //backups
        public int BackUpInstant = BGBackups.DefaultInstantBackups;
        public int BackUpDaily = BGBackups.DefaultDailyBackups;
        public bool DoNotIncludeSettings;

        //settings for entity tables 
        public HashtableId2MetaTableConfig Id2MetaTableConfig = new HashtableId2MetaTableConfig();


        //list of sync jobs
        public List<BGSyncModel> SyncList = new List<BGSyncModel>();

        //list of datasources
        public List<BGDataSourceModel> DataSourceList = new List<BGDataSourceModel>();

        //delta mode
        public bool DeltaMode;
        public string DeltaPath;

        //keys
        public float ColumnWidthKeyId = 100;
        public float ColumnWidthKeyName = 150;
        public float ColumnWidthKeyFields = 200;
        public float ColumnWidthKeyConfig = 200;

        //meta list customization
        public bool ShowMetaListFilter;
        public List<BGMetaListViewModel> MetaListViewModels = new List<BGMetaListViewModel>();
        public string MetaListViewModelActive;

        //view table name column
        public int ViewTableNameWidth = 100;

        public HashtableId2FieldConfig Id2FieldConfig = new HashtableId2FieldConfig();

        public BGMetaListViewModel MetaListViewModelActiveModel
        {
            get
            {
                if (string.IsNullOrEmpty(MetaListViewModelActive)) return null;
                return MetaListViewModels.Find(model => string.Equals(MetaListViewModelActive, model.Id));
            }
        }

        public string PinnedSync;

        public bool TBBatchFolded;
        public bool TBSelectFolded;
        public bool TBFilterFolded;
        public bool TBPageFolded;

        public string LocalizationSettings;

        public int FieldsCount = 30;

        public string Merge2Db2;
        public string Merge3Db2;
        public string Merge3Db0;

        public MetaOrderEnum MetasOrder;

        //============================================================================
        //                                        Table config
        //============================================================================
        private BGMetaTableSettingsModel GetMetaTableConfig(BGId metaId) => BGUtil.Get(Id2MetaTableConfig, metaId);

        public float GetColumnWidthId(BGId metaId, int defaultValue = 40) => GetMetaTableConfig(metaId)?.WidthId ?? defaultValue;

        public float GetColumnWidthName(BGId metaId, float defaultValue = 100) => GetMetaTableConfig(metaId)?.WidthName ?? defaultValue;

        public float GetColumnWidth(BGId metaId, BGId fieldId, float defaultValue = 100) => GetMetaTableConfig(metaId)?.GetColumnWidth(fieldId, defaultValue) ?? defaultValue;

        public void SetColumnWidthId(BGId metaId, float value)
        {
            EnsureTableConfig(metaId).WidthId = value;
            BGSettingsEditor.FireChange();
        }

        public void SetColumnWidthName(BGId metaId, float value)
        {
            EnsureTableConfig(metaId).WidthName = value;
            BGSettingsEditor.FireChange();
        }

        public void SetColumnWidth(BGId metaId, BGId fieldId, float value) => EnsureTableConfig(metaId).SetColumnWidth(fieldId, value);

        private BGMetaTableSettingsModel EnsureTableConfig(BGId metaId)
        {
            var config = GetMetaTableConfig(metaId);
            if (config != null) return config;

            config = new BGMetaTableSettingsModel();
            Id2MetaTableConfig[metaId] = config;
            return config;
        }

        public bool GetFilterEnabled(BGId metaId) => GetMetaTableConfig(metaId)?.FilterEnabled == true;

        public void SetFilterEnabled(BGId metaId, bool filterEnabled)
        {
            var config = EnsureTableConfig(metaId);
            config.FilterEnabled = filterEnabled;
            BGSettingsEditor.FireChange();
        }

        public BGId GetSortField(BGId metaId)
        {
            var config = GetMetaTableConfig(metaId);
            if (config == null) return BGId.Empty;
            if (string.IsNullOrEmpty(config.SortFieldId)) return BGId.Empty;
            return BGId.Parse(config.SortFieldId);
        }

        public bool GetSortOrder(BGId metaId) => GetMetaTableConfig(metaId)?.SortFieldOrder == true;

        public void SetSortField(BGId metaId, BGId fieldId, bool sortOrder)
        {
            var config = EnsureTableConfig(metaId);
            config.SortFieldId = fieldId.ToString();
            config.SortFieldOrder = sortOrder;
            BGSettingsEditor.FireChange();
        }


        public string GetFilterValue(BGId metaId) => GetMetaTableConfig(metaId)?.Filter;

        public void SetFilterValue(BGId metaId, string filter)
        {
            var config = EnsureTableConfig(metaId);
            config.Filter = filter;
            BGSettingsEditor.FireChange();
        }

        public string[] GetFilterPresets(BGId metaId) => GetMetaTableConfig(metaId)?.FilterPresets;

        public void SetFilterPresets(BGId metaId, string[] presets)
        {
            var config = EnsureTableConfig(metaId);
            config.FilterPresets = presets;
            BGSettingsEditor.FireChange();
        }

        public BGId GetNameFieldId(BGId metaId) => GetMetaTableConfig(metaId)?.NameFieldId ?? BGId.Empty;

        public void SetNameFieldId(BGId metaId, BGId fieldId)
        {
            var config = EnsureTableConfig(metaId);
            config.NameFieldId = fieldId;
            BGSettingsEditor.FireChange();
        }

        public float GetRowHeight(BGId metaId)
        {
            var config = GetMetaTableConfig(metaId);
            if (config == null) return BGEditorUtility.MinRowHeight;
            return config.RowHeight;
        }

        public void SetRowHeight(BGId metaId, float rowHeight)
        {
            var config = EnsureTableConfig(metaId);
            config.RowHeight = rowHeight;
            BGSettingsEditor.FireChange();
        }

        public bool GetEntityChooserAdvanced(BGId metaId)
        {
            var config = GetMetaTableConfig(metaId);
            if (config == null) return false;
            return config.ACF;
        }

        public void SetEntityChooserAdvanced(BGId metaId, bool advanced)
        {
            var config = EnsureTableConfig(metaId);
            config.ACF = advanced;
            BGSettingsEditor.FireChange();
        }

        public void BeforeSave()
        {
            var toRemove = new List<BGId>(from pair in Id2MetaTableConfig where !BGRepo.I.HasMeta(pair.Key) select pair.Key);
            foreach (var id in toRemove) Id2MetaTableConfig.Remove(id);
        }

        public BGSyncModel FindJob(BGId id) => SyncList.Find(syncModel => syncModel.Id == id);

        public BGDataSourceModel FindDataSource(BGId id) => DataSourceList.Find(dsModel => dsModel.Id == id);

        //============================================================================
        //                                        Columns config
        //============================================================================
        //------------ hidden fields
        public List<string> GetHiddenFieldsList(BGId metaId) => GetConfigPresetList(metaId, model => model.HiddenColumns, preset => preset.HiddenColumns);

        public void AddHiddenField(BGId metaId, string columnId) => ColumnPresetAction(metaId,
            model =>
            {
                if (!model.HiddenColumns.Contains(columnId)) model.HiddenColumns.Add(columnId);
            },
            preset =>
            {
                if (!preset.HiddenColumns.Contains(columnId)) preset.HiddenColumns.Add(columnId);
            });

        public void RemoveHiddenField(BGId metaId, string columnId) => ColumnPresetAction(metaId,
            model => model.HiddenColumns.Remove(columnId),
            preset => preset.HiddenColumns.Remove(columnId));

        //------------ fields order
        public List<string> GetFieldsOrderList(BGId metaId) => GetConfigPresetList(metaId, model => model.OrderFields, preset => preset.OrderFields);

        public void SetFieldsOrderList(BGId metaId, List<string> fieldsOrderList) =>
            ColumnPresetAction(metaId, model => model.OrderFields = fieldsOrderList, preset => preset.OrderFields = fieldsOrderList);


        //------------ pinned columns
        public List<string> GetPinnedColumns(BGId metaId) => GetConfigPresetList(metaId, model => model.PinnedColumns, preset => preset.PinnedColumns);

        public void SetPinnedColumns(BGId metaId, List<string> pinned) =>
            ColumnPresetAction(metaId, model => model.PinnedColumns = pinned, preset => preset.PinnedColumns = pinned);

        //------------ presets
        public List<string> GetColumnPresetNames(BGId metaId) => GetMetaTableConfig(metaId)?.CP.ConvertAll(model => model.Name).ToList();

        public void RemoveColumnPreset(BGId metaId, int index)
        {
            var config = GetMetaTableConfig(metaId);
            if (config == null || index >= config.CP.Count) return;
            config.CP.RemoveAt(index);
        }

        public void RenameColumnPreset(BGId metaId, int index, string name)
        {
            var config = GetMetaTableConfig(metaId);
            if (config == null || index >= config.CP.Count) return;
            config.CP[index].Name = name;
        }

        public int AddColumnPreset(BGId metaId)
        {
            var presets = EnsureTableConfig(metaId).CP;
            presets.Add(new BGMetaTableSettingsModel.ColumnsPreset());
            return presets.Count - 1;
        }

        public int GetActiveColumnPreset(BGId metaId) => GetMetaTableConfig(metaId)?.ActivePreset ?? -1;
        public void SetActiveColumnPreset(BGId metaId, int index) => EnsureTableConfig(metaId).ActivePreset = index;

        //------------ utilities
        private List<T> GetConfigPresetList<T>(BGId metaId, Func<BGMetaTableSettingsModel, List<T>> getDefault, Func<BGMetaTableSettingsModel.ColumnsPreset, List<T>> getByPreset)
        {
            var model = GetMetaTableConfig(metaId);
            if (model == null) return null;
            if (model.ActivePreset < 0 || model.ActivePreset >= model.CP.Count) return getDefault(model);
            return getByPreset(model.CP[model.ActivePreset]);
        }

        private void ColumnPresetAction(BGId metaId, Action<BGMetaTableSettingsModel> defaultAction, Action<BGMetaTableSettingsModel.ColumnsPreset> presetAction)
        {
            var config = EnsureTableConfig(metaId);
            if (config.ActivePreset < 0 || config.ActivePreset >= config.CP.Count) defaultAction(config);
            else presetAction(config.CP[config.ActivePreset]);
            BGSettingsEditor.FireChange();
        }

        //============================================================================
        //                                        ISerializationCallbackReceiver
        //============================================================================
        public void OnBeforeSerialize()
        {
        }

        public void OnAfterDeserialize()
        {
            //to support obsolete settings
            if (Id2MetaTableConfig?.Count > 0)
            {
                foreach (var pair in Id2MetaTableConfig)
                {
                    if (pair.Value == null) continue;
                    var obsoleteHidden = pair.Value.HiddenFields;
                    if (obsoleteHidden?.Count > 0)
                    {
                        if (pair.Value.HiddenColumns == null || pair.Value.HiddenColumns.Count == 0)
                        {
                            if (pair.Value.HiddenColumns == null) pair.Value.HiddenColumns = new List<string>();
                            foreach (var id in obsoleteHidden) pair.Value.HiddenColumns.Add(id.ToString());
                        }
                        obsoleteHidden.Clear();
                    }
                }
            }
        }

        //============================================================================
        //                                        Utility classes
        //============================================================================

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        public class HashtableId2FieldConfig : BGHashtableIdKey<BGFieldConfigModel>
        {
        }

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        public class HashtableId2MetaTableConfig : BGHashtableIdKey<BGMetaTableSettingsModel>
        {
        }

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        public class HashtableId2Float : BGHashtableIdKey<float>
        {
        }
    }
}