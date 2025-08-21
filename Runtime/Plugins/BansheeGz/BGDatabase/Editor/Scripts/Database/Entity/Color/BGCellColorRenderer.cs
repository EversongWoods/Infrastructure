/*
<copyright file="BGCellColorRenderer.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGCellColorRenderer : BGEntityCellRendererI
    {
        private readonly BGColoringModelCell settings;

        //this is used if this renderer does not color the cell
        public BGCellColorRenderer DelegateRenderer;

        public BGColoringModelCell Settings => settings;

        protected BGCellColorRenderer(BGColoringModelCell settings)
        {
            this.settings = settings;
        }

        public int Priority => settings.Priority;
        public BGEntityCellRendererFilter Filter => null;

        public virtual void Reset()
        {
            DelegateRenderer?.Reset();
        }
        public void RenderCell(BGEntityCellRendererContext context)
        {
            var rect = context.RenderDefault();
            if (!BGEditorUtility.EventIsRepaint) return;


            var texture = GetTexture(context);
            if (texture == null && DelegateRenderer != null) texture = DelegateRenderer.GetTexture(context);
            if (texture != null) GUI.DrawTexture(rect, texture, ScaleMode.StretchToFill);
        }

        public abstract Texture2D GetTexture(BGEntityCellRendererContext context);
    }
}