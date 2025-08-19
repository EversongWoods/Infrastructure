/*
<copyright file="BGRepoGuiState.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    [Serializable]
    public partial class BGRepoGuiState
    {
        //================================================================================================
        //                                              Fields
        //================================================================================================

        public int ActiveTab;

        //database
        public string DatabaseCurrentMetaId;
        public string DatabaseFilter;
        public int DatabasePage;
        public NestedTableInfo[] Nested; // <-for nested

        //config
        public string ConfigCurrentMetaId;

        //sync
        public string SyncCurrentId;
        public string DatasourceCurrentMetaId;
        public bool JobsSelected;

        //addon
        public string AddonCurrent;

        //settings
        public string SettingsCurrent;

        //================================================================================================
        //                                              Methods
        //================================================================================================

        public BGId GetId(string stringId)
        {
            var id = BGId.Empty;
            try
            {
                id = new BGId(stringId);
            }
            catch
            {
                // ignored
            }

            return id;
        }

        //================================================================================================
        //                                              Helper classes
        //================================================================================================

        [Serializable]
        public class NestedTableInfo
        {
            public string MetaId;
            public int Page;
            public string OwnerId;
        }

        public interface Statable
        {
            void To(BGRepoGuiState state);
            void From(BGRepoGuiState state);
        }
    }
}