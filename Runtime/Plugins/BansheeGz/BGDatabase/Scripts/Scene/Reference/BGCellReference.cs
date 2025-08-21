/*
<copyright file="BGCellReference.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Reference to the database cell with custom Editor GUI
    /// </summary>
    [Serializable]
    public class BGCellReference : BGFieldReference
    {
        public object Value
        {
            get => GetField().GetValue(GetEntity().Index);
            set => GetField().SetValue(GetEntity().Index, value);
        }

        //COPIED FROM BGEntityReference
        //referenced entity ID
        [SerializeField] private string entityId;

        //non serializable
        private BGEntity entity;
        private BGId lastEntityId;
        private string lastEntityIdStr;

        /// <summary>
        /// Retrieve the row using table and row IDs 
        /// </summary>
        public BGEntity GetEntity()
        {
            if (entity?.IsDeleted == false && entity.Meta?.IsDeleted == false && entity.Id == lastEntityId && string.CompareOrdinal(lastEntityIdStr, entityId) == 0) 
                return entity;

            var meta = Meta;
            if (meta == null) return null;
            lastEntityId = BGId.Parse(entityId);
            lastEntityIdStr = entityId;
            entity = meta.GetEntity(lastEntityId);
            return entity;
        }

        /// <summary>
        /// Reference a new row  
        /// </summary>
        public void SetEntity(BGEntity entity)
        {
            if (entity == null) Reset();
            else
            {
                var metaConstraintId = MetaIdConstraint;
                if (!metaConstraintId.IsEmpty && entity.MetaId != metaConstraintId)
                    throw new Exception("Can not assign the entity because the meta is wrong. Meta Ids mismatch "
                                        + entity.Meta.Id + "!=" + metaConstraintId);
                metaId = entity.MetaId.ToString();
                entityId = entity.Id.ToString();
                lastEntityId = entity.Id;
                lastEntityIdStr = entityId;
                this.entity = entity;
            }
        }

        /// <summary>
        /// Clear internal state
        /// </summary>
        public override void Reset()
        {
            base.Reset();
            entityId = null;
            entity = null;
            lastEntityId = BGId.Empty;
            lastEntityIdStr = entityId;
        }

        public override void ClearDatabaseReferences()
        {
            base.ClearDatabaseReferences();
            entity = null;
        }

        protected bool Equals(BGCellReference other) => base.Equals(other) && entityId == other.entityId;

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((BGCellReference)obj);
        }

        public override int GetHashCode()
        {
            unchecked { return (base.GetHashCode() * 397) ^ (entityId != null ? entityId.GetHashCode() : 0); }
        }
    }

    /// <summary>
    /// Reference to the database cell with custom Editor GUI and cell type T generic parameter
    /// </summary>
    [Serializable]
    public class BGCellReference<T> : BGCellReference
    {
        public T ValueCasted
        {
            get => (T)GetField().GetValue(GetEntity().Index);
            set => GetField().SetValue(GetEntity().Index, value);
        }
    }
}