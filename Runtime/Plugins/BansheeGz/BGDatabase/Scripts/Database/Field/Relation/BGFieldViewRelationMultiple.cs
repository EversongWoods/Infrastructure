/*
<copyright file="BGFieldViewRelationMultiple.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// view multiple relation Field 
    /// </summary>
    [FieldDescriptor(Name = "viewRelationMultiple", Folder = "Relation", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerViewRelationMultiple")]
    public class BGFieldViewRelationMultiple : BGFieldManyRelationsMultiple, BGFieldViewRelationI
    {
        public new const ushort CodeType = 98;
        
        /// <inheritdoc/>
        public override ushort TypeCode => CodeType;
        
        private BGMetaView view;
        private BGId viewId;

        /// <summary>
        /// Related view
        /// </summary>
        public BGMetaView View
        {
            get
            {
                if (view != null) return view;
                view = Repo.GetView(viewId);
                return view;
            }
        }

        public BGId ViewId => viewId;

        //third parameter to base constructor is not used
        public BGFieldViewRelationMultiple(BGMetaEntity meta, string name, BGMetaView to) : base(meta, name, new List<BGMetaEntity>(){meta})
        {
            if (to == null)
            {
                Meta.Unregister(this);
                throw new BGException("'To' view can not be null or empty");
            }

            this.view = to;
            viewId = to.Id;
        }

        internal BGFieldViewRelationMultiple(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }
        
        //================================================================================================
        //                                              Factory
        //================================================================================================
        /// <inheritdoc/>
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => (meta, id, name) => new BGFieldViewRelationMultiple(meta, id, name);

        //================================================================================================
        //                                              Overrides
        //================================================================================================
        /// <inheritdoc/>
        public override List<BGMetaEntity> RelatedMetas => View.Metas;
        public override List<BGId> ToIds => new List<BGId>(View.Mappings.IncludedMetas);
        /// <inheritdoc/>
        public override  void RemoveRelatedMeta(BGMetaEntity metaEntity) => OnRemoveRelatedMeta(metaEntity);

        /// <inheritdoc/>
        public override void AddRelatedMeta(BGMetaEntity metaEntity)
        {
        }

        protected override void CheckMetaId(BGEntity entity)
        {
            if(!View.Mappings.IsIncluded(entity.MetaId)) throw new BGException("Can not assign entity [$] as related entity for field [$]: meta [$] is not included in view [$]!", 
                entity.FullName, FullName, entity.MetaName, View.Name);

        }
        
        //================================================================================================
        //                                              Configuration
        //================================================================================================
        /// <inheritdoc />
        public override string ConfigToString() => JsonUtility.ToJson(new JsonConfig { ViewId = viewId.ToString(), ReverseListOrdered = isReversedListOrderIgnored});

        /// <inheritdoc />
        public override void ConfigFromString(string config)
        {
            if (string.IsNullOrEmpty(config)) return;
            var fromJson = JsonUtility.FromJson<JsonConfig>(config);
            view = null;
            BGId.TryParse(fromJson.ViewId, out viewId);
            isReversedListOrderIgnored = fromJson.ReverseListOrdered;
            ReverseCache.IsOrderIgnored = isReversedListOrderIgnored;
        }

        [Serializable]
        private struct JsonConfig
        {
            public string ViewId;
            public bool ReverseListOrdered;
        }

        /// <inheritdoc />
        public override byte[] ConfigToBytes()
        {
            var writer = new BGBinaryWriter(21);
            //version
            writer.AddInt(2);
            //view Id
            writer.AddId(viewId);
            
            //v2
            writer.AddBool(isReversedListOrderIgnored);

            return writer.ToArray();
        }

        /// <inheritdoc />
        public override void ConfigFromBytes(ArraySegment<byte> config)
        {
            var reader = new BGBinaryReader(config);
            var version = reader.ReadInt();
            switch (version)
            {
                case 1:
                case 2:
                {
                    view = null;
                    viewId = reader.ReadId();

                    if (version >= 2)
                    {
                        isReversedListOrderIgnored = reader.ReadBool();
                        ReverseCache.IsOrderIgnored = isReversedListOrderIgnored;
                    }
                    
                    break;
                }
                default:
                    throw new BGException("Unknown version: $", version);
            }
        }
    }
}