/*
<copyright file="BGFieldCachedA.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Diagnostics;
using Debug = UnityEngine.Debug;

namespace Origine.BGDatabase
{
    /// <summary>
    /// class that holds values cached (in data container) however the type of the field can be different from cached value in the storage
    /// </summary>
    public abstract partial class BGFieldCachedA<T, TStoreType> : BGField<T>, BGStorageI<TStoreType>
    {
        protected readonly BGStoreField<TStoreType> Store = new BGStoreField<TStoreType>();

        /// <inheritdoc/>
        public override BGLazyLoaderFieldI Loader
        {
            get => Store.Loader;
            set => Store.Loader = value;
        }

        protected BGFieldCachedA(BGMetaEntity meta, string name) : base(meta, name)
        {
        }

        protected BGFieldCachedA(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Value
        //================================================================================================
        /// <inheritdoc />
        public override T this[BGId entityId]
        {
            get
            {
                //this is slow version with +1 dict lookup to find entity index
                var index = Meta.FindEntityIndex(entityId);
                if (index == -1)
                {
                    Debug.LogException(new BGException("Can not find entity with specified id=$, meta=$, field=$. Default value returned. ", entityId, MetaName, Name));
                    return default;
                }

                return this[index];
            }
            set
            {
                //this is slow version with +1 dict lookup to find entity index
                var index = Meta.FindEntityIndex(entityId);
                if (index == -1)
                {
                    Debug.LogException(new BGException("Can not find entity with specified id=$, meta=$, field=$. Setting value is skipped. ", entityId, MetaName, Name));
                    return;
                }

                this[index] = value;
            }
        }

        /// <inheritdoc />
        public override void ForEachValue(Action<int> action) => Store.ForEachKey(action);

        /// <inheritdoc/>
        public override void OnDelete() => ClearValues();

        /// <inheritdoc/>
        public override void ClearValues() => Store.Clear();

        /// <inheritdoc />
        public override void ClearValue(int entityIndex)
        {
            if (events.On)
            {
                var oldValue = Store[entityIndex];
                var hadValue = !EqualityComparer<TStoreType>.Default.Equals(oldValue, default);
                ClearValueNoEvent(entityIndex);
                if (hadValue) FireStoredValueChanged(Meta[entityIndex], oldValue, default);
            }
            else ClearValueNoEvent(entityIndex);
        }

        //clear value with no event
        protected void ClearValueNoEvent(int entityIndex) => Store[entityIndex] = default;

        /// <inheritdoc/>
        public override BGField CloneTo(BGMetaEntity meta, bool copyValues)
        {
            var clone = base.CloneTo(meta, copyValues);
            if (copyValues)
                Meta.ForEachEntity(entity =>
                {
                    clone.CopyValue(this, entity.Id, entity.Index, entity.Id);
                });

            return clone;
        }

        
        /// <inheritdoc/>
        public TStoreType GetStoredValue(int entityIndex) => Store[entityIndex];
        
        /// <inheritdoc/>
        public virtual void SetStoredValue(int entityIndex, TStoreType value)
        {
            if (events.On)
            {
                var oldValue = GetStoredValue(entityIndex);
                if (Equals(oldValue, value)) return;
                Store[entityIndex] = value;
                FireStoredValueChanged(Meta[entityIndex], oldValue, value);
            }
            else Store[entityIndex] = value;
        }

        /// <inheritdoc />
        public override void CopyValue(BGField fromField, BGId fromEntityId, int fromEntityIndex, BGId toEntityId)
        {
            if (fromEntityIndex == -1 || fromField.IsDeleted) return;
            var index = Meta.FindEntityIndex(toEntityId);
            if (index == -1) return;

            Store[index] = ((BGStorable<TStoreType>)fromField).GetStoredValue(fromEntityIndex);
        }

        /// <inheritdoc />
        public override void DuplicateValue(BGId fromEntityId, int fromEntityIndex, BGId toEntityId) => CopyValue(this, fromEntityId, fromEntityIndex, toEntityId);


        /// <inheritdoc />
        public override void Swap(int entityIndex1, int entityIndex2) => Store.Swap(entityIndex1, entityIndex2);

        /// <inheritdoc />
        public override void MoveEntitiesValues(int fromIndex, int toIndex, int numberOfValues)
        {
            //check input parameters
            if (fromIndex == toIndex) return;
            var count = Store.Count;
            if (numberOfValues <= 0) throw new BGException("Invalid numberOfEntities: $. It should be more than 0", numberOfValues);
            if (fromIndex < 0) throw new BGException("Invalid fromIndex: $. It should be equal or more than 0", fromIndex);
            if (fromIndex >= count) throw new BGException("Invalid fromIndex: $. It should be less than number of entities $", fromIndex, count);
            if (fromIndex + numberOfValues > count) throw new BGException("Invalid fromIndex: $. fromIndex + numberOfEntities should not exceed the number of entities $", fromIndex, count);

            if (toIndex < 0) throw new BGException("Invalid toIndex: $. It should be equal or more than 0", toIndex);
            if (toIndex >= count) throw new BGException("Invalid toIndex: $. It should be less than number of entities $", toIndex, count);
            if (toIndex + numberOfValues > count) throw new BGException("Invalid toIndex: $. toIndex + numberOfEntities should not exceed the number of entities $", toIndex, count);


            Store.MoveValues(fromIndex, toIndex, numberOfValues);
        }

        /// <inheritdoc />
        public override bool AreStoredValuesEqual(BGField field, int myEntityIndex, int otherEntityIndex)
        {
            if (!(field is BGFieldCachedA<T, TStoreType> typed)) return false;
            var myValue = Store[myEntityIndex];
            var otherValue = typed.Store[otherEntityIndex];
            return AreStoredValuesEqual(myValue, otherValue);
        }

        protected virtual bool AreStoredValuesEqual(TStoreType myValue, TStoreType otherValue) => Equals(myValue, otherValue);

        //================================================================================================
        //                                              Callbacks
        //================================================================================================
        /// <inheritdoc />
        public override void OnEntityAdd(BGEntity entity) => Store.MinSize = Meta.CountEntities;

        /// <inheritdoc />
        public override void OnEntityDelete(BGEntity entity) => Store.DeleteAt(entity.Index);

        /// <inheritdoc />
        public override void OnCreate() => Store.MinSize = Meta.CountEntities;

        //================================================================================================
        //                                              BGStorageI
        //================================================================================================
        /// <inheritdoc/>
        public TStoreType[] CopyRawValues() => Store.CopyRawValues();

        //================================================================================================
        //                                              Events
        //================================================================================================
        /// <summary>
        /// Fire stored value changed event
        /// </summary>
        public void FireStoredValueChanged(BGEntity entity, TStoreType oldValue, TStoreType newValue)
        {
            if (events.ConsumeOnChange(MetaId)) return;
            using (var eventArgs = BGEventArgsFieldWithValue<T, TStoreType>.GetInstance(entity, this, oldValue, newValue)) FireValueChanged(eventArgs);

            Meta.FireStoredValueChanged(this, entity, oldValue, newValue, true);
            events.FireAnyChange();
        }
    }

    /// <summary>
    /// class that holds values cached (in data container) and value type and container type are the same
    /// </summary>
    public abstract partial class BGFieldCachedA<T> : BGFieldCachedA<T, T>
    {
        protected BGFieldCachedA(BGMetaEntity meta, string name) : base(meta, name)
        {
        }

        protected BGFieldCachedA(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Value
        //================================================================================================
        /// <inheritdoc />
        public override T this[int entityIndex] => Store[entityIndex];

        /// <inheritdoc />
        public override void ClearValue(int entityIndex)
        {
            if (events.On)
            {
                var oldValue = this[entityIndex];
                var hadValue = !EqualityComparer<T>.Default.Equals(oldValue, default);
                if (hadValue) FireBeforeValueChanged(Meta[entityIndex], oldValue, default);
                ClearValueNoEvent(entityIndex);
                if (hadValue) FireValueChanged(Meta[entityIndex], oldValue, default);
            }
            else ClearValueNoEvent(entityIndex);
        }
    }
}