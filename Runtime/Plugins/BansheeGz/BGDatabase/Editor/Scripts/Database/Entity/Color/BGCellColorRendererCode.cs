/*
<copyright file="BGCellColorRendererCode.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGCellColorRendererCode : BGCellColorRenderer
    {
        private readonly Dictionary<Color32, Texture2D> color2Texture = new Dictionary<Color32,  Texture2D>();
        private readonly BGCellColorProvider provider;
        public BGCellColorRendererCode(BGColoringModelCell settings) : base(settings)
        {
            provider = settings.ProviderInstance;
        }

        public override Texture2D GetTexture(BGEntityCellRendererContext context)
        {
            var color = provider?.GetColor(context);
            if (color == null) return null;
            if (color2Texture.TryGetValue((Color32)color, out var texture)) return texture != null ? texture : Set(color.Value);
            return Set(color.Value);
        }

        private Texture2D Set(Color color)
        {
            var texture = BGEditorUtility.Texture1X1(color);
            color2Texture[color] = texture;
            return texture;
        }
    }
}