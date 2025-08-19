/*
<copyright file="BGFieldStringA.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Text;

namespace Origine.BGDatabase
{
    /// <summary>
    /// abstract string Field 
    /// </summary>
    public abstract partial class BGFieldStringA : BGFieldCachedClassA<string>
    {
        /// <inheritdoc/>
        public override bool CanBeUsedAsKey => true;


        protected BGFieldStringA(BGMetaEntity meta, string name) : base(meta, name)
        {
        }

        protected BGFieldStringA(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Value
        //================================================================================================
        /// <inheritdoc/>
        public override void CopyValue(BGField fromField, BGId fromEntityId, int fromEntityIndex, BGId toEntityId)
        {
            if (fromEntityIndex == -1 || fromField.IsDeleted) return;
            var index = Meta.FindEntityIndex(toEntityId);
            if (index == -1) return;

            var otherField = (BGField<string>)fromField;
            Store[index] = otherField[fromEntityIndex];
        }

        /// <inheritdoc/>
        public override string this[int entityIndex]
        {
            set
            {
                if (events.On)
                {
                    var oldValue = this[entityIndex];
                    if (string.Equals(oldValue, value)) return;
                    var entity = Meta[entityIndex];
                    FireBeforeValueChanged(entity, oldValue, value);
                    Store[entityIndex] = value;
                    FireValueChanged(entity, oldValue, value);
                }
                else Store[entityIndex] = value;
            }
        }

        /// <inheritdoc/>
        public override void ForEachValue(Action<int> action)
        {
            //this is copy/paste from Store.ForEachValue to get rid of empty strings
            var count = Store.Count;
            for (var i = 0; i < count; i++)
            {
                var item = Store[i];
                if (string.IsNullOrEmpty(item)) continue;
                action(i);
            }

            Store.Loader?.ForEachNotLoaded(action);
        }

        //================================================================================================
        //                                              Serialization
        //================================================================================================
        /// <inheritdoc />
        public override byte[] ToBytes(int entityIndex) => ValueToBytes(this[entityIndex]);

        /// <inheritdoc />
        public override void FromBytes(int entityIndex, ArraySegment<byte> segment) => this[entityIndex] = ValueFromBytes(segment);

        /// <inheritdoc />
        public override string ToString(int entityIndex) => ValueToString(this[entityIndex]);

        /// <inheritdoc />
        public override void FromString(int entityIndex, string value) => this[entityIndex] = ValueFromString(value);


        //================================================================================================
        //                                              Static
        //================================================================================================

        public static byte[] ValueToBytes(string value) => string.IsNullOrEmpty(value) ? null : Encoding.UTF8.GetBytes(value);

        public static string ValueFromBytes(ArraySegment<byte> segment) => segment.Count == 0 ? null : Encoding.UTF8.GetString(segment.Array, segment.Offset, segment.Count);

        public static string ValueToString(string value) => value ?? "";

        public static string ValueFromString(string value) => value;
    }
}