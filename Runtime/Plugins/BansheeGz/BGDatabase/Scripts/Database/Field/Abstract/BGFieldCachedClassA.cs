/*
<copyright file="BGFieldCachedClassA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Field with class value type
    /// </summary>
    public abstract partial class BGFieldCachedClassA<T> : BGFieldCachedA<T> where T : class
    {
        protected BGFieldCachedClassA(BGMetaEntity meta, string name) : base(meta, name)
        {
        }

        protected BGFieldCachedClassA(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Value
        //================================================================================================
        /// <inheritdoc />
        public override void CopyValue(BGCopyCellRequest request)
        {
            request.Copy(this, () =>
            {
                var otherValue = ((BGFieldCachedClassA<T>)request.FromField)[request.FromEntityIndex];
                switch (otherValue)
                {
                    case null:
                        ClearValueNoEvent(request.ToEntityIndex);
                        break;
                    case ICloneable cloneable:
                        StoreSet(request.ToEntityIndex, (T)cloneable.Clone());
                        break;
                    default:
                        StoreSet(request.ToEntityIndex, BGUtil.Clone(otherValue));
                        break;
                } 
            });
        }

        /// <inheritdoc />
        public override T this[int entityIndex]
        {
            set
            {
                //there is NO reliable method to compare class based values
                var oldValue = this[entityIndex];
                var entity = Meta[entityIndex];
                FireBeforeValueChanged(entity, oldValue, value);
                StoreSet(entityIndex, value);
                FireValueChanged(entity, oldValue, value);
            }
        }
    }
}