/*
<copyright file="BGLazyLoaderFieldVariantSize.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Lazy loader for a field with variant value size
    /// </summary>
    public partial class BGLazyLoaderFieldVariantSize : BGLazyLoaderFieldI
    {
        private Dictionary<int, Pointer> index2Pointer;

        private readonly ArraySegment<byte> segment;
        private readonly BGField field;
        private readonly bool fieldIsName;
        private readonly BGLazyLoaderMeta loaderMeta;

        /// <inheritdoc />
        public BGField Field => field;

        /// <inheritdoc />
        public BGLazyLoaderMetaI LoaderMeta => loaderMeta;

        public BGLazyLoaderFieldVariantSize(BGField field, ArraySegment<byte> segment, BGLazyLoaderMeta loaderMeta)
        {
            if (field.ConstantSize > 0) throw new BGException("Can not load field $ , cause it has constant size", field.Name);
            this.loaderMeta = loaderMeta;
            this.field = field;
            fieldIsName = field is BGFieldEntityName;
            this.segment = segment;
            loaderMeta.Add(this);
        }

        /// <inheritdoc />
        public void Load(BGId entityId, int index)
        {
            if (field.IsDeleted) return;
            Hash();
            if (!index2Pointer.TryGetValue(index, out var pointer)) return;

            var entityIndex = field.Meta.FindEntityIndex(entityId);
            if (entityIndex == -1) return; //deleted entity


            var arraySegment = new ArraySegment<byte>(segment.Array, pointer.Start, pointer.Count);

            if (fieldIsName) ((BGFieldEntityName)field).SetEntityValue(entityIndex, BGFieldStringA.ValueFromBytes(arraySegment));
            else field.FromBytes(entityIndex, arraySegment);
        }

        /// <inheritdoc />
        public void ForEachNotLoaded(Action<int> action)
        {
            Hash();
            foreach (var pair in index2Pointer)
            {
                var index = pair.Key;
                var id = LoaderMeta.GetId(index);
                if (LoaderMeta.IsLoaded(id)) continue;
                var currentIndex = LoaderMeta.GetCurrentIndex(id);
                if (currentIndex < 0) continue; //deleted
                action(currentIndex);
            }
        }

        //make sure index2Pointer is inited 
        private void Hash()
        {
            if (index2Pointer != null) return;

            var array = segment.Array;
            var count = BGFieldInt.ValueFromBytes(new ArraySegment<byte>(array, segment.Offset, BGFieldInt.SizeOfTheValue));

            index2Pointer = new Dictionary<int, Pointer>(count);
            if (count == 0) return;

            var cursor = segment.Offset + 4;
            var absoluteDataStart = cursor + count * 8;
            var relativeOffset = 0;
            for (var i = 0; i < count; i++, cursor += 8)
            {
                var index = BGFieldInt.ValueFromBytes(new ArraySegment<byte>(array, cursor, BGFieldInt.SizeOfTheValue));
                var end = BGFieldInt.ValueFromBytes(new ArraySegment<byte>(array, cursor + 4, BGFieldInt.SizeOfTheValue));
                var pointer = new Pointer(absoluteDataStart + relativeOffset, end - relativeOffset);
                index2Pointer.Add(index, pointer);
                relativeOffset += pointer.Count;
            }
        }

        //pointer to some data in the byte array
        private struct Pointer
        {
            internal readonly int Start;
            internal readonly int Count;

            public Pointer(int start, int count)
            {
                Start = start;
                Count = count;
            }

            public override string ToString()
            {
                return Start + ":" + Count;
            }
        }
    }
}