using System;
using System.Collections.Generic;

namespace Origine.BGDatabase
{
    //copied from BGFieldCachedA<T, TStoreType>
    public abstract class BGFieldAbstractDifferentStorageEB<T, TV, TStoreType> : BGField<TV>, BGFieldContract<TV, TStoreType>, BGFieldReplacementI
        where T : BGEntity
    {
        protected BGMetaEntityWithEntitiesI<T> MetaTyped;

        public abstract override ushort TypeCode { get; }
        public abstract Type ReplacementForField { get; }
        public override bool CanBeUsedAsKey => true;

        //for existing
        protected BGFieldAbstractDifferentStorageEB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base((BGMetaEntity)meta, id, name) => MetaTyped = meta;

        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => null;
        
        public override TV this[BGId entityId]
        {
            get
            {
                //this is slow version with +1 dict lookup to find entity index
                var index = Meta.FindEntityIndex(entityId);
                if (index == -1) throw new BGException("Can not find entity with specified id=$, meta=$, field=$.", entityId, MetaName, Name);
                return this[index];
            }
            set
            {
                //this is slow version with +1 dict lookup to find entity index
                var index = Meta.FindEntityIndex(entityId);
                if (index == -1) throw new BGException("Can not find entity with specified id=$, meta=$, field=$.", entityId, MetaName, Name);
                this[index] = value;
            }
        }

        //this slow method should not be used
        public override void ForEachValue(Action<int> action)
        {
            var entities = MetaTyped.RawArrayTyped;
            var count = Meta.CountEntities;
            var defaultValue = default(TStoreType);
            var comparer = EqualityComparer<TStoreType>.Default;
            for (var i = 0; i < count; i++)
            {
                var item = GetRawStoredValue(entities[i]);
                if (comparer.Equals(item, defaultValue)) continue;
                action(i);
            }

        }

        /// <inheritdoc/>
        public override void OnDelete()
        {
        }

        /// <inheritdoc/>
        public override void ClearValues()
        {
        }

        /// <inheritdoc />
        public override void ClearValue(int entityIndex)
        {
            if (events.On)
            {
                var entity = MetaTyped.GetEntityTyped(entityIndex);
                var oldValue = GetRawStoredValue(entity);
                var hadValue = !Equals(oldValue, default);
                if (hadValue)
                {
                    SetRawStoredValue(entity, default);
                    FireStoredValueChanged(entity, oldValue, default);
                }
            }
            else ClearValueNoEvent(entityIndex);
        }

        //clear value with no event
        protected void ClearValueNoEvent(int entityIndex) => SetRawStoredValue(MetaTyped.GetEntityTyped(entityIndex), default);

        public void FireStoredValueChanged(BGEntity entity, TStoreType oldValue, TStoreType newValue)
        {
            if (events.ConsumeOnChange(MetaId)) return;
            using (var eventArgs = BGEventArgsFieldWithValue<TV, TStoreType>.GetInstance(entity, this, oldValue, newValue)) FireValueChanged(eventArgs);

            Meta.FireStoredValueChanged(this, entity, oldValue, newValue, true);
            events.FireAnyChange();
        }

        /// <inheritdoc/>
        [Obsolete("Use CloneTo(BGCloneContextField context) instead")]
        public override BGField CloneTo(BGMetaEntity meta, bool copyValues) => CloneTo(new BGCloneContextField(meta, copyValues));

        /// <inheritdoc/>
        public override BGField CloneTo(BGCloneContextField context)
        {
            var clone = base.CloneTo(context);
            context.OnAfterFieldCreated?.Invoke(clone);
            if (context.copyValues) Meta.ForEachEntity(entity => clone.CopyValue(this, entity.Id, entity.Index, entity.Id));
            return clone;
        }

        /// <inheritdoc/>
        public TStoreType GetStoredValue(int index) => GetRawStoredValue(MetaTyped.GetEntityTyped(index));

        /// <inheritdoc/>
        public virtual void SetStoredValue(int entityIndex, TStoreType value)
        {
            if (events.On)
            {
                var entity = MetaTyped.GetEntityTyped(entityIndex);
                var oldValue = GetRawStoredValue(entity);
                //currently only enum fields use this class - should work ok
                if (AreStoredValuesEqual(oldValue, value)) return;
                SetRawStoredValue(entity, value);
                FireStoredValueChanged(entity, oldValue, value);
            }
            else SetRawStoredValue(MetaTyped.GetEntityTyped(entityIndex), value);
        }

        /// <inheritdoc />
        public override void CopyValue(BGField fromField, BGId fromEntityId, int fromEntityIndex, BGId toEntityId)
            => CopyValue(new BGCopyCellRequest
            {
                FromField = fromField,
                FromEntityIndex = fromEntityIndex,
                ToEntityIndex = Meta.FindEntityIndex(toEntityId),
            });

        /// <inheritdoc />
        public override void CopyValue(BGCopyCellRequest request) =>
            request.Copy(this,
                () => SetRawStoredValue(MetaTyped.GetEntityTyped(request.ToEntityIndex), ((BGStorable<TStoreType>)request.FromField).GetStoredValue(request.FromEntityIndex)));


        /// <inheritdoc />
        public override void DuplicateValue(BGId fromEntityId, int fromEntityIndex, BGId toEntityId) =>
            CopyValue(this, fromEntityId, fromEntityIndex, toEntityId);

        /// <inheritdoc />
        public override void Swap(int entityIndex1, int entityIndex2)
        {
        }

        /// <inheritdoc />
        public override void MoveEntitiesValues(int fromIndex, int toIndex, int numberOfValues)
        {
        }

        /// <inheritdoc />
        public override bool AreStoredValuesEqual(BGField field, int myEntityIndex, int otherEntityIndex)
        {
            if (!(field is BGFieldContract<TV, TStoreType> typed)) return false;

            if (myEntityIndex >= Meta.CountEntities) ThrowIndexOutOfBoundOnRead(this, myEntityIndex);
            if (otherEntityIndex >= field.Meta.CountEntities) ThrowIndexOutOfBoundOnRead(typed, otherEntityIndex);

            var myValue = GetStoredValue(myEntityIndex);
            var otherValue = typed.GetStoredValue(otherEntityIndex);
            return AreStoredValuesEqual(myValue, otherValue);
        }

        protected virtual bool AreStoredValuesEqual(TStoreType myValue, TStoreType otherValue) => Equals(myValue, otherValue);
        
        //================================================================================================
        //                                              Callbacks
        //================================================================================================
        /*
        /// <inheritdoc />
        public override void OnEntityAdd(BGEntity entity){}

        /// <inheritdoc />
        public override void OnEntityDelete(BGEntity entity) {}

        /// <inheritdoc />
        public override void OnCreate() {}
        */
        //================================================================================================
        //                                              BGStorageI
        //================================================================================================
        //this slow method should not be used
        /// <inheritdoc/>
        public TStoreType[] CopyRawValues()
        {
            var entities = MetaTyped.RawArrayTyped;
            var copy = new TStoreType[Meta.CountEntities];
            for (var i = 0; i < copy.Length; i++) copy[i] = GetRawStoredValue(entities[i]);
            return copy;

        }


        //================================================================================================
        //                                              abstract 
        //================================================================================================
        public abstract void SetRawStoredValue(T entity, TStoreType value);
        public abstract TStoreType GetRawStoredValue(T entity);
    }
}