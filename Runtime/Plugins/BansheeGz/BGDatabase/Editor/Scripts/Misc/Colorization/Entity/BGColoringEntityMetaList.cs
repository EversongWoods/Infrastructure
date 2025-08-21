/*
<copyright file="BGColoringEntityMetaList.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGColoringEntityMetaList : BGListView<BGMetaEntity>
    {
        private readonly List<BGMetaEntity> metas = new List<BGMetaEntity>();
        private Texture2D greyTexture;

        public BGColoringEntityMetaList() : base("Metas", null)
        {
            Provider = () =>
            {
                BGRepo.I.FindMetas(metas);
                metas.Sort((m1, m2) => string.Compare(m1.Name, m2.Name, StringComparison.Ordinal));
                return metas;
            };
        }

        protected override void ItemUi(BGMetaEntity meta, GUIStyle guiStyle, bool isCurrent)
        {
            base.ItemUi(meta, guiStyle, isCurrent);

            if (!BGEditorUtility.EventIsRepaint) return;

            var settings = BGColoringSettings.Model.GetEntitySetting(meta.Id);
            if (settings == null || settings.Mode == BGColoringModelEntity.BGColoringModeEnum.NoColor) return;

            var overlay = BGEditorUtility.Texture1X1(ref greyTexture, () => new Color(0, 0, 0, .2f));
            BGColoringFieldTree.DrawSquareOverlay(overlay, " ?");
        }
    }
}