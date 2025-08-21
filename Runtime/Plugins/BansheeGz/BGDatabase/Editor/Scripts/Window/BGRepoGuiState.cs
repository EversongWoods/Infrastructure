/*
<copyright file="BGRepoGuiState.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;
using UnityEngine.Serialization;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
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
        public string DatabaseCurrentEntityId;
        
        //nested
        public NestedTableInfo[] Nested; // <-for nested
        
        //reverse relation table
        public string RRelationId;
        public string RRelationTopMetaId;
        public string RRelationMetaId;
        public string RRelationOwnerMetaId;
        public string RRelationOwnerEntityId;

        //config
        public string ConfigCurrentMetaId;

        //merge
        public int MergePage;
        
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

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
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