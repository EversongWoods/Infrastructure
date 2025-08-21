/*
<copyright file="BGEntityReference.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Reference to the database row with custom Editor GUI
    /// </summary>
    [Serializable]
    public class BGEntityReference : BGMetaReference
    {
        //serializable
        //referenced entity ID
        [SerializeField] private string entityId;

        //non serializable
        private BGEntity entity;
        private BGId lastEntityId;
        private string lastEntityIdStr;
        public event EventHandler<EntityChangedEventArgs> OnEntityChanged;

        public BGEntityReference()
        {
        }

        public BGEntityReference(BGEntity entity) => SetEntity(entity);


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
            var oldEntity = OnEntityChanged != null ? GetEntity() : null;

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

            OnEntityChanged?.Invoke(this, new EntityChangedEventArgs(oldEntity, entity));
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

        protected bool Equals(BGEntityReference other) => base.Equals(other) && entityId == other.entityId;

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((BGEntityReference)obj);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return (base.GetHashCode() * 397) ^ (entityId != null ? entityId.GetHashCode() : 0);
            }
        }

        public class EntityChangedEventArgs : EventArgs
        {
            public readonly BGEntity OldEntity;
            public readonly BGEntity NewEntity;

            public EntityChangedEventArgs(BGEntity oldEntity, BGEntity newEntity)
            {
                OldEntity = oldEntity;
                NewEntity = newEntity;
            }
        }
    }

    /// <summary>
    /// Reference to the database row with additional row class reference (T)
    /// Different row classes are used by CodeGen addon generated classes (each table has it's own class, inherited from BGEntity)
    /// </summary>
    [Serializable]
    public abstract class BGEntityReference<T> : BGEntityReference where T : BGEntity
    {
        public event EventHandler<EntityChangedEventArgs2> OnEntityChanged2;

        /// <summary>
        /// Retrieve/assign the row with correct BGEntity subclass
        /// </summary>
        public T Entity
        {
            get => (T)GetEntity();
            set
            {
                var oldEntity = OnEntityChanged2 != null ? Entity : null;
                SetEntity(value);
                OnEntityChanged2?.Invoke(this, new EntityChangedEventArgs2(oldEntity, value));
            }
        }

        /// <inheritdoc/> 
        public override BGId MetaIdConstraint => TargetMetaId;

        /// <summary>
        /// Referenced table
        /// </summary>
        public abstract BGId TargetMetaId { get; }

        /// <summary>
        /// implicit cast to the entity with correct entity type 
        /// </summary>
        public static implicit operator T(BGEntityReference<T> reference) => reference.Entity;

        public class EntityChangedEventArgs2 : EventArgs
        {
            public readonly T OldEntity;
            public readonly T NewEntity;

            public EntityChangedEventArgs2(T oldEntity, T newEntity)
            {
                OldEntity = oldEntity;
                NewEntity = newEntity;
            }
        }
    }
}