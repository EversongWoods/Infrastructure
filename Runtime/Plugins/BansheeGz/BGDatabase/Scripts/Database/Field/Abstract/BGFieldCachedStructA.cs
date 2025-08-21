/*
<copyright file="BGFieldCachedStructA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Basic class for a field with struct value type
    /// T is a type of the struct
    /// </summary>
    public abstract partial class BGFieldCachedStructA<T> : BGFieldCachedA<T>, BGFieldWithSetter<T>, BGFieldWithRawSetter<T>, BGStructI where T : struct
    {
        /// <inheritdoc />
        public override int ConstantSize => ValueSize;

        /// <summary>
        /// how much bytes T value takes 
        /// </summary>
        protected abstract int ValueSize { get; }

        private static readonly EqualityComparer<T> Comparer = EqualityComparer<T>.Default;

        protected BGFieldCachedStructA(BGMetaEntity meta, string name) : base(meta, name)
        {
        }

        protected BGFieldCachedStructA(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        /// <inheritdoc />
        public override T this[int entityIndex]
        {
            set
            {
                var repoEvents = events;
                switch (GetEventsState(repoEvents))
                {
                    case BGEventsStateEnum.NoEvents:
                        StoreSet(entityIndex, value);
                        break;
                    case BGEventsStateEnum.InBatch:
                        if (value.Equals(this[entityIndex])) return;
                        StoreItems[entityIndex]= value;
                        repoEvents.ConsumeOnChange(MetaId);
                        break;
                    case BGEventsStateEnum.AnyChangeOnly:
                        if (value.Equals(this[entityIndex])) return;
                        StoreItems[entityIndex]= value;
                        repoEvents.FireAnyChange();
                        break;
                    case BGEventsStateEnum.AllEvents:
                        var oldValue = this[entityIndex];
                        if (Comparer.Equals(oldValue, value)) return;
                        var entity = Meta[entityIndex];
                        FireBeforeValueChanged(entity, oldValue, value);
                        StoreItems[entityIndex]= value;
                        FireValueChanged(entity, oldValue, value);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }

        public void SetValue(BGEntity entity, T value)
        {
            var repoEvents = events;
            switch (GetEventsState(repoEvents))
            {
                case BGEventsStateEnum.NoEvents:
                    StoreSet(entity.Index, value);
                    break;
                case BGEventsStateEnum.InBatch:
                    if (Comparer.Equals(this[entity.Index], value)) return;
                    StoreItems[entity.Index]= value;
                    repoEvents.ConsumeOnChange(MetaId);
                    break;
                case BGEventsStateEnum.AnyChangeOnly:
                    if (Comparer.Equals(this[entity.Index], value)) return;
                    StoreItems[entity.Index]= value;
                    repoEvents.FireAnyChange();
                    break;
                case BGEventsStateEnum.AllEvents:
                    var oldValue = this[entity.Index];
                    if (Comparer.Equals(oldValue, value)) return;
                    FireBeforeValueChanged(entity, oldValue, value);
                    StoreItems[entity.Index] = value;
                    FireValueChanged(entity, oldValue, value);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public void SetRawValue(BGEntity entity, T value) => StoreSet(entity.Index, value);
    }
}