/*
<copyright file="BGSyncHeaderRowConfig.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Serializable configuration for header row position
    /// </summary>
    [Serializable]
    public class BGSyncHeaderRowConfig : ISerializationCallbackReceiver
    {
        [SerializeField] private List<BGSyncHeaderRowConfigMeta> metaConfigs = new List<BGSyncHeaderRowConfigMeta>();
        
        //individual table configurations, indexed by meta ID
        private Dictionary<BGId, BGSyncHeaderRowConfigMeta> metaId2Config = new Dictionary<BGId, BGSyncHeaderRowConfigMeta>();
        public int CountMetas => metaId2Config.Count;

        //===================================================================================================================
        //                                    Methods
        //===================================================================================================================
        public int GetHeaderRowPosition(BGId metaId)
        {
            if (metaId2Config.TryGetValue(metaId, out var metaConfig)) return metaConfig.Position < 1 ? 1 : metaConfig.Position;
            return 1;
        }
        public void SetHeaderRowPosition(BGId metaId, int position) => EnsureMetaConfig(metaId).position = position;
        public bool HasMetaConfig(BGId metaId) => metaId2Config.ContainsKey(metaId);
        public bool RemoveMetaSetting(BGId metaId) => metaId2Config.Remove(metaId);
        public BGSyncHeaderRowConfigMeta EnsureMetaConfig(BGId metaId)
        {
            if (metaId2Config.TryGetValue(metaId, out var result)) return result;
            result = new BGSyncHeaderRowConfigMeta { metaIdStr = metaId.ToString() };
            metaId2Config.Add(metaId, result);
            return result;
        }

        public static int GetHeaderRow(BGSyncHeaderRowConfig config, BGId metaId)
        {
            if (config == null) return 1;
            var position = config.GetHeaderRowPosition(metaId);
            return position < 1 ? 1 : position;
        }
        //===================================================================================================================
        //                                    Serialization
        //===================================================================================================================
        /// <inheritdoc/>
        public void OnBeforeSerialize()
        {
            metaConfigs.Clear();
            var ok = BGRepo.Ok;
            foreach (var pair in metaId2Config)
            {
                if (ok && !BGRepo.I.HasMeta(pair.Key)) continue;
                metaConfigs.Add(pair.Value);
            }
        }

        /// <inheritdoc/>
        public void OnAfterDeserialize()
        {
            metaId2Config.Clear();
            foreach (var metaConfig in metaConfigs)
            {
                if (!BGId.TryParse(metaConfig.metaIdStr, out var metaId)) continue;
                metaId2Config[metaId] = metaConfig;
            }
        }

        //===================================================================================================================
        //                                    Nested classes
        //===================================================================================================================
        
        /// <summary>
        /// serializable data container for single table ID config
        /// </summary>
        [Serializable]
        public class BGSyncHeaderRowConfigMeta : BGObjectI
        {
            public string metaIdStr;
            public int position;

            /// <summary>
            /// Table ID
            /// </summary>
            public BGId MetaId => BGId.TryParse(metaIdStr, out var result) ? result : BGId.Empty;

            /// <summary>
            /// Table ID
            /// </summary>
            public BGId Id => MetaId;

            /// <summary>
            /// header row position
            /// </summary>
            public int Position => position < 1 ? 1 : position;
        }
    }
}