/*
<copyright file="BGCellColorRendererCachedWithDelegate.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGCellColorRendererCachedWithDelegate : BGCellColorRenderer
    {
        private static Texture2D noTexture;

        private static Texture2D NoTexture
        {
            get
            {
                if (noTexture != null) return noTexture;
                noTexture = BGEditorUtility.Texture1X1(Color.clear);
                return noTexture;
            }
        }

        private readonly BGCellColorRenderer delegateRenderer;
        private readonly EntityTextureCache cache;

        public BGCellColorRendererCachedWithDelegate(BGCellColorRenderer delegateRenderer, EntityTextureCache cache) : base(delegateRenderer.Settings)
        {
            this.delegateRenderer = delegateRenderer;
            this.cache = cache;
        }

        public override void Reset()
        {
            base.Reset();
            cache.Clear();
        }

        public override Texture2D GetTexture(BGEntityCellRendererContext context)
        {
            var noTexture = NoTexture;
            if (cache.TryGetValue(context.Entity.Id, out var texture) && texture != null) return noTexture == texture ? null : texture;

            texture = delegateRenderer.GetTexture(context);
            cache.Add(context.Entity.Id, texture != null ? texture : noTexture);
            return texture;
        }

        public class EntityTextureCache
        {
            private readonly Dictionary<BGId, Texture2D> entityId2Texture = new Dictionary<BGId, Texture2D>();
            public void Clear() => entityId2Texture.Clear();
            public bool TryGetValue(BGId entityId, out Texture2D result) => entityId2Texture.TryGetValue(entityId, out result);
            public void Add(BGId entityId, Texture2D texture) => entityId2Texture.Add(entityId, texture);
        }
    }
}