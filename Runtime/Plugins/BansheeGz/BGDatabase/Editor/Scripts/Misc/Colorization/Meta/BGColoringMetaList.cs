/*
<copyright file="BGColoringMetaList.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGColoringMetaList : BGListView<BGMetaEntity>
    {
        private readonly List<BGMetaEntity> metas = new List<BGMetaEntity>();
        public BGColoringMetaList() : base("Metas", null)
        {
            Provider = () =>
            {
                BGRepo.I.FindMetas(metas, m => !(m is BGMetaNestedContract));
                metas.Sort((m1, m2) => string.Compare(m1.Name, m2.Name, StringComparison.Ordinal));
                return metas;
            };
        }

        protected override void ItemUi(BGMetaEntity item, GUIStyle guiStyle, bool isCurrent)
        {
            base.ItemUi(item, guiStyle, isCurrent);
            if (!BGEditorUtility.EventIsRepaint) return;
            
            var renderer = BGMetaListItemRendererProvider.Renderer;
            if (!(renderer is BGMetaListItemColoringDecorator colorRenderer)) return;
            
            var texture2D = colorRenderer.GetTexture(item.Index, item.Id, false);
            if (texture2D == null) return;
            
            var lastRect = GUILayoutUtility.GetLastRect();
            GUI.DrawTexture(new Rect(
                lastRect.xMax - BGEditorUtility.MinRowHeight,
                lastRect.y,
                BGEditorUtility.MinRowHeight,
                BGEditorUtility.MinRowHeight
            ), texture2D, ScaleMode.StretchToFill);
        }
    }
}