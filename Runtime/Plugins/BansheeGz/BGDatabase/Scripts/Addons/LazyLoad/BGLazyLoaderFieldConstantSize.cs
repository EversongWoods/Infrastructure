/*
<copyright file="BGLazyLoaderFieldConstantSize.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Lazy loader for fields with constant size (like structs)
    /// </summary>
    public partial class BGLazyLoaderFieldConstantSize : BGLazyLoaderFieldI
    {
        private readonly ArraySegment<byte> segment;
        private readonly BGLazyLoaderMeta loaderMeta;
        private readonly BGField field;

        /// <inheritdoc />
        public BGLazyLoaderMetaI LoaderMeta => loaderMeta;

        /// <inheritdoc />
        public BGField Field => field;

        public BGLazyLoaderFieldConstantSize(BGField field, ArraySegment<byte> segment, BGLazyLoaderMeta loaderMeta)
        {
            if (field.ConstantSize <= 0) throw new BGException("Can not load field $ , cause it does not have constant size", field.Name);
            this.loaderMeta = loaderMeta;
            this.field = field;
            this.segment = segment;
            loaderMeta.Add(this);
        }

        /// <inheritdoc />
        public void Load(BGId entityId, int index)
        {
            if (field.IsDeleted) return;
            var entityIndex = field.Meta.FindEntityIndex(entityId);
            if (entityIndex == -1) return; //deleted entity

            field.FromBytes(entityIndex, new ArraySegment<byte>(segment.Array, segment.Offset + index * field.ConstantSize, field.ConstantSize));
        }

        /// <inheritdoc />
        public void ForEachNotLoaded(Action<int> action)
        {
            loaderMeta.ForEachKey(id =>
            {
                var index = loaderMeta.GetCurrentIndex(id);
                if (index == -1) return;
                action(index);
            }, true);
        }
    }
}