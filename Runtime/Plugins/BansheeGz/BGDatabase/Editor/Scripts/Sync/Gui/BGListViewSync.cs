/*
<copyright file="BGListViewSync.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGListViewSync : BGListView<BGSyncModel>
    {
        public BGListViewSync() : base("Jobs", null)
        {
            Provider = () => BGSettingsEditor.Model.SyncList;
        }

        protected override void ItemUi(BGSyncModel item, GUIStyle guiStyle, bool isCurrent)
        {
            var type = "unknown";
            try
            {
                type = BGAttribute.GetName(BGUtil.GetType(item.JobType));
            }
            catch (Exception)
            {
                // ignored
            }

            GUILayout.Label("[" + type + "] " + item.Name, guiStyle, GUILayout.Height(BGEditorUtility.MinRowHeight));
        }
    }
}