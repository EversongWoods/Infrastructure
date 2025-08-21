/*
<copyright file="BGMetaNested.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// meta to use when nested field is used
    /// </summary>
    [MetaDescriptor(Name = "nested", ManagerType = "Origine.BGDatabase.Editor.BGMetaManagerNested", SkipInList = true)]
    public partial class BGMetaNested : BGMetaNested<BGEntity>
    {
        //========================================================================================
        //              Constructors
        //========================================================================================

        //for new models!
        public BGMetaNested(BGRepo repo, string name, BGMetaEntity owner) : base(repo, name)
        {
            if (owner == null)
            {
                Unregister();
                throw new BGException("Owner can not be null");
            }

            try
            {
                ownerRelationId = new BGFieldRelationSingle(this, owner.Name, owner) { System = true }.Id;
            }
            catch 
            {
                //is it possible?
                Unregister();
                throw;
            }
        }

        //for serialization of existing models!
        protected internal BGMetaNested(BGRepo repo, BGId id, string name) : base(repo, id, name)
        {
        }

        //========================================================================================
        //              Utilities
        //========================================================================================
        public static bool IsNestedRelation(BGFieldRelationSingleContract relationSingle) => relationSingle.Meta is BGMetaNestedContract nestedMeta && nestedMeta.OwnerRelationId == relationSingle.Id;
    }

    public abstract partial class BGMetaNested<T> : BGMetaEntityWithEntities<T>, BGMetaNestedContract where T : BGEntity
    {
        public const ushort CodeType = 2;
        public override ushort TypeCode => CodeType;

        //========================================================================================
        //              Fields
        //========================================================================================

        protected BGId ownerRelationId;

        /// <summary>
        /// owner meta
        /// </summary>
        public BGMetaEntity Owner => OwnerRelation.To;

        /// <summary>
        /// owner relation id
        /// </summary>
        public BGId OwnerRelationId => ownerRelationId;

        /// <summary>
        /// owner relation 
        /// </summary>
        public BGFieldRelationSingleContract OwnerRelation => (BGFieldRelationSingleContract)GetField(ownerRelationId);

        //========================================================================================
        //              Constructors
        //========================================================================================
        protected BGMetaNested(BGRepo repo, string name) : base(repo, name)
        {
        }

        protected BGMetaNested(BGRepo repo, BGId id, string name) : base(repo, id, name)
        {
        }
        //========================================================================================
        //              Factory
        //========================================================================================
        protected override Func<BGRepo, BGId, string, BGMetaEntity> CreateMetaFactory() => (repo, id, name) => new BGMetaNested(repo, id, name);

        //========================================================================================
        //              Configuration
        //========================================================================================
        /// <inheritdoc />
        public override string ConfigToString()
        {
            return JsonUtility.ToJson(new JsonConfig { OwnerRelationId = ownerRelationId.ToString() });
        }

        /// <inheritdoc />
        public override void ConfigFromString(string config)
        {
            ownerRelationId = new BGId(JsonUtility.FromJson<JsonConfig>(config).OwnerRelationId);
        }

        [Serializable]
        private struct JsonConfig
        {
            public string OwnerRelationId;
        }

        /// <inheritdoc />
        public override byte[] ConfigToBytes()
        {
            var writer = new BGBinaryWriter(20);
            //version
            writer.AddInt(1);
            //OwnerRelationId
            writer.AddId(ownerRelationId);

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
                {
                    ownerRelationId = reader.ReadId();
                    break;
                }
                default:
                {
                    throw new BGException("Unknown version: $", version);
                }
            }
        }

        //========================================================================================
        //              Utilities
        //========================================================================================
        /// <summary>
        /// Creates new entity and assign it to specified owner
        /// </summary>
        public BGEntity NewEntity(BGEntity owner)
        {
            CheckOwner(owner);
            return NewEntity(new BGMetaEntity.NewEntityContext(entity => entity.Set(ownerRelationId, owner)));
        }

        /// <summary>
        /// Creates new entity with known id and assign it to specified owner
        /// </summary>
        public BGEntity NewEntity(BGEntity owner, BGId entityId)
        {
            CheckOwner(owner);
            return NewEntity(new BGMetaEntity.NewEntityContext(entityId, entity => entity.Set(ownerRelationId, owner)));
        }

        /// <summary>
        /// Creates new entity and assign it to specified owner
        /// </summary>
        public BGEntity NewEntity(BGEntity owner, BGMetaEntity.NewEntityContext context)
        {
            CheckOwner(owner);
            var result = NewEntity(new BGMetaEntity.NewEntityContext(entity =>
            {
                entity.Set(ownerRelationId, owner);
                context?.Callback?.Invoke(entity);
            }));
            return result;
        }

        private void CheckOwner(BGEntity owner)
        {
            if (owner == null) return;
            if (owner.MetaId == OwnerRelation.ToId) return;
            
            var toMeta = OwnerRelation.To;
            if (toMeta != null) throw new BGException("Can not create a nested entity because the owner entity has a wrong meta, expected [$] actual [$]", toMeta.Name, owner.MetaName);
            throw new BGException("Can not create a nested entity because the owner entity has the wrong meta, expected meta ID [$] actual meta ID [$]", OwnerRelation.ToId, owner.MetaId);
        }

                /// <summary>
        /// Get nested list by owner
        /// </summary>
        public List<BGEntity> GetNested(BGEntity owner, List<BGEntity> result = null)
        {
            var ownerRelation = OwnerRelation;
            if (ownerRelation.To.Id != owner.Meta.Id)
                throw new BGException("Error from Nested meta $. Incorrect type of owner ($). The type should be equal to $", Name, owner.Meta.Name, ownerRelation.To.Name);

            if (result == null) result = new List<BGEntity>();
            else result.Clear(); 
            ownerRelation.GetRelatedIn(owner.Id, result);
            return result;
        }
        /// <summary>
        /// Get nested list by owner
        /// </summary>
        public List<T> GetNestedGeneric<T>(BGEntity owner, List<T> result = null) where T:BGEntity
        {
            var ownerRelation = OwnerRelation;
            if (ownerRelation.To.Id != owner.Meta.Id)
                throw new BGException("Error from Nested meta $. Incorrect type of owner ($). The type should be equal to $", Name, owner.Meta.Name, ownerRelation.To.Name);

            if (result == null) result = new List<T>();
            else result.Clear(); 
            ownerRelation.GetRelatedInGeneric(owner.Id, result);
            return result;
        }

        /// <summary>
        /// get owner for nested entity
        /// </summary>
        public BGEntity GetOwner(BGEntity nestedEntity) => nestedEntity?.Get<BGEntity>(ownerRelationId);

        /// <summary>
        /// get top level owner
        /// </summary>
        public BGMetaEntity TopLevelOwner
        {
            get
            {
                BGMetaEntity meta = this;
                var counter = 0;
                while (meta is BGMetaNestedContract metaNested && counter++ < 1000) meta = metaNested.Owner;
                if (counter >= 1000) throw new Exception("can not get meta top owner with over 1000 recursive calls");
                return meta;
            }
        }

        /// <summary>
        /// returns nested field from parent table
        /// </summary>
        public BGFieldNested OwnerNestedField => (BGFieldNested)Owner.FindField(field => field is BGFieldNested nested && nested.RelatedMeta.Id==Id);

    }
}