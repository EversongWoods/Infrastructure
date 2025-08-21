/*
<copyright file="BGListViewDs.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGListViewDs : BGListView<BGDataSourceModel>
    {
        public BGListViewDs() : base("DataSources", null)
        {
            Provider = () => BGSettingsEditor.Model.DataSourceList;
        }

        protected override void ItemUi(BGDataSourceModel item, GUIStyle guiStyle, bool isCurrent)
        {
            var type = "unknown";
            try
            {
                type = BGAttribute.GetName(item.DataSource.GetType());
            }
            catch
            {
                // ignored
            }

            GUILayout.Label("[" + type + "] " + item.Name, guiStyle, GUILayout.Height(BGEditorUtility.MinRowHeight));
        }
    }
}