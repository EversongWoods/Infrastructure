/*
<copyright file="BGEntityList.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGEntityList : BGListView<BGEntity>
    {
        private readonly BGMetaEntity meta;
        private readonly BGFieldUnitySprite spriteField;
        private readonly BGAssetLoaderManagerA spriteLoaderManager;

        public BGEntityList(string name, BGMetaEntity meta, Func<List<BGEntity>> provider) : base(name, provider)
        {
            this.meta = meta;
            spriteField = BGSpriteEditor.GetSpriteField(meta);
            spriteLoaderManager = spriteField == null ? null : BGAssetLoaderManagerA.GetManager(spriteField.AssetLoader.GetType());
        }

        public BGEntityList(BGMetaEntity meta, Func<List<BGEntity>> provider) : this(meta.Name, meta, provider)
        {
        }

        protected override void ItemUi(BGEntity item, GUIStyle guiStyle, bool isCurrent)
        {
            BGEditorUtility.Horizontal(() =>
            {
                var nameWidth = 50;
                var numStyle = isCurrent ? BGStyle.CellSelected : guiStyle == BGStyle.Cell ? BGStyle.CellLB : BGStyle.Cell2LB;
                GUILayout.Label("#" + item.Index, numStyle, GUILayout.Width(nameWidth), GUILayout.Height(BGEditorUtility.MinRowHeight));
                // if (string.IsNullOrEmpty(text)) text = "#" + item.Index + " [no name]";
                // else text = "#" + item.Index + " " + text;

                var text = customNameProvider == null ? item.Name : customNameProvider(item);
                if (string.IsNullOrEmpty(text)) text = "[no name]";

                if (MaxWidth > 0) GUILayout.Label(text, guiStyle, GUILayout.Width(MaxWidth - nameWidth), GUILayout.Height(BGEditorUtility.MinRowHeight));
                else GUILayout.Label(text, guiStyle, GUILayout.Height(BGEditorUtility.MinRowHeight));

                if (spriteField != null && BGEditorUtility.EventIsRepaint)
                {
                    var sprite = BGSpriteEditor.GetSprite(spriteField, item, spriteLoaderManager);
                    if (sprite != null && sprite.sprite != null)
                    {
                        var lastRect = GUILayoutUtility.GetLastRect();
                        BGSpriteEditor.ShowValue(new Rect(lastRect) { width = lastRect.height, x = lastRect.xMax - lastRect.height }, sprite.sprite);
                    }
                }
            });
        }
    }
}