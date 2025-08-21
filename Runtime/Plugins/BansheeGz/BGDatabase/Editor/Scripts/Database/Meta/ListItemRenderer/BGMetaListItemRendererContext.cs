/*
<copyright file="BGMetaListItemRendererContext.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMetaListItemRendererContext
    {
        public BGMetaEntity Meta;
        public bool IsCurrent;
        private readonly BGListViewMeta list;
        public BGMetaListItemRendererContext(BGListViewMeta list) => this.list = list;

        public Rect RenderDefault()
        {
            var guiStyle = IsCurrent ? BGStyle.CellSelected : (Meta.Index & 1) == 0 ? BGStyle.Cell : BGStyle.Cell2;
            
            list.RenderItem(Meta, guiStyle, IsCurrent);
            return GUILayoutUtility.GetLastRect();
        }
    }
}