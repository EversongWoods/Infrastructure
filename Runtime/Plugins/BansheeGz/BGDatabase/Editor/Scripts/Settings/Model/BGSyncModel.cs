/*
<copyright file="BGSyncModel.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    //do not make fields readonly!
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    [Serializable]
    public partial class BGSyncModel : BGObjectWithNameI, ISerializationCallbackReceiver
    {
        public string JobType;
        public string Settings;
        public string SyncName;
        public string SyncId = BGId.NewId.ToString();
        public string DataSourceId;
        public bool UpdateIdsOnImport = true;
        public bool TransferRowsOrder;
        public bool PrintWarnings;
        public BGDataSource.ActionsTypeEnum ActionsType;


        //do not make readonly!
        public BGMergeSettingsEntity SettingsEntity = new BGMergeSettingsEntity();

        public BGMergeSettingsMeta SettingsMeta = new BGMergeSettingsMeta();

        public string Log { get; set; }
        public string LastRunTime { get; set; }
        public int WarningCount { get; set; }

        public BGSyncModel()
        {
            SettingsEntity.OnChange += FireChangeEvent;
            SettingsMeta.OnChange += FireChangeEvent;
        }

        private void FireChangeEvent()
        {
            BGSettingsEditor.FireChange();
        }

        public string Name => SyncName;

        public BGId Id => new BGId(SyncId);

        public override string ToString()
        {
            return SyncName + ": " + JobType;
        }

        //================================================================================================
        //                                              Serialization
        //================================================================================================
        public void OnBeforeSerialize()
        {
        }

        public void OnAfterDeserialize()
        {
            SettingsEntity.ForEachSetting(settings => settings.OnChange += FireChangeEvent);
            SettingsMeta.ForEachSetting(settings => settings.OnChange += FireChangeEvent);
        }
    }
}