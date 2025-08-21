/*
<copyright file="BGMetaListItemColoringDecorator.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMetaListItemColoringDecorator : BGMetaListItemRendererI
    {
        private Tuple<Texture2D, Color>[] overlays = Array.Empty<Tuple<Texture2D, Color>>();

        public void RenderItem(BGMetaListItemRendererContext context)
        {
            var rect = context.RenderDefault();
            if (!BGEditorUtility.EventIsRepaint) return;
            if (!BGColoringSettings.Enabled) return;
            var texture2D = GetTexture(context.Meta.Index, context.Meta.Id, context.IsCurrent);
            if (texture2D != null) GUI.DrawTexture(rect, texture2D, ScaleMode.StretchToFill);
        }

        public Texture2D GetTexture(int metaIndex, BGId metaId, bool isCurrent)
        {
            var settings = BGColoringSettings.Model.GetMetaSetting(metaId);
            if (settings == null || settings.Mode == BGColoringModelMeta.BGColoringModeEnum.NoColor) return null;
            if (isCurrent && !BGColoringSettings.Model.ApplyToSelectedMeta) return null;
            if (BGRepo.I.CountMeta != overlays.Length) RebuildTextures();
            var tuple = overlays[metaIndex];
            if (tuple == null || tuple.Item1 == null || tuple.Item2 != settings.Color)
            {
                RebuildTextures();
                tuple = overlays[metaIndex];
            }

            return tuple?.Item1;
        }

        private void RebuildTextures()
        {
            foreach (var overlay in overlays)
            {
                if (overlay!=null && overlay.Item1 != null) UnityEngine.Object.DestroyImmediate(overlay.Item1);
            }

            var count = BGRepo.I.CountMeta;
            overlays = new Tuple<Texture2D, Color>[count];
            for (var i = 0; i < count; i++)
            {
                var meta = BGRepo.I.GetMeta(i);
                var settings = BGColoringSettings.Model.GetMetaSetting(meta.Id);
                if (settings == null) continue;
                var texture = BGEditorUtility.Texture1X1(settings.Color);
                overlays[i] = Tuple.Create(texture, settings.Color);
            }
        }
    }
}