/*
<copyright file="BGSyncAssetsConfig.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    [Serializable]
    public class BGSyncAssetsConfig : ISerializationCallbackReceiver
    {
        //individual fields configurations
        [SerializeField] private List<BGSyncAssetsConfigField> fieldConfigs = new List<BGSyncAssetsConfigField>();

        //global params
        [SerializeField] private BGSyncAssetsConfigParameters globalParameters = new BGSyncAssetsConfigParameters();

        //individual fields configurations, indexed by field ID
        private Dictionary<BGId, BGSyncAssetsConfigField> fieldId2Config = new Dictionary<BGId, BGSyncAssetsConfigField>();

        public BGSyncAssetsConfigParameters GlobalParameters => globalParameters;


        //===================================================================================================================
        //                                    Serialization
        //===================================================================================================================
        /// <inheritdoc/>
        public void OnBeforeSerialize()
        {
            fieldConfigs.Clear();
            var ok = BGRepo.Ok;
            foreach (var pair in fieldId2Config)
            {
                if (ok && !BGRepo.I.HasField(pair.Key)) continue;
                fieldConfigs.Add(pair.Value);
            }
        }

        /// <inheritdoc/>
        public void OnAfterDeserialize()
        {
            fieldId2Config.Clear();
            foreach (var metaConfig in fieldConfigs)
            {
                if (!BGId.TryParse(metaConfig.id, out var metaId)) continue;
                fieldId2Config[metaId] = metaConfig;
            }
        }

        //===================================================================================================================
        //                                    Methods
        //===================================================================================================================
        public BGSyncAssetsConfigField GetFieldSettings(BGId fieldId) => fieldId2Config.TryGetValue(fieldId, out var result) ? result : null;

        public BGSyncAssetsConfigField EnsureFieldSettings(BGId fieldId)
        {
            var settings = GetFieldSettings(fieldId);
            if (settings != null) return settings;
            settings = new BGSyncAssetsConfigField { id = fieldId.ToString() };
            fieldId2Config.Add(fieldId, settings);
            return settings;
        }

        public void RemoveFieldSettings(BGId fieldId) => fieldId2Config.Remove(fieldId);
        public bool Has(BGId fieldId) => fieldId2Config.ContainsKey(fieldId);
        
        public BGSyncAssetsModeEnum GetFieldMode(BGId fieldId)
        {
            if (fieldId2Config.TryGetValue(fieldId, out var fieldConfig)) return fieldConfig.p.mode;
            return globalParameters.mode;
        }

        //===================================================================================================================
        //                                    Nested
        //===================================================================================================================

        [Serializable]
        public class BGSyncAssetsConfigParameters
        {
            public BGSyncAssetsModeEnum mode;
            public bool disableExport;
            public bool keepARatio;
            public bool disableImport;
            public string newAssetsFolder;
            public BGSyncAssetsInvalidReferenceEnum onEmptyRef;
            public BGSyncAssetsInvalidReferenceEnum onInvalidRef;

            public void CopyFrom(BGSyncAssetsConfigParameters other)
            {
                mode = other.mode;
                disableExport = other.disableExport;
                keepARatio = other.keepARatio;
                disableImport = other.disableImport;
                newAssetsFolder = other.newAssetsFolder;
                onEmptyRef = other.onEmptyRef;
                onInvalidRef = other.onInvalidRef;
            }
        }

        public enum BGSyncAssetsModeEnum : byte
        {
            Address,
            Asset,
        }

        public enum BGSyncAssetsInvalidReferenceEnum : byte
        {
            Skip,
            CreateNew,
        }

        [Serializable]
        public class BGSyncAssetsConfigField : BGObjectI
        {
            public string id;
            public BGSyncAssetsConfigParameters p = new BGSyncAssetsConfigParameters();

            public BGId Id => FieldId;

            public BGId FieldId => BGId.TryParse(id, out var result) ? result : BGId.Empty;
        }

        public void ForEachImageField(BGRepo repo, bool export, Action<BGField> action) => repo.ForEachMeta(meta => ForEachImageField(meta, export, action));

        public void ForEachImageField(BGMetaEntity meta, bool export, Action<BGField> action)
        {
            meta.ForEachField(action, field =>
            {
                if (!IsImageField(field)) return false;
                var fieldSettings = GetFieldSettings(field.Id);
                if (fieldSettings != null)
                {
                    if (fieldSettings.p.mode != BGSyncAssetsModeEnum.Asset) return false;
                    if (export && fieldSettings.p.disableExport) return false;
                    if (!export && fieldSettings.p.disableImport) return false;
                }
                else
                {
                    if (GlobalParameters.mode != BGSyncAssetsModeEnum.Asset) return false;
                    if (export && GlobalParameters.disableExport) return false;
                    if (!export && GlobalParameters.disableImport) return false;
                }
                return true;
            });
        }
        
        public static bool IsImageField(BGField field) => field is BGFieldUnitySprite || field is BGFieldUnityTexture || field is BGFieldUnityTexture2d;

        public bool IsFieldTransferredByValue(BGField field)
        {
            if (!IsImageField(field)) return false;
            var fieldSettings = GetFieldSettings(field.Id);
            if (fieldSettings != null) return fieldSettings.p.mode == BGSyncAssetsModeEnum.Asset;
            return GlobalParameters.mode == BGSyncAssetsModeEnum.Asset;
        }

        public BGSyncAssetsInvalidReferenceEnum GetFieldOnInvalidReference(BGId fieldId)
        {
            var fieldSettings = GetFieldSettings(fieldId);
            if (fieldSettings != null) return fieldSettings.p.onInvalidRef;
            return GlobalParameters.onInvalidRef;
        }
        public BGSyncAssetsInvalidReferenceEnum GetFieldOnEmptyReference(BGId fieldId)
        {
            var fieldSettings = GetFieldSettings(fieldId);
            if (fieldSettings != null) return fieldSettings.p.onEmptyRef;
            return GlobalParameters.onEmptyRef;
        }

        public void RemoveAssetFieldsPassedByValue(BGRepo repo, BGMergeSettingsEntity settings)
        {
            repo.ForEachMeta(meta =>
            {
                meta.ForEachField(field =>
                {
                    if (settings.IsFieldIncluded(field) && IsFieldTransferredByValue(field)) settings.ExcludeField(field);
                });
            });
        }

        public string GetNewAssetFolder(BGId fieldId)
        {
            var fieldSettings = GetFieldSettings(fieldId);
            if (fieldSettings != null) return fieldSettings.p.newAssetsFolder;
            return GlobalParameters.newAssetsFolder;
        }

        public bool GetFieldKeepAspectRatio(BGId fieldId)
        {
            var fieldSettings = GetFieldSettings(fieldId);
            if (fieldSettings != null) return fieldSettings.p.keepARatio;
            return GlobalParameters.keepARatio;
        }
    }
}