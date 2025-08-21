/*
<copyright file="BGSingleColorTextureProvider.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGSingleColorTextureProvider
    {
        private readonly Color color;
        private Texture2D texture;
        public Texture2D Texture
        {
            get
            {
                if (texture != null) return texture;
                texture = BGEditorUtility.Texture1X1(color);
                return texture;
            }
        }
        public BGSingleColorTextureProvider(Color color) => this.color = color;
    }
}