/*
<copyright file="BGCellColorRendererSolidColor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGCellColorRendererSolidColor : BGCellColorRenderer
    {
        private readonly BGColoringModelField fieldSettings;
        private Color color;
        private Texture2D texture;

        public Texture2D Texture
        {
            get
            {
                if (texture == null || color != fieldSettings.Color)
                {
                    color = fieldSettings.Color;
                    if (texture != null) Object.DestroyImmediate(texture);
                    texture = BGEditorUtility.Texture1X1(color);
                }

                return texture;
            }
        }

        public BGCellColorRendererSolidColor(BGColoringModelField settings) : base(settings)
        {
            this.fieldSettings = settings;
            this.color = settings.Color;
            texture = BGEditorUtility.Texture1X1(color);

        }
        public override Texture2D GetTexture(BGEntityCellRendererContext context) => Texture;
    }
}