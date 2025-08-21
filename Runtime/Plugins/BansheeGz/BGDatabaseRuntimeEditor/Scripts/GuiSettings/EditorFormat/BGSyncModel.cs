/*
<copyright file="BGSyncModel.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.EF
{
    //do not make fields readonly!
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


        //do not make readonly!
        public BGMergeSettingsEntity SettingsEntity = new BGMergeSettingsEntity();
        
        public BGMergeSettingsMeta SettingsMeta = new BGMergeSettingsMeta();

        public string Log { get; set; }

        public BGSyncModel()
        {
            SettingsEntity.OnChange += FireChangeEvent;
            SettingsMeta.OnChange += FireChangeEvent;
        }

        private void FireChangeEvent()
        {
            BGRuntimeEFSettings.FireChange();
        }

        public string Name
        {
            get { return SyncName; }
        }

        public BGId Id
        {
            get { return new BGId(SyncId); }
        }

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