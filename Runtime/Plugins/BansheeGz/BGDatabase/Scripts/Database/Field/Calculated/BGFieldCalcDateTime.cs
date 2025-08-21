/*
<copyright file="BGFieldCalcDateTime.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// calculated long field. 
    /// </summary>
    [FieldDescriptor(Name = "calculatedDateTime", Folder = "Calculated", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerCalcDateTime")]
    public class BGFieldCalcDateTime : BGFieldCalcA<DateTime>
    {
        public const ushort CodeType = 112;
        /// <inheritdoc/>
        public override ushort TypeCode => CodeType;
        
        private string customFormat;

        //================================================================================================
        //                                              Props
        //================================================================================================
        public string CustomFormat
        {
            get => customFormat;
            set
            {
                if (customFormat == value) return;
                customFormat = value;
                events.MetaWasChanged(Meta);
            }
        }

        //================================================================================================
        //                                              Constructors
        //================================================================================================
        public BGFieldCalcDateTime(BGMetaEntity meta, string name) : base(meta, name)
        {
        }

        protected internal BGFieldCalcDateTime(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Factory
        //================================================================================================
        /// <inheritdoc/>
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => (meta, id, name) => new BGFieldCalcDateTime(meta, id, name);

        //================================================================================================
        //                                              Methods
        //================================================================================================
        /// <inheritdoc/>
        public override BGCalcTypeCode ResultCode => BGCalcTypeCodeRegistry.DateTime;
        
        //================================================================================================
        //                                              Config serialization
        //================================================================================================
        /// <inheritdoc/>
        public override string ConfigToString()
        {
            if (Graph == null) return null;
            var config = new JsonConfig
            {
                Graph = new BGCalcSaverString(Graph).Save(),
                CustomFormat = customFormat
            };
            return JsonUtility.ToJson(config);
        }

        /// <inheritdoc/>
        public override void ConfigFromString(string config)
        {
            if (string.IsNullOrEmpty(config)) return;
            var configObj = JsonUtility.FromJson<JsonConfig>(config);
            if (configObj == null || string.IsNullOrEmpty(configObj.Graph)) return;
            SetGraphNoEvent(BGCalcGraph.ExistingGraph());
            Graph.FromJsonString(configObj.Graph);
            customFormat = configObj.CustomFormat;
        }

        /// <inheritdoc/>
        public override byte[] ConfigToBytes()
        {
            var writer = new BGBinaryWriter(Graph == null ? 8 : 1024);

            //version
            writer.AddInt(1);

            //has default graph?
            writer.AddBool(Graph != null);

            //serialize graph
            if (Graph != null) writer.AddByteArray(Graph.ToBytes());

            writer.AddString(customFormat);
            
            return writer.ToArray();
        }

        /// <inheritdoc/>
        public override void ConfigFromBytes(ArraySegment<byte> config)
        {
            var reader = new BGBinaryReader(config);
            var version = reader.ReadInt();
            switch (version)
            {
                case 1:
                {
                    var hasGraph = reader.ReadBool();
                    if (hasGraph)
                    {
                        SetGraphNoEvent(BGCalcGraph.ExistingGraph());
                        Graph.FromBytes(reader.ReadByteArray());
                    }
                    customFormat = reader.ReadString();
                    break;
                }
                default:
                    throw new BGException("Unsupported version: $", version);
            }
        }

        [Serializable]
        private class JsonConfig
        {
            public string Graph;
            public string CustomFormat;
        }

    }
}