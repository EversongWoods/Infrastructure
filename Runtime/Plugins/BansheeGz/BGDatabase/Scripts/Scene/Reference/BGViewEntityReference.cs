using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    [Serializable]
    public class BGViewEntityReference : BGViewReference
    {
        //static 
        private static readonly BGObjectPoolNTS<EntityChangedEventArgs> Pool = new BGObjectPoolNTS<EntityChangedEventArgs>(() => new EntityChangedEventArgs(Pool));

        //serializable
        [SerializeField] protected long metaIdKey1;
        [SerializeField] protected long metaIdKey2;
        [SerializeField] protected long entityIdKey1;
        [SerializeField] protected long entityIdKey2;

        //non serializable
        private BGEntity entity;

        //events
        public event EventHandler<EntityChangedEventArgs> OnEntityChanged;


        /// <summary>
        /// Retrieve the row using table and row IDs 
        /// </summary>
        public BGEntity GetEntity()
        {
            if (entity?.IsDeleted == false && entity.Meta?.IsDeleted == false && entity.Id.IsEqual(entityIdKey1, entityIdKey2)) return entity;

            var meta = BGRepo.I.GetMeta(new BGId(metaIdKey1, metaIdKey2));
            if (meta == null) return null;
            entity = meta.GetEntity(new BGId(entityIdKey1, entityIdKey2));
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
                var view = View;
                if (view == null) throw new Exception("Can not assign the entity because the view is not set yet. Set the view first");
                if (!view.Mappings.IncludedMetasIds.Contains(entity.MetaId)) throw new Exception($"Can not assign the entity because the view {view.Name} does not include meta {entity.MetaName}");
                entity.MetaId.ToLongKeys(out metaIdKey1, out metaIdKey2);
                entity.Id.ToLongKeys(out entityIdKey1, out entityIdKey2);
                this.entity = entity;
            }

            if (OnEntityChanged != null)
            {
                using var @event = Pool.Get();
                @event.OldEntity = oldEntity;
                @event.NewEntity = entity;
                OnEntityChanged?.Invoke(this, @event);
            }
        }

        /// <summary>
        /// Clear internal state
        /// </summary>
        public override void Reset()
        {
            base.Reset();
            entity = null;
            metaIdKey1 = 0;
            metaIdKey2 = 0;
            entityIdKey1 = 0;
            entityIdKey2 = 0;
        }

        public override void ClearDatabaseReferences()
        {
            base.ClearDatabaseReferences();
            entity = null;
        }

        public class EntityChangedEventArgs : EventArgs, IDisposable
        {
            private readonly BGObjectPoolNTS<EntityChangedEventArgs> pool;

            public BGEntity OldEntity;
            public BGEntity NewEntity;
            internal EntityChangedEventArgs(BGObjectPoolNTS<EntityChangedEventArgs> pool) => this.pool = pool;
            public void Dispose() => pool.Return(this);
        }
    }

    /// <summary>
    /// Reference to the database row with additional view class reference (T)
    /// </summary>
    [Serializable]
    public abstract class BGViewEntityReference<T> : BGViewEntityReference where T : class, BGAbstractEntityI
    {
        //static 
        private static readonly BGObjectPoolNTS<EntityChangedEventArgs2> Pool = new BGObjectPoolNTS<EntityChangedEventArgs2>(() => new EntityChangedEventArgs2(Pool));

        //events
        public event EventHandler<EntityChangedEventArgs2> OnEntityChanged2;

        /// <summary>
        /// Retrieve/assign the row with correct BGEntity subclass
        /// </summary>
        public T Entity
        {
            get
            {
                var entity = GetEntity();
                if (entity == null) return null;
                if (!(entity is T result)) throw new Exception($"Can not cast entity {entity.FullName} to view interface {typeof(T)}! Make sure the meta {entity.MetaName} is included into the view.");
                return result;
            }
            set
            {
                var oldEntity = OnEntityChanged2 != null ? Entity : null;
                if (value == null) SetEntity(null);
                else
                {
                    if (!(value is BGEntity result))
                        throw new Exception($"Can not cast entity {value.FullName} to view interface {typeof(T)}! Make sure the meta {value.MetaName} is included into the view.");
                    SetEntity(result);
                }

                if (OnEntityChanged2 != null)
                {
                    using var @event = Pool.Get();
                    @event.OldEntity = oldEntity;
                    @event.NewEntity = value;
                    OnEntityChanged2?.Invoke(this, @event);
                }
            }
        }

        /// <summary>
        /// implicit cast to the entity with correct entity type 
        /// </summary>
        public static implicit operator T(BGViewEntityReference<T> reference) => reference.Entity;

        public class EntityChangedEventArgs2 : EventArgs, IDisposable
        {
            private readonly BGObjectPoolNTS<EntityChangedEventArgs2> pool;

            public T OldEntity;
            public T NewEntity;
            internal EntityChangedEventArgs2(BGObjectPoolNTS<EntityChangedEventArgs2> pool) => this.pool = pool;
            public void Dispose() => pool.Return(this);
        }
    }
}