/*
<copyright file="BGDataSourceModel.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.EF
{
    //do not make fields readonly!!!
    [Serializable]
    public partial class BGDataSourceModel : BGObjectWithNameI//, ISerializationCallbackReceiver
    {
        [SerializeField] private string DataSourceType;
        [SerializeField] private string Settings;
        [SerializeField] private string DataSourceName;
        [SerializeField] public string DataSourceId = BGId.NewId.ToString();

        public BGDataSource DataSource;

        public override string ToString()
        {
            return DataSourceName + ": " + DataSourceType;
        }

        public string Name
        {
            get { return DataSourceName; }
            set
            {
                if (string.Equals(DataSourceName, value)) return;
                DataSourceName = value;
                BGRuntimeEFSettings.FireChange();
            }
        }

        public BGId Id
        {
            get { return new BGId(DataSourceId); }
        }

        /*
        public void OnBeforeSerialize()
        {
            if (DataSource == null) return;
            DataSourceType = DataSource.GetType().FullName;
            Settings = DataSource.ConfigToString();
        }

        public void OnAfterDeserialize()
        {
            if (string.IsNullOrEmpty(DataSourceType)) return;
            DataSource = BGEditorUtility.Create<BGDataSource>(DataSourceType);

            if (string.IsNullOrEmpty(Settings)) return;
            DataSource.ConfigFromString(Settings);
        }
    */
    }
}